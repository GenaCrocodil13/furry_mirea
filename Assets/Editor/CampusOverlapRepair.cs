using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

// Inspect coincident, outward-facing rectangles in the existing modular architecture.
public static class CampusOverlapRepair
{
    const string Scene="Assets/Scenes/Campus.unity";
    const float Epsilon=.0001f;
    sealed class Face
    {
        public MeshFilter owner;
        public int axis,sign;
        public float plane;
        public Rect rect;
        public List<int> vertices=new List<int>();
        public List<int> triangles=new List<int>();
        public List<Rect> remaining;
    }
    static Vector2 Project(Vector3 p,int axis)=>axis==0 ? new Vector2(p.y,p.z) : axis==1 ? new Vector2(p.x,p.z) : new Vector2(p.x,p.y);
    static List<Face> Faces(bool includeDoors=false)
    {
        var result=new List<Face>();
        foreach(var filter in Object.FindObjectsByType<MeshFilter>())
        {
            var renderer=filter.GetComponent<MeshRenderer>();var mesh=filter.sharedMesh;
            if(renderer==null || !renderer.enabled || mesh==null || mesh.subMeshCount!=1 ||
                (filter.GetComponentInParent<CampusInteractable>()!=null && !(includeDoors && filter.GetComponentInParent<CampusDoor>()!=null)) || filter.GetComponentInParent<CampusFox>()!=null ||
                filter.GetComponentInParent<CampusWolf>()!=null)continue;
            var vertices=mesh.vertices;var normals=mesh.normals;var indices=mesh.triangles;
            if(normals.Length!=vertices.Length)continue;
            var groups=new List<Face>();var atVertex=new Dictionary<int,Face>();
            for(int triangle=0;triangle<indices.Length;triangle+=3)
            {
                int first=indices[triangle];
                Vector3 normal=filter.transform.TransformDirection(normals[first]).normalized;
                int axis=Mathf.Abs(normal.x)>.99999f ? 0 : Mathf.Abs(normal.y)>.99999f ? 1 : Mathf.Abs(normal.z)>.99999f ? 2 : -1;
                if(axis<0)continue;
                int sign=normal[axis]>0 ? 1 : -1;
                Vector3 point=filter.transform.TransformPoint(vertices[first]);
                bool flat=true;Face face=null;
                for(int corner=0;corner<3;corner++)
                {
                    int vertex=indices[triangle+corner];
                    flat&=Vector3.Dot(normal,filter.transform.TransformDirection(normals[vertex]).normalized)>.99999f &&
                        Mathf.Abs(filter.transform.TransformPoint(vertices[vertex])[axis]-point[axis])<Epsilon;
                    if(atVertex.TryGetValue(vertex,out var candidate) && candidate.axis==axis && candidate.sign==sign)face=candidate;
                }
                if(!flat)continue;
                if(face==null)
                {
                    face=new Face{owner=filter,axis=axis,sign=sign,plane=point[axis],rect=new Rect(Project(point,axis),Vector2.zero)};
                    groups.Add(face);
                }
                face.triangles.Add(triangle);
                for(int corner=0;corner<3;corner++)
                {
                    int vertex=indices[triangle+corner];Vector2 projected=Project(filter.transform.TransformPoint(vertices[vertex]),axis);
                    face.rect=Rect.MinMaxRect(Mathf.Min(face.rect.xMin,projected.x),Mathf.Min(face.rect.yMin,projected.y),
                        Mathf.Max(face.rect.xMax,projected.x),Mathf.Max(face.rect.yMax,projected.y));
                    if(!face.vertices.Contains(vertex))face.vertices.Add(vertex);
                    atVertex[vertex]=face;
                }
            }
            foreach(var face in groups)if(face.vertices.Count==4 && face.triangles.Count==2)
            {
                bool rectangle=true;
                foreach(int vertex in face.vertices)
                {
                    Vector2 p=Project(filter.transform.TransformPoint(vertices[vertex]),face.axis);
                    rectangle&=(Mathf.Abs(p.x-face.rect.xMin)<Epsilon || Mathf.Abs(p.x-face.rect.xMax)<Epsilon) &&
                        (Mathf.Abs(p.y-face.rect.yMin)<Epsilon || Mathf.Abs(p.y-face.rect.yMax)<Epsilon);
                }
                if(rectangle)result.Add(face);
            }
        }
        return result;
    }
    static Rect Intersection(Rect a,Rect b)=>Rect.MinMaxRect(Mathf.Max(a.xMin,b.xMin),Mathf.Max(a.yMin,b.yMin),
        Mathf.Min(a.xMax,b.xMax),Mathf.Min(a.yMax,b.yMax));
    static bool Overlap(Face a,Face b,out Rect intersection)
    {
        intersection=Intersection(a.rect,b.rect);
        return a.owner!=b.owner && a.axis==b.axis && a.sign==b.sign && Mathf.Abs(a.plane-b.plane)<Epsilon &&
            intersection.width>Epsilon && intersection.height>Epsilon;
    }
    static bool Targeted(Face a,Face b)
    {
        // At these confirmed seams, the fitted frame / raised finish owns the visible surface.
        if(CoversPlaster(a,b) || CoversPlaster(b,a))return true;
        // Other repairs preserve material choices, structural joints and all collision geometry.
        if(a.owner.GetComponent<MeshRenderer>().sharedMaterial!=b.owner.GetComponent<MeshRenderer>().sharedMaterial)return false;
        string x=a.owner.name.ToLowerInvariant(),y=b.owner.name.ToLowerInvariant();
        if(a.owner.transform.parent==b.owner.transform.parent && a.owner.transform.parent.name.StartsWith("Frame "))return true;
        bool windowX=x=="mullion" || x.Contains("window frame") || x.Contains("window mullion") || x.Contains("window transom");
        bool windowY=y=="mullion" || y.Contains("window frame") || y.Contains("window mullion") || y.Contains("window transom");
        if(windowX && windowY)return true;
        // Only the known perpendicular window strips at courtyard corners.
        bool headX=x=="courtyard window head" || x=="gallery window head";
        bool headY=y=="courtyard window head" || y=="gallery window head";
        bool sillX=x=="courtyard window sill" || x=="gallery window sill";
        bool sillY=y=="courtyard window sill" || y=="gallery window sill";
        if((headX && headY) || (sillX && sillY))return true;
        bool finish=x=="skirting" || x=="paint border" || x=="burgundy wall band" || x=="wall dado";
        if(finish && x==y && a.owner.GetComponent<Collider>()==null && b.owner.GetComponent<Collider>()==null)return true;
        if(x.Contains("ceiling") && y.Contains("ceiling"))return true;
        bool floorX=x.Contains("floor") || x.Contains("corridor mosaic") || x.Contains("vestibule") || x.Contains("path");
        bool floorY=y.Contains("floor") || y.Contains("corridor mosaic") || y.Contains("vestibule") || y.Contains("path");
        return floorX && floorY && a.axis==1 && a.sign==1;
    }
    static bool CoversPlaster(Face finish,Face wall)
    {
        string material=wall.owner.GetComponent<MeshRenderer>().sharedMaterial.name;
        if(material!="Warm plaster" && material!="Ivory plaster" && material!="Plaster" && material!="Entrance ivory")return false;
        string name=finish.owner.name.ToLowerInvariant();var parent=finish.owner.transform.parent;
        if(parent==null)return false;
        if(name.StartsWith("jamb ") && parent.name.StartsWith("Frame ") &&
            wall.owner.transform.parent==parent.parent && wall.owner.name.StartsWith("Door "))return true;
        bool decorative=name=="skirting" || name=="wall dado" || name=="paint border" || name=="burgundy wall band";
        return decorative && finish.owner.GetComponent<Collider>()==null && wall.owner.GetComponent<Collider>()!=null &&
            wall.owner.transform.parent==parent;
    }
    static string Path(Transform t)=>t.parent==null ? t.name : Path(t.parent)+"/"+t.name+"#"+t.GetSiblingIndex();
    static IEnumerable<(Face a,Face b,Rect overlap)> Overlaps(List<Face> faces)
    {
        var planes=new Dictionary<(int,int,int),List<Face>>();
        foreach(var face in faces)
        {
            int bucket=Mathf.RoundToInt(face.plane/Epsilon);
            for(int offset=-1;offset<=1;offset++)if(planes.TryGetValue((face.axis,face.sign,bucket+offset),out var candidates))
                foreach(var candidate in candidates)if(Overlap(face,candidate,out var intersection))yield return (face,candidate,intersection);
            var key=(face.axis,face.sign,bucket);
            if(!planes.TryGetValue(key,out var group)){group=new List<Face>();planes.Add(key,group);}group.Add(face);
        }
    }
    static int WriteAudit(List<Face> faces,string filename,bool targeted=false)
    {
        int pairs=0;float area=0;
        var details=new List<string>();var types=new Dictionary<string,int>();
        foreach(var pair in Overlaps(faces))
        {
            if(targeted && !Targeted(pair.a,pair.b))continue;
            pairs++;area+=pair.overlap.width*pair.overlap.height;
            string kind=pair.a.owner.name+" / "+pair.b.owner.name;
            types[kind]=types.TryGetValue(kind,out int count) ? count+1 : 1;
            if(details.Count<250)details.Add(Path(pair.a.owner.transform)+" <=> "+Path(pair.b.owner.transform)+
                " axis="+pair.a.axis+" sign="+pair.a.sign+" plane="+pair.a.plane+" area="+(pair.overlap.width*pair.overlap.height));
        }
        var report=new List<string>{(targeted ? "Targeted coplanar face pairs=" : "All coincident rectangle pairs=")+pairs+", summed overlap area="+area+", faces="+faces.Count};
        foreach(var type in types)report.Add(type.Key+": "+type.Value);
        report.AddRange(details);
        Directory.CreateDirectory("QA/Overlaps");File.WriteAllLines("QA/Overlaps/"+filename,report);
        Debug.Log(report[0]);
        return pairs;
    }
    public static void Audit()
    {
        EditorSceneManager.OpenScene(Scene);WriteAudit(Faces(),"before.txt");
    }
    public static void InspectEdges()
    {
        EditorSceneManager.OpenScene(Scene);
        var camera=Object.FindAnyObjectByType<FirstPersonExplorer>().view;
        camera.transform.SetPositionAndRotation(new Vector3(17,1.7f,20),Quaternion.Euler(0,90,0)*Quaternion.Euler(-6,0,0));
        camera.aspect=1280f/720;var faces=Faces(true);var report=new List<string>();
        foreach(var pixel in new[]{new Vector2(185,635),new Vector2(1115,263),new Vector2(1225,299)})
        {
            var ray=camera.ViewportPointToRay(new Vector3(pixel.x/1280,1-pixel.y/720));
            var hits=new List<(float distance,Face face)>();
            foreach(var face in faces)
            {
                if(ray.direction[face.axis]*face.sign>=0)continue;
                float distance=(face.plane-ray.origin[face.axis])/ray.direction[face.axis];
                if(distance>0 && face.rect.Contains(Project(ray.GetPoint(distance),face.axis)))hits.Add((distance,face));
            }
            hits.Sort((a,b)=>a.distance.CompareTo(b.distance));report.Add("Pixel "+pixel);
            for(int i=0;i<Mathf.Min(8,hits.Count);i++)report.Add(hits[i].distance.ToString("F6")+" "+Path(hits[i].face.owner.transform)+
                " material="+hits[i].face.owner.GetComponent<MeshRenderer>().sharedMaterial.name);
        }
        File.WriteAllLines("QA/Overlaps/edges.txt",report);
    }
    public static void PreviewTargeted()
    {
        EditorSceneManager.OpenScene(Scene);
        var faces=Faces();WriteAudit(faces,"targeted-preview.txt",true);
        var changes=Plan(faces);
        VerifyCoverage(faces,changes);
        if(WriteAudit(PlannedFaces(faces),"targeted-planned-after.txt",true)!=0)
            throw new System.Exception("Targeted overlap plan still contains duplicate faces.");
        File.WriteAllLines("QA/Overlaps/plan.txt",new[]{"PASS: original surface coverage retained (0.1 mm tolerance).",
            "Planned meshes="+changes.Count,"Same material except confirmed fitted-jamb / decorative-finish coverage of plaster.",
            "Preview only: no scene or mesh assets saved."});
    }

    static List<Face> PlannedFaces(List<Face> faces)
    {
        var result=new List<Face>();
        foreach(var face in faces)foreach(var rect in face.remaining)
            result.Add(new Face{owner=face.owner,axis=face.axis,sign=face.sign,plane=face.plane,rect=rect});
        return result;
    }
    static void VerifyCoverage(List<Face> faces,Dictionary<MeshFilter,List<Face>> changes)
    {
        var planes=new Dictionary<(int,int,int),List<Face>>();
        foreach(var face in faces)
        {
            var key=(face.axis,face.sign,Mathf.RoundToInt(face.plane/Epsilon));
            if(!planes.TryGetValue(key,out var group)){group=new List<Face>();planes.Add(key,group);}group.Add(face);
        }
        foreach(var change in changes)foreach(var face in change.Value)
        {
            var uncovered=new List<Rect>{face.rect};int bucket=Mathf.RoundToInt(face.plane/Epsilon);
            var material=face.owner.GetComponent<MeshRenderer>().sharedMaterial;
            for(int offset=-1;offset<=1;offset++)if(planes.TryGetValue((face.axis,face.sign,bucket+offset),out var candidates))
                foreach(var candidate in candidates)
                {
                    bool sameMaterial=candidate.owner.GetComponent<MeshRenderer>().sharedMaterial==material;
                    bool coveredPlaster=CoversPlaster(candidate,face) && Priority(candidate)>Priority(face);
                    if(Mathf.Abs(face.plane-candidate.plane)>=Epsilon || (!sameMaterial && !coveredPlaster))continue;
                    foreach(var rect in candidate.remaining)uncovered=Subtract(uncovered,rect);
                    if(uncovered.Count==0)break;
                }
            if(uncovered.Count!=0)throw new System.Exception("Plan would expose a gap at "+Path(face.owner.transform));
        }
    }
    static Dictionary<MeshFilter,List<Face>> Plan(List<Face> faces)
    {
        faces.Sort((a,b)=>{int priority=Priority(b).CompareTo(Priority(a));return priority!=0 ? priority :
            string.CompareOrdinal(Path(a.owner.transform),Path(b.owner.transform));});
        var planes=new Dictionary<(int,int,int),List<Face>>();var changes=new Dictionary<MeshFilter,List<Face>>();
        foreach(var face in faces)
        {
            var rectangles=new List<Rect>{face.rect};int bucket=Mathf.RoundToInt(face.plane/Epsilon);
            for(int offset=-1;offset<=1;offset++)if(planes.TryGetValue((face.axis,face.sign,bucket+offset),out var candidates))
                foreach(var candidate in candidates)if(Overlap(face,candidate,out var intersection) && Targeted(face,candidate))
                    foreach(var retained in candidate.remaining)rectangles=Subtract(rectangles,retained);
            face.remaining=rectangles;
            if(rectangles.Count!=1 || rectangles[0]!=face.rect)
            {
                if(!changes.TryGetValue(face.owner,out var changed)){changed=new List<Face>();changes.Add(face.owner,changed);}
                changed.Add(face);
            }
            if(rectangles.Count==0)continue;
            var key=(face.axis,face.sign,bucket);
            if(!planes.TryGetValue(key,out var group)){group=new List<Face>();planes.Add(key,group);}group.Add(face);
        }
        return changes;
    }

    static int Priority(Face face)
    {
        string name=face.owner.name.ToLowerInvariant();
        if(name.Contains("glass") || name.Contains("glazing") || name=="upper window")return 0;
        if(name.Contains("architrave") || name.Contains("jamb") || name.Contains("stop "))return 5;
        if(name.Contains("mullion") || name.Contains("frame") || name.Contains("border") || name.Contains("skirting") ||
            name.Contains("dado") || name.Contains("wall band") || name.Contains("mosaic"))return 4;
        return 1;
    }
    static void Piece(List<Rect> target,float x0,float y0,float x1,float y1)
    {if(x1-x0>Epsilon && y1-y0>Epsilon)target.Add(Rect.MinMaxRect(x0,y0,x1,y1));}
    static List<Rect> Subtract(List<Rect> rectangles,Rect cut)
    {
        var result=new List<Rect>();
        foreach(var rect in rectangles)
        {
            var overlap=Intersection(rect,cut);
            if(overlap.width<=Epsilon || overlap.height<=Epsilon){result.Add(rect);continue;}
            Piece(result,rect.xMin,rect.yMin,rect.xMax,overlap.yMin);
            Piece(result,rect.xMin,overlap.yMax,rect.xMax,rect.yMax);
            Piece(result,rect.xMin,overlap.yMin,overlap.xMin,overlap.yMax);
            Piece(result,overlap.xMax,overlap.yMin,rect.xMax,overlap.yMax);
        }
        return result;
    }
    static Vector2 UV(Vector2 point,Face face,Vector3[] vertices,Vector2[] values)
    {
        if(values.Length!=vertices.Length)return Vector2.zero;
        int i=face.vertices[0],j=face.vertices[1],k=face.vertices[2];
        Vector2 origin=Project(face.owner.transform.TransformPoint(vertices[i]),face.axis);
        Vector2 a=Project(face.owner.transform.TransformPoint(vertices[j]),face.axis)-origin;
        Vector2 b=Project(face.owner.transform.TransformPoint(vertices[k]),face.axis)-origin;
        Vector2 d=point-origin;float determinant=a.x*b.y-a.y*b.x;
        float u=(d.x*b.y-d.y*b.x)/determinant,v=(a.x*d.y-a.y*d.x)/determinant;
        return values[i]+(values[j]-values[i])*u+(values[k]-values[i])*v;
    }
    static void ReplaceFaces(MeshFilter filter,List<Face> changed)
    {
        var source=filter.sharedMesh;var original=source.vertices;var originalUV=source.uv;var originalUV2=source.uv2;
        var vertices=new List<Vector3>(original);var normals=new List<Vector3>(source.normals);
        var uv=new List<Vector2>(originalUV.Length==original.Length ? originalUV : new Vector2[original.Length]);
        var uv2=new List<Vector2>(originalUV2.Length==original.Length ? originalUV2 : new Vector2[original.Length]);
        var removed=new HashSet<int>();foreach(var face in changed)foreach(int triangle in face.triangles)removed.Add(triangle);
        var triangles=new List<int>();var old=source.triangles;
        for(int i=0;i<old.Length;i+=3)if(!removed.Contains(i)){triangles.Add(old[i]);triangles.Add(old[i+1]);triangles.Add(old[i+2]);}
        foreach(var face in changed)foreach(var rect in face.remaining)
        {
            int first=vertices.Count;
            foreach(var point in new[]{new Vector2(rect.xMin,rect.yMin),new Vector2(rect.xMax,rect.yMin),
                new Vector2(rect.xMax,rect.yMax),new Vector2(rect.xMin,rect.yMax)})
            {
                var world=face.axis==0 ? new Vector3(face.plane,point.x,point.y) : face.axis==1 ?
                    new Vector3(point.x,face.plane,point.y) : new Vector3(point.x,point.y,face.plane);
                vertices.Add(filter.transform.InverseTransformPoint(world));normals.Add(source.normals[face.vertices[0]]);
                uv.Add(UV(point,face,original,originalUV));uv2.Add(UV(point,face,original,originalUV2));
            }
            bool flip=Vector3.Dot(Vector3.Cross(vertices[first+1]-vertices[first],vertices[first+2]-vertices[first]),normals[first])<0;
            foreach(int index in flip ? new[]{0,2,1,0,3,2} : new[]{0,1,2,0,2,3})triangles.Add(first+index);
        }
        var mesh=Object.Instantiate(source);mesh.name="Overlap repaired "+filter.name;
        mesh.SetVertices(vertices);mesh.SetNormals(normals);mesh.SetUVs(0,uv);
        if(originalUV2.Length==original.Length)mesh.SetUVs(1,uv2);
        mesh.SetTriangles(triangles,0);mesh.RecalculateTangents();mesh.bounds=source.bounds;
        string path="Assets/Environment/Meshes/OverlapFix/"+Hash128.Compute(Path(filter.transform))+".asset";
        var stored=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(stored==null)AssetDatabase.CreateAsset(mesh,path);
        else {EditorUtility.CopySerialized(mesh,stored);Object.DestroyImmediate(mesh);mesh=stored;}
        filter.sharedMesh=mesh;
        if(triangles.Count==0)filter.GetComponent<MeshRenderer>().enabled=false;
        EditorUtility.SetDirty(filter);
    }
    static Hash128 PreservedState()
    {
        var state=new List<string>();
        foreach(var component in Object.FindObjectsByType<Component>())
            if(component is Transform || component is Collider || component is Light)
                state.Add(Path(component.transform)+component.GetType().FullName+EditorJsonUtility.ToJson(component));
        state.Sort(System.StringComparer.Ordinal);
        return Hash128.Compute(string.Join("\n",state));
    }
    static int SeparateDoorStops()
    {
        int adjusted=0;
        foreach(var door in Object.FindObjectsByType<CampusDoor>())
        {
            if(door.frame==null)continue;
            foreach(string name in new[]{"Stop left","Stop right","Stop header"})
            {
                var stop=door.frame.Find(name);
                if(stop==null || stop.GetComponent<Collider>()!=null || Mathf.Abs(stop.localPosition.z-.06f)>Epsilon)continue;
                var position=stop.localPosition;position.z=.064f;stop.localPosition=position;adjusted++;
            }
        }
        return adjusted;
    }
    [MenuItem("Furr/Surfaces/Repair duplicate trim faces and build")]
    public static void ApplyAndBuild()
    {
        const string backup="ArtSource/Environment/Campus-before-overlap-fix.unity";
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(backup));
        if(!File.Exists(backup))File.Copy(Scene,backup);
        EditorSceneManager.OpenScene(Scene);
        int stops=SeparateDoorStops();
        var preservedState=PreservedState();
        var faces=Faces();
        int before=WriteAudit(faces,"targeted-before.txt",true);
        var changes=Plan(faces);
        VerifyCoverage(faces,changes);
        if(WriteAudit(PlannedFaces(faces),"targeted-planned-after.txt",true)!=0)
            throw new System.Exception("Targeted overlap plan still contains duplicate faces.");
        Directory.CreateDirectory("Assets/Environment/Meshes/OverlapFix");
        AssetDatabase.StartAssetEditing();
        try {foreach(var change in changes)ReplaceFaces(change.Key,change.Value);}
        finally {AssetDatabase.StopAssetEditing();}
        if(preservedState!=PreservedState())throw new System.Exception("Unexpected transform, collider or light change.");
        AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(),Scene);
        int remaining=WriteAudit(Faces(),"targeted-after.txt",true);
        Directory.CreateDirectory("QA/Overlaps");
        File.WriteAllLines("QA/Overlaps/repair.txt",new[]{"Initial targeted coplanar pairs="+before,"Meshes repaired="+changes.Count,
            "Decorative door stops separated from leaves by 4 mm="+stops,
            "Remaining targeted coplanar pairs="+remaining,"PASS: surface coverage retained; transforms, colliders and lights unchanged after door-stop separation.",
            "Material assignments retained; only hidden plaster under a fitted jamb / raised finish can be clipped across materials."});
        if(remaining!=0)throw new System.Exception("Coplanar overlaps remain: "+remaining);
        Debug.Log("OVERLAP_REPAIR_OK: meshes="+changes.Count+" remaining="+remaining);
        CampusBuilder.Build();
    }
}
