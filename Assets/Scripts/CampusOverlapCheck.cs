using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Move the same camera through nearby poses before and after the geometry repair.
public sealed class CampusOverlapCheck : MonoBehaviour
{
    readonly List<string> errors=new List<string>();
    void Record(string text,string trace,LogType type)
    {if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert)errors.Add(text);}
    public IEnumerator Run(FirstPersonExplorer player)
    {
        Application.logMessageReceived+=Record;
        bool before=System.Array.Exists(System.Environment.GetCommandLineArgs(),x=>x=="-campusQAOverlapsBefore");
        string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../..","QA","Overlaps",before?"Before":"After"));
        Directory.CreateDirectory(folder);
        foreach(var fox in FindObjectsByType<CampusFox>())fox.enabled=false;
        foreach(var wolf in FindObjectsByType<CampusWolf>())wolf.enabled=false;
        foreach(var flicker in FindObjectsByType<UnsteadyLight>())flicker.enabled=false;
        foreach(var light in FindObjectsByType<Light>())light.enabled=false;
        player.InputEnabled=false;
        // Inspection lighting is temporary and identical in both runs; the saved horror scene stays dark.
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.4f,.4f,.4f);RenderSettings.fog=false;
        player.flashlight.enabled=true;
        var points=new[]{new Vector3(0,.05f,-8),new Vector3(17,.05f,20),new Vector3(-3.45f,.05f,-20),
            new Vector3(0,3.85f,6),new Vector3(20.7f,.05f,-10)};
        var yaws=new[]{25f,90f,270f,20f,45f};
        var names=new[]{"corridor","gallery","entrance","upper-corridor","courtyard"};
        yield return null;
        for(int place=0;place<points.Length;place++)for(int frame=0;frame<3;frame++)
        {
            player.Teleport(points[place]+Vector3.right*(frame-1)*.045f,yaws[place]+(frame-1)*.7f);
            player.view.transform.localRotation=Quaternion.Euler(-6,0,0);
            yield return null;
            Capture(player.view,Path.Combine(folder,names[place]+"-"+frame+".png"));
        }
        var report=new List<string>{errors.Count==0 ? "PASS: Moving-camera overlap captures" : "FAIL: Moving-camera overlap captures",
            "15 nearby camera poses captured with identical temporary inspection lighting; production lighting unchanged."};
        report.AddRange(errors);File.WriteAllLines(Path.Combine(folder,"checks.txt"),report);
        Application.logMessageReceived-=Record;
        Application.Quit(errors.Count==0?0:1);
    }
    static void Capture(Camera camera,string path)
    {
        var target=new RenderTexture(1280,720,24);var old=camera.targetTexture;var active=RenderTexture.active;
        camera.targetTexture=target;camera.Render();RenderTexture.active=target;
        var image=new Texture2D(1280,720,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,720),0,0);image.Apply();
        File.WriteAllBytes(path,image.EncodeToPNG());camera.targetTexture=old;RenderTexture.active=active;
        target.Release();Destroy(target);Destroy(image);
    }
}
