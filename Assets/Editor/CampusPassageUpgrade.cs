using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

public static class CampusPassageUpgrade
{
    const string Scene = "Assets/Scenes/Campus.unity";
    [MenuItem("Furr/Surfaces/Fit doors, upgrade corridors and darken campus")]
    public static void ApplyAndBuild()
    {
        const string backup = "ArtSource/Environment/Campus-before-passages.unity";
        if(!File.Exists(backup))File.Copy(Scene,backup);
        EditorSceneManager.OpenScene(Scene);
        foreach(var door in Object.FindObjectsByType<CampusDoor>())FitDoor(door);
        CampusSurfaceUpgrade.ApplyToOpenScene(true,true);
        CampusBuilder.Build();
    }

    [MenuItem("Furr/Lighting/Apply dim flickering lamps and build")]
    public static void UpdateLightingAndBuild()
    {
        const string backup="ArtSource/Environment/Campus-before-local-darkness.unity";
        if(!File.Exists(backup))File.Copy(Scene,backup);
        EditorSceneManager.OpenScene(Scene);
        Darkness(Object.FindAnyObjectByType<FirstPersonExplorer>());
        Lightmapping.lightingSettings.realtimeEnvironmentLighting=false;
        EditorUtility.SetDirty(Lightmapping.lightingSettings);
        AssetDatabase.SaveAssets();
        if(!Lightmapping.Bake())throw new System.Exception("Night ambient bake failed");
        var reflection=GameObject.Find("Entrance reflection").GetComponent<ReflectionProbe>();
        if(!Lightmapping.BakeReflectionProbe(reflection,"Assets/Environment/Lighting/Entrance reflection.exr"))
            throw new System.Exception("Night reflection bake failed");
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(),Scene);
        CampusBuilder.Build();
    }

    public static void FitDoor(CampusDoor door)
    {
        var leaf=door.transform.Find("Door leaf");
        leaf.localPosition=new Vector3(.7f,1.198f,0);
        leaf.localScale=new Vector3(1.392f,2.388f,.095f);
        var paint=Paint("Portal painted timber",new Color(.24f,.15f,.095f),.28f);
        var edge=Paint("Portal frame finish",new Color(.19f,.125f,.085f),.35f);
        var metal=AssetDatabase.LoadAssetAtPath<Material>("Assets/Generated/Old steel.mat");
        foreach(var r in door.GetComponentsInChildren<MeshRenderer>())
            if(!r.name.Contains("Handle") && !r.name.Contains("handle"))r.sharedMaterial=paint;
        Transform frame=door.frame;
        if(frame==null)
        {
            var candidate=door.transform.parent.Find("Frame "+door.room);
            if(candidate!=null && Vector3.Distance(candidate.position,door.transform.position)<.05f)frame=candidate;
            else { frame=new GameObject("Frame "+door.room).transform; frame.SetParent(door.transform.parent); }
        }
        frame.SetPositionAndRotation(door.transform.position,door.transform.rotation);
        for(int i=frame.childCount-1;i>=0;i--)Object.DestroyImmediate(frame.GetChild(i).gameObject);
        door.frame=frame;
        Box(frame,"Jamb left",new Vector3(-.09f,1.2f,0),new Vector3(.18f,2.4f,.29f),edge,true);
        Box(frame,"Jamb right",new Vector3(1.49f,1.2f,0),new Vector3(.18f,2.4f,.29f),edge,true);
        Box(frame,"Jamb header",new Vector3(.7f,2.45f,0),new Vector3(1.76f,.1f,.29f),edge,true);
        // A rebate behind the closed leaf overlaps its edges, hiding the 4 mm fitting clearance.
        // Leave 4 mm in depth between the leaf and rebate: coincident faces shimmer when viewed from behind.
        Box(frame,"Stop left",new Vector3(.008f,1.2f,.064f),new Vector3(.028f,2.4f,.025f),edge,false);
        Box(frame,"Stop right",new Vector3(1.392f,1.2f,.064f),new Vector3(.028f,2.4f,.025f),edge,false);
        Box(frame,"Stop header",new Vector3(.7f,2.399f,.064f),new Vector3(1.4f,.028f,.025f),edge,false);
        foreach(float z in new[]{-.165f,.165f})
        {
            Box(frame,"Architrave left",new Vector3(-.125f,1.23f,z),new Vector3(.11f,2.46f,.065f),edge,false);
            Box(frame,"Architrave right",new Vector3(1.525f,1.23f,z),new Vector3(.11f,2.46f,.065f),edge,false);
            Box(frame,"Architrave header",new Vector3(.7f,2.49f,z),new Vector3(1.76f,.11f,.065f),edge,false);
        }
        Box(frame,"Threshold",new Vector3(.7f,.004f,0),new Vector3(1.4f,.008f,.27f),metal,false);
        EditorUtility.SetDirty(door);
    }

    static Material Paint(string name,Color color,float gloss)
    {
        string path="Assets/Environment/Materials/"+name+".mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(mat==null)
        {
            var source=AssetDatabase.LoadAssetAtPath<Material>("Assets/Environment/Materials/Ivory plaster.mat");
            mat=source!=null ? new Material(source) : new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(mat,path);
        }
        mat.name=name;mat.color=color;mat.mainTextureScale=Vector2.one*.16f;
        mat.SetFloat("_BumpScale",.08f);mat.SetFloat("_GlossMapScale",gloss);mat.enableInstancing=true;
        EditorUtility.SetDirty(mat);return mat;
    }
    static void Box(Transform frame,string name,Vector3 p,Vector3 size,Material mat,bool collision)
    {
        var obj=GameObject.CreatePrimitive(PrimitiveType.Cube);obj.name=name;
        obj.transform.SetParent(frame,false);obj.transform.localPosition=p;obj.transform.localScale=size;
        var renderer=obj.GetComponent<MeshRenderer>();renderer.sharedMaterial=mat;
        // Tiny trim needs neither runtime shadow maps nor lightmap space.
        renderer.shadowCastingMode=collision ? ShadowCastingMode.On : ShadowCastingMode.Off;
        GameObjectUtility.SetStaticEditorFlags(obj,StaticEditorFlags.BatchingStatic);
        if(!collision)Object.DestroyImmediate(obj.GetComponent<Collider>());
    }

    public static void Darkness(FirstPersonExplorer player)
    {
        RenderSettings.ambientMode=AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.001f,.001f,.001f);
        RenderSettings.ambientIntensity=1;
        RenderSettings.reflectionIntensity=0;
        RenderSettings.fogColor=Color.black;
        RenderSettings.fogDensity=.024f;
        player.view.backgroundColor=RenderSettings.fogColor;
        player.flashlight.enabled=false;
        player.flashlight.intensity=2.2f;player.flashlight.range=14;
        player.flashlight.spotAngle=40;player.flashlight.innerSpotAngle=20;
        if(player.proximityLight==null)
        {
            var fill=new GameObject("Near-player contour fill");
            fill.transform.SetParent(player.transform,false);
            player.proximityLight=fill.AddComponent<Light>();
        }
        var nearby=player.proximityLight;
        nearby.transform.localPosition=new Vector3(0,.85f,0);
        nearby.type=LightType.Point;nearby.range=2.3f;nearby.intensity=.45f;
        nearby.color=new Color(.6f,.67f,.75f);nearby.shadows=LightShadows.None;
        nearby.lightmapBakeType=LightmapBakeType.Realtime;nearby.renderMode=LightRenderMode.ForcePixel;
        nearby.enabled=true;
        EditorUtility.SetDirty(player);
        var lights=Object.FindObjectsByType<Light>();
        System.Array.Sort(lights,(a,b)=>
        {
            int y=a.transform.position.y.CompareTo(b.transform.position.y);
            if(y!=0)return y;
            int x=a.transform.position.x.CompareTo(b.transform.position.x);
            return x!=0 ? x : a.transform.position.z.CompareTo(b.transform.position.z);
        });
        foreach(var light in lights)
        {
            if(light==player.flashlight || light==nearby)continue;
            var flicker=light.GetComponent<UnsteadyLight>();
            if(flicker!=null)flicker.enabled=false;
            light.intensity=0;light.enabled=false;
            light.lightmapBakeType=LightmapBakeType.Realtime;
        }
        var mats=new HashSet<Material>();
        foreach(var r in Object.FindObjectsByType<Renderer>())foreach(var mat in r.sharedMaterials)
            if(mat!=null && mats.Add(mat))
            {
                if(mat.HasProperty("_EmissionColor")) { mat.SetColor("_EmissionColor",Color.black);mat.DisableKeyword("_EMISSION"); }
                if(mat.HasProperty("_NightVisibility"))mat.SetFloat("_NightVisibility",0);
                EditorUtility.SetDirty(mat);
            }
        const string lampPath="Assets/Environment/Materials/Dim flickering diffuser.mat";
        var lampMaterial=AssetDatabase.LoadAssetAtPath<Material>(lampPath);
        if(lampMaterial==null)
        {
            lampMaterial=new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(lampMaterial,lampPath);
        }
        lampMaterial.color=new Color(.65f,.78f,.72f);
        lampMaterial.SetColor("_EmissionColor",new Color(.14f,.2f,.16f));
        lampMaterial.EnableKeyword("_EMISSION");
        lampMaterial.globalIlluminationFlags=MaterialGlobalIlluminationFlags.None;
        EditorUtility.SetDirty(lampMaterial);
        var selected=new List<Light>();
        foreach(var light in lights)
        {
            if(light==player.flashlight || light==nearby)continue;
            string parent=light.transform.parent.name;
            bool fixture=light.name=="Ceiling light" && !parent.StartsWith("Room ") ||
                light.name=="Light" || light.name=="Courtyard lamp light" || light.name=="Stair chandelier light";
            if(!fixture)continue;
            Vector3 p=light.transform.position;
            if(selected.Exists(q=>q.transform.parent==light.transform.parent && Mathf.Abs(q.transform.position.y-p.y)<1 &&
                Vector2.Distance(new Vector2(q.transform.position.x,q.transform.position.z),new Vector2(p.x,p.z))<9))continue;
            selected.Add(light);
            light.enabled=true;light.lightmapBakeType=LightmapBakeType.Realtime;
            light.type=LightType.Spot;light.transform.rotation=Quaternion.LookRotation(Vector3.down);
            light.range=light.name=="Stair chandelier light" ? 8 : 5.6f;
            light.intensity=light.name=="Stair chandelier light" ? .85f : .95f;
            light.spotAngle=110;light.innerSpotAngle=70;
            light.shadows=LightShadows.Hard;light.shadowResolution=LightShadowResolution.Low;
            light.shadowCustomResolution=512;light.shadowBias=.035f;light.shadowNormalBias=.2f;
            light.shadowStrength=1;light.renderMode=LightRenderMode.ForcePixel;
            var flicker=light.GetComponent<UnsteadyLight>();
            if(flicker==null)flicker=light.gameObject.AddComponent<UnsteadyLight>();
            flicker.enabled=true;flicker.offset=10+Mathf.Abs(p.x*.73f+p.z*.37f+p.y*1.19f);
            // Match the visible fixture to its light, including upper-floor luminaires.
            Renderer diffuser=null;float nearest=.65f;
            foreach(var r in light.transform.parent.GetComponentsInChildren<MeshRenderer>())
            {
                if(r.name!="Light diffuser" && r.name!="Ceiling luminaire" && r.name!="Lamp globe" && r.name!="Entrance crystal chandelier")continue;
                float distance=Vector3.Distance(r.bounds.center,p);
                if(distance<nearest){nearest=distance;diffuser=r;}
            }
            flicker.diffuser=diffuser;
            if(diffuser!=null){diffuser.enabled=true;diffuser.sharedMaterial=lampMaterial;}
            Debug.Log("NIGHT_LAMP: "+parent+" / "+light.name+" "+p);
        }
        foreach(var probe in Object.FindObjectsByType<ReflectionProbe>())probe.intensity=0;
        // Keep the minimum visibility local to the player, without old lightmaps
        // or probes making distant surfaces readable during a lamp outage.
        foreach(var renderer in Object.FindObjectsByType<MeshRenderer>())
            if((GameObjectUtility.GetStaticEditorFlags(renderer.gameObject)&StaticEditorFlags.ContributeGI)!=0)
            {
                renderer.receiveGI=ReceiveGI.LightProbes;
                renderer.lightProbeUsage=LightProbeUsage.Off;
            }
        Debug.Log("PASSAGE_NIGHT: "+selected.Count+" sparse flickering lamps; local contour fill only; flashlight starts off");
    }
}
