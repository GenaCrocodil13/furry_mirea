using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

// Opt-in comparison of identical grazing camera poses, with only shadow settings changed.
public sealed class CampusShadowCheck : MonoBehaviour
{
    public IEnumerator Run(FirstPersonExplorer player)
    {
        string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../..","QA","Shadows"));
        Directory.CreateDirectory(folder);player.InputEnabled=false;
        bool lampsMode=System.Array.Exists(System.Environment.GetCommandLineArgs(),x=>x=="-campusQAShadowLamps");
        foreach(var fox in FindObjectsByType<CampusFox>())fox.gameObject.SetActive(false);
        foreach(var wolf in FindObjectsByType<CampusWolf>())wolf.gameObject.SetActive(false);
        foreach(var flicker in FindObjectsByType<UnsteadyLight>())flicker.enabled=false;
        foreach(var light in FindObjectsByType<Light>())light.enabled=false;
        player.flashlight.enabled=!lampsMode;
        var lamps=new List<Light>();var lampBias=new List<float>();
        foreach(var flicker in FindObjectsByType<UnsteadyLight>())if(lampsMode && flicker.NominalIntensity>0)
        {
            var light=flicker.GetComponent<Light>();light.enabled=true;light.intensity=flicker.NominalIntensity;
            lamps.Add(light);lampBias.Add(light.shadowBias);
        }
        var torch=player.flashlight;float bias=torch.shadowBias,near=torch.shadowNearPlane;
        var glass=new List<Renderer>();
        foreach(var r in FindObjectsByType<MeshRenderer>())
            if(r.sharedMaterial!=null && r.sharedMaterial.renderQueue>=3000)glass.Add(r);
        var modes=new List<ShadowCastingMode>();foreach(var r in glass)modes.Add(r.shadowCastingMode);
        var report=new List<string>{"Original torch: bias="+bias+", near="+near+", customResolution="+torch.shadowCustomResolution,
            "Transparent renderers="+glass.Count};
        var doors=FindObjectsByType<CampusDoor>();
        if(System.Array.Exists(System.Environment.GetCommandLineArgs(),x=>x=="-campusQAShadowScan"))
        {
            var cases=new List<(float score,CampusDoor door,Vector3 local,Vector3 aim)>();
            var allLights=FindObjectsByType<Light>();var shadows=new LightShadows[allLights.Length];
            for(int i=0;i<allLights.Length;i++)shadows[i]=allLights[i].shadows;
            torch.enabled=!lampsMode;
            foreach(var door in doors)
            {
                if(door.frame==null)continue;
                foreach(float side in new[]{-1.2f,2.6f})foreach(float distance in new[]{.41f,1.7f,3.5f})
                {
                    Vector3 local=new Vector3(side,.05f,-distance);
                    Vector3 aim=new Vector3(distance<1 ? -side : side,1.05f,-.11f);
                    player.Teleport(door.frame.TransformPoint(local));player.view.transform.LookAt(door.frame.TransformPoint(aim));
                    yield return null;
                    for(int i=0;i<allLights.Length;i++)allLights[i].shadows=shadows[i];
                    var original=Sample(player.view);
                    foreach(var light in allLights)light.shadows=LightShadows.None;
                    var control=Sample(player.view);int bad=0,lit=0;
                    for(int y=36;y<144;y++)for(int x=64;x<256;x++)
                    {
                        int i=y*320+x;float a=original[i].r+original[i].g+original[i].b,b=control[i].r+control[i].g+control[i].b;
                        if(b<30)continue;lit++;if(a<b*.45f)bad++;
                    }
                    cases.Add((lit>0 ? (float)bad/lit : 0,door,local,aim));
                }
            }
            cases.Sort((a,b)=>b.score.CompareTo(a.score));
            for(int k=0;k<Mathf.Min(10,cases.Count);k++)
            {
                var c=cases[k];player.Teleport(c.door.frame.TransformPoint(c.local));player.view.transform.LookAt(c.door.frame.TransformPoint(c.aim));yield return null;
                for(int i=0;i<allLights.Length;i++)allLights[i].shadows=shadows[i];
                Capture(player.view,Path.Combine(folder,"scan-"+k+"-original.png"));
                foreach(var light in allLights)light.shadows=LightShadows.None;
                Capture(player.view,Path.Combine(folder,"scan-"+k+"-control.png"));
                report.Add(k+": room="+c.door.room+" score="+c.score+" local="+c.local+" aim="+c.aim);
            }
            File.WriteAllLines(Path.Combine(folder,"scan.txt"),report);Application.Quit();yield break;
        }
        foreach(string room in new[]{"101","103","104","113","118","255"})
        {
            var door=System.Array.Find(doors,x=>x.room==room);if(door==null)continue;
            for(int pose=0;pose<3;pose++)
            {
                if(pose==2){door.ForceOpenForFox();yield return new WaitForSeconds(1.1f);}
                var local=pose==0 ? new Vector3(2.2f,.05f,-.41f) : pose==1 ? new Vector3(3.5f,.05f,-.41f) : new Vector3(-1f,.05f,.41f);
                player.Teleport(door.frame.TransformPoint(local));
                player.view.transform.LookAt(door.frame.TransformPoint(pose==2 ? new Vector3(2f,1.45f,.11f) : new Vector3(-1f,1.45f,-.11f)));
                yield return null;
                for(int variant=0;variant<5;variant++)
                {
                    torch.shadows=variant==1 ? LightShadows.None : LightShadows.Soft;
                    torch.shadowBias=variant==2 ? .2f : variant==3 ? .5f : bias;
                    torch.shadowNearPlane=variant==2 || variant==3 ? .05f : near;
                    for(int i=0;i<lamps.Count;i++)
                    {
                        lamps[i].shadows=variant==1 ? LightShadows.None : LightShadows.Hard;
                        lamps[i].shadowBias=variant==2 ? .2f : variant==3 ? .5f : lampBias[i];
                        lamps[i].shadowNearPlane=variant==2 || variant==3 ? .05f : .2f;
                    }
                    for(int i=0;i<glass.Count;i++)glass[i].shadowCastingMode=variant==4 ? ShadowCastingMode.Off : modes[i];
                    yield return null;
                    Capture(player.view,Path.Combine(folder,(lampsMode ? "lamp-" : "")+room+"-"+pose+"-"+variant+".png"));
                }
            }
        }
        report.Add("Variants: 0 original, 1 no torch shadows, 2 bias .2 / near .05, 3 bias .5 / near .05, 4 glass shadow casting off.");
        File.WriteAllLines(Path.Combine(folder,"diagnosis.txt"),report);Application.Quit();
    }
    static void Capture(Camera camera,string path)
    {
        var target=new RenderTexture(1280,720,24);var old=camera.targetTexture;var active=RenderTexture.active;
        camera.targetTexture=target;camera.Render();RenderTexture.active=target;
        var pixels=new Texture2D(1280,720,TextureFormat.RGB24,false);
        pixels.ReadPixels(new Rect(0,0,1280,720),0,0);pixels.Apply();File.WriteAllBytes(path,pixels.EncodeToPNG());
        camera.targetTexture=old;RenderTexture.active=active;target.Release();Destroy(target);Destroy(pixels);
    }
    static Color32[] Sample(Camera camera)
    {
        var target=new RenderTexture(320,180,24);var old=camera.targetTexture;var active=RenderTexture.active;
        camera.targetTexture=target;camera.Render();RenderTexture.active=target;
        var pixels=new Texture2D(320,180,TextureFormat.RGB24,false);pixels.ReadPixels(new Rect(0,0,320,180),0,0);pixels.Apply();
        var result=pixels.GetPixels32();camera.targetTexture=old;RenderTexture.active=active;
        target.Release();Destroy(target);Destroy(pixels);return result;
    }
}
