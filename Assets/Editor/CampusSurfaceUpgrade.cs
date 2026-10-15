using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

// Upgrade the existing entrance without regenerating the map or changing its colliders.
public static class CampusSurfaceUpgrade
{
    const string Scene = "Assets/Scenes/Campus.unity";
    const string Folder = "Assets/Environment/";
    const float MosaicRepeat = 2f;
    sealed class Surface { public Material material; public float metres; }

    [MenuItem("Furr/Surfaces/Upgrade entrance and bake lighting")]
    public static void Apply()
    {
        Directory.CreateDirectory("ArtSource/Environment");
        const string backup = "ArtSource/Environment/Campus-before-surfaces.unity";
        if (!File.Exists(backup)) File.Copy(Scene, backup);
        EditorSceneManager.OpenScene(Scene);
        ApplyToOpenScene();
    }
    public static void ApplyAndBuild() { Apply(); CampusBuilder.Build(); }

    public static void ApplyToOpenScene(bool allInteriors = false, bool blackout = false)
    {
        Directory.CreateDirectory(Folder+"Materials");
        Directory.CreateDirectory(Folder+"Meshes");
        Directory.CreateDirectory(Folder+"Lighting");
        AssetDatabase.Refresh();
        foreach (string path in Directory.GetFiles(Folder+"Textures", "*.png", SearchOption.AllDirectories))
            Import(path.Replace('\\','/'), path.Contains("NormalGL"), path.EndsWith("Color.png"));
        foreach (string asset in new[] { "MarbleMosaic", "Tiles111", "Plaster001" }) PackSmoothness(asset);

        var surfaces = new Dictionary<string, Surface>();
        Add(surfaces,"Mosaic floor","Mosaic","MarbleMosaic",new Color(.9f,.93f,.95f),MosaicRepeat,.22f,.55f);
        surfaces["Mosaic floor across"] = surfaces["Mosaic floor"];
        Add(surfaces,"Entrance stair tread","Pale stair mosaic","MarbleMosaic",new Color(.98f,.98f,.96f),MosaicRepeat,.16f,.45f);
        Add(surfaces,"Entrance dark tile","Vestibule tile","Tiles111",new Color(.48f,.38f,.37f),2.4f,.25f,.6f);
        Add(surfaces,"Terrazzo","Pale stone border","MarbleMosaic",new Color(.86f,.87f,.87f),MosaicRepeat,.15f,.4f);
        Add(surfaces,"Plaster","Warm plaster","Plaster001",new Color(.84f,.81f,.73f),2f,.22f,.2f);
        Add(surfaces,"Entrance ivory","Ivory plaster","Plaster001",new Color(.9f,.87f,.79f),2f,.18f,.18f);
        Add(surfaces,"Entrance white stone","White painted stone","Plaster001",new Color(.98f,.97f,.91f),1.5f,.07f,.3f);
        Add(surfaces,"Burgundy dado","Burgundy paint","Plaster001",new Color(.38f,.115f,.13f),1.5f,.12f,.55f);
        Add(surfaces,"Stair burgundy","Burgundy stair finish","Plaster001",new Color(.4f,.095f,.11f),1.5f,.09f,.6f);
        Add(surfaces,"Ceiling","Ceiling plaster","Plaster001",new Color(.76f,.76f,.72f),2f,.14f,.12f);

        int upgraded = 0, bakedObjects = 0, bevels = 0;
        foreach (var renderer in Object.FindObjectsByType<MeshRenderer>())
        {
            bool entrance = InArea(renderer.bounds.center);
            if ((!entrance && !allInteriors) || renderer.GetComponentInParent<CampusInteractable>() != null ||
                renderer.GetComponent<TextMesh>() != null || renderer.GetComponentInParent<CampusFox>() != null ||
                renderer.GetComponentInParent<CampusWolf>() != null || renderer.GetComponentInParent<CampusDog>() != null) continue;
            var filter = renderer.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null) continue;
            Surface surface = null;
            if (renderer.sharedMaterial != null) surfaces.TryGetValue(renderer.sharedMaterial.name, out surface);
            if(!entrance && surface==null)continue;
            if (surface != null) { renderer.sharedMaterial = surface.material; upgraded++; }
            bool bevel = surface != null && (filter.sharedMesh.name == "Cube" || AssetDatabase.GetAssetPath(filter.sharedMesh).StartsWith(Folder+"Meshes/")) &&
                (renderer.name.Contains("newel") || renderer.name.Contains("column") || renderer.name.StartsWith("Column") || renderer.name.Contains("handrail") || renderer.name.Contains("nosing"));
            Mesh mesh = bevel ? BeveledBox(renderer.transform.lossyScale, .012f) : Object.Instantiate(filter.sharedMesh);
            if (bevel) bevels++;
            string meshId = Hash128.Compute(Hierarchy(renderer.transform)).ToString();
            mesh.name = meshId;
            if (surface != null) ProjectUV(mesh, renderer.transform, surface.metres);
            if(entrance)Unwrapping.GenerateSecondaryUVSet(mesh);
            string path = Folder+"Meshes/"+meshId+".asset";
            var stored = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (stored != null) { EditorUtility.CopySerialized(mesh,stored); Object.DestroyImmediate(mesh); mesh=stored; }
            else AssetDatabase.CreateAsset(mesh,path);
            filter.sharedMesh = mesh;
            GameObjectUtility.SetStaticEditorFlags(renderer.gameObject,
                GameObjectUtility.GetStaticEditorFlags(renderer.gameObject) | StaticEditorFlags.BatchingStatic |
                (entrance ? StaticEditorFlags.ContributeGI : 0));
            if(entrance) { renderer.receiveGI = ReceiveGI.Lightmaps; renderer.scaleInLightmap = .65f; bakedObjects++; }
        }
        var player = Object.FindAnyObjectByType<FirstPersonExplorer>();
        player.view.nearClipPlane = .08f;
        player.flashlight.shadowBias = .07f;
        player.flashlight.shadowNormalBias = .2f;
        player.flashlight.shadowNearPlane = .2f;
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
        int bakedLights = 0;
        foreach (var light in Object.FindObjectsByType<Light>())
        {
            if (light == player.flashlight || !InArea(light.transform.position) || light.GetComponent<UnsteadyLight>() != null) continue;
            light.lightmapBakeType = LightmapBakeType.Baked;
            light.shadows = LightShadows.Soft;
            light.shadowBias = .06f;
            light.shadowNormalBias = .25f;
            // Explicit values keep repeated upgrades from multiplying brightness.
            if(!blackout && light.name=="Ceiling light")light.intensity=2.4f;
            bakedLights++;
        }
        VerifyFloorUV();
        PrepareProbes();
        if(blackout)CampusPassageUpgrade.Darkness(player);
        var settings = AssetDatabase.LoadAssetAtPath<LightingSettings>(Folder+"Lighting/Entrance lighting.asset");
        if (settings == null) { settings = new LightingSettings(); AssetDatabase.CreateAsset(settings,Folder+"Lighting/Entrance lighting.asset"); }
        settings.bakedGI = true; settings.realtimeGI = false;
        settings.realtimeEnvironmentLighting = false;
        settings.lightmapper = LightingSettings.Lightmapper.ProgressiveCPU;
        settings.lightmapResolution = 18; settings.lightmapMaxSize = 2048;
        settings.directSampleCount = 64; settings.indirectSampleCount = 128; settings.environmentSampleCount = 64;
        settings.maxBounces = 2; settings.ao = true; settings.aoMaxDistance = .4f;
        settings.aoExponentDirect = 0; settings.aoExponentIndirect = 1;
        settings.directionalityMode = LightmapsMode.CombinedDirectional;
        Lightmapping.lightingSettings = settings;
        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), Scene);
        Debug.Log("SURFACE_UPGRADE: materials="+upgraded+" static="+bakedObjects+" bevels="+bevels+" baked lights="+bakedLights);
        if (!Lightmapping.Bake() || (!blackout && LightmapSettings.lightmaps.Length == 0)) throw new Exception("Entrance lighting bake failed");
        var reflection = GameObject.Find("Entrance reflection").GetComponent<ReflectionProbe>();
        if (!Lightmapping.BakeReflectionProbe(reflection,Folder+"Lighting/Entrance reflection.exr")) throw new Exception("Entrance reflection bake failed");
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), Scene);
        Debug.Log("SURFACE_UPGRADE_OK: lightmaps="+LightmapSettings.lightmaps.Length);
    }

    static bool InArea(Vector3 p) => (p.x >= -16.7f && p.x <= 7.3f && p.z >= -26.4f && p.z <= -13.5f && p.y < 7.6f) ||
        (Mathf.Abs(p.x) <= 2.7f && p.z >= -14 && p.z <= 14 && p.y < 3.6f);
    public static void VerifyFloorUV()
    {
        var floor=GameObject.Find("Corridor floor");
        var mesh=floor.GetComponent<MeshFilter>().sharedMesh;
        var vertices=mesh.vertices; var normals=mesh.normals; var uv=mesh.uv;
        int checkedPairs=0;
        for(int i=0;i<vertices.Length;i++) for(int j=i+1;j<vertices.Length;j++)
            if(normals[i].y>.99f && normals[j].y>.99f)
            {
                float distance=Vector3.Distance(floor.transform.TransformPoint(vertices[i]),floor.transform.TransformPoint(vertices[j]));
                if(distance<1)continue;
                if(Mathf.Abs(Vector2.Distance(uv[i],uv[j])*MosaicRepeat-distance)>.01f)
                    throw new Exception("Floor texture mapping is stretched");
                checkedPairs++;
            }
        if(checkedPairs==0)throw new Exception("No floor UV edges verified");
        Debug.Log("SURFACE_UV_OK: "+checkedPairs+" floor edges preserve a "+MosaicRepeat+" metre repeat");
    }
    static string Hierarchy(Transform t) => t.parent == null ? t.name+"_"+t.GetSiblingIndex() : Hierarchy(t.parent)+"/"+t.name+"_"+t.GetSiblingIndex();
    static string Map(string asset,string suffix) => Folder+"Textures/"+asset+"/"+asset+"_2K-PNG_"+suffix+".png";

    static void Import(string path, bool normal, bool srgb)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        importer.sRGBTexture = srgb; importer.maxTextureSize = 2048;
        importer.mipmapEnabled = true; importer.filterMode = FilterMode.Trilinear;
        importer.anisoLevel = 16; importer.wrapMode = TextureWrapMode.Repeat;
        importer.textureCompression = TextureImporterCompression.CompressedHQ;
        var platform = importer.GetPlatformTextureSettings("Standalone");
        platform.name = "Standalone"; platform.overridden = true; platform.maxTextureSize = 2048;
        platform.format = normal ? TextureImporterFormat.BC5 : TextureImporterFormat.BC7;
        importer.SetPlatformTextureSettings(platform); importer.SaveAndReimport();
    }
    static void PackSmoothness(string asset)
    {
        string path = Map(asset,"Roughness");
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.isReadable = true; importer.SaveAndReimport();
        var source = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        var data = source.GetPixels32();
        for (int i=0;i<data.Length;i++) data[i] = new Color32(0,0,0,(byte)(255-data[i].r));
        var mask = new Texture2D(source.width,source.height,TextureFormat.RGBA32,false,true);
        mask.SetPixels32(data); mask.Apply();
        string packed = Folder+"Textures/"+asset+"/"+asset+"_MetalSmooth.png";
        File.WriteAllBytes(packed,mask.EncodeToPNG()); Object.DestroyImmediate(mask);
        importer.isReadable = false; importer.SaveAndReimport();
        AssetDatabase.ImportAsset(packed); Import(packed,false,false);
    }
    static void Add(Dictionary<string,Surface> surfaces,string original,string title,string asset,Color color,float metres,float normal,float gloss)
    {
        string path = Folder+"Materials/"+title+".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null) { material=new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(material,path); }
        material.name=title; material.color=color;
        material.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(Map(asset,"Color"));
        material.mainTextureScale=Vector2.one;
        material.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Map(asset,"NormalGL")));
        material.SetTexture("_MetallicGlossMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"Textures/"+asset+"/"+asset+"_MetalSmooth.png"));
        material.SetTexture("_OcclusionMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Map(asset,"AmbientOcclusion")));
        material.SetFloat("_BumpScale",normal); material.SetFloat("_GlossMapScale",gloss); material.SetFloat("_Metallic",0);
        material.SetFloat("_OcclusionStrength",.45f);
        material.EnableKeyword("_NORMALMAP"); material.EnableKeyword("_METALLICGLOSSMAP"); material.enableInstancing=true;
        EditorUtility.SetDirty(material);
        var surface=new Surface {material=material,metres=metres};
        surfaces[original]=surface; surfaces[material.name]=surface; surfaces["Real "+title]=surface;
    }
    static void ProjectUV(Mesh mesh,Transform t,float metres)
    {
        var vertices=mesh.vertices; var normals=mesh.normals; var uv=new Vector2[vertices.Length];
        for(int i=0;i<vertices.Length;i++)
        {
            Vector3 p=t.TransformPoint(vertices[i]), n=t.TransformDirection(normals[i]);
            uv[i] = Mathf.Abs(n.y) >= Mathf.Abs(n.x) && Mathf.Abs(n.y) >= Mathf.Abs(n.z) ? new Vector2(p.x,p.z)/metres :
                Mathf.Abs(n.x) > Mathf.Abs(n.z) ? new Vector2(p.z,p.y)/metres : new Vector2(p.x,p.y)/metres;
        }
        mesh.uv=uv; mesh.RecalculateTangents();
    }
    static Mesh BeveledBox(Vector3 scale,float bevel)
    {
        var vertices=new List<Vector3>(); var triangles=new List<int>();
        Vector3 half=scale*.5f;
        bevel=Mathf.Min(bevel,Mathf.Min(half.x,Mathf.Min(half.y,half.z))*.2f);
        Vector3 inner=half-Vector3.one*bevel;
        void Face(Vector3 normal,params Vector3[] points)
        {
            if(Vector3.Dot(Vector3.Cross(points[1]-points[0],points[2]-points[0]),normal)<0) Array.Reverse(points);
            int first=vertices.Count;
            foreach(var p in points) vertices.Add(new Vector3(p.x/scale.x,p.y/scale.y,p.z/scale.z));
            for(int i=1;i<points.Length-1;i++) { triangles.Add(first); triangles.Add(first+i); triangles.Add(first+i+1); }
        }
        for(int axis=0;axis<3;axis++) for(int sign=-1;sign<=1;sign+=2)
        {
            int a=(axis+1)%3,b=(axis+2)%3; var points=new Vector3[4];
            for(int i=0;i<4;i++) { var p=Vector3.zero;p[axis]=sign*half[axis];p[a]=(i<2?-1:1)*inner[a];p[b]=(i==0||i==3?-1:1)*inner[b];points[i]=p; }
            var n=Vector3.zero;n[axis]=sign;Face(n,points);
        }
        for(int axis=0;axis<3;axis++) for(int sa=-1;sa<=1;sa+=2) for(int sb=-1;sb<=1;sb+=2)
        {
            int a=(axis+1)%3,b=(axis+2)%3;var points=new Vector3[4];
            for(int i=0;i<4;i++) { var p=Vector3.zero;p[axis]=(i<2?-1:1)*inner[axis];p[a]=sa*(i==0||i==3?half[a]:inner[a]);p[b]=sb*(i==0||i==3?inner[b]:half[b]);points[i]=p; }
            var n=Vector3.zero;n[a]=sa;n[b]=sb;Face(n,points);
        }
        for(int x=-1;x<=1;x+=2) for(int y=-1;y<=1;y+=2) for(int z=-1;z<=1;z+=2)
            Face(new Vector3(x,y,z),new Vector3(x*half.x,y*inner.y,z*inner.z),new Vector3(x*inner.x,y*half.y,z*inner.z),new Vector3(x*inner.x,y*inner.y,z*half.z));
        var mesh=new Mesh();mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
    }
    static void PrepareProbes()
    {
        var root=GameObject.Find("Entrance light probes");
        if(root==null)root=new GameObject("Entrance light probes");
        var group=root.GetComponent<LightProbeGroup>();
        if(group==null)group=root.AddComponent<LightProbeGroup>();
        var probes=new List<Vector3>();
        foreach(float y in new[]{.6f,1.8f,4.6f}) foreach(float x in new[]{-14f,-9f,-4f,3f}) foreach(float z in new[]{-24f,-20f,-16f}) probes.Add(new Vector3(x,y,z));
        foreach(float z in new[]{-11f,-5f,1f,7f,13f}) foreach(float x in new[]{-1.5f,1.5f}) foreach(float y in new[]{.6f,2f}) probes.Add(new Vector3(x,y,z));
        group.probePositions=probes.ToArray();
        var reflectionObject=GameObject.Find("Entrance reflection");
        if(reflectionObject==null)reflectionObject=new GameObject("Entrance reflection");
        reflectionObject.transform.position=new Vector3(-5,2.7f,-20);
        var reflection=reflectionObject.GetComponent<ReflectionProbe>();
        if(reflection==null)reflection=reflectionObject.AddComponent<ReflectionProbe>();
        reflection.mode=ReflectionProbeMode.Baked;reflection.resolution=128;reflection.hdr=true;reflection.boxProjection=true;
        reflection.size=new Vector3(24,8,14);reflection.blendDistance=1.5f;reflection.intensity=.55f;
        reflection.nearClipPlane=.2f;reflection.farClipPlane=40;
    }
}
