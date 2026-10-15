using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Opt-in checks of fitting, actual movement/collisions, and rendered scene brightness.
public sealed class CampusPassageCheck : MonoBehaviour
{
    readonly List<string> report=new List<string>();
    bool passed=true;
    string folder;
    void Check(bool ok,string text) { report.Add((ok?"PASS: ":"FAIL: ")+text);passed&=ok; }
    void Record(string text,string trace,LogType type)
    { if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert)Check(false,"Runtime error: "+text); }

    public IEnumerator Run(FirstPersonExplorer player)
    {
        Application.logMessageReceived+=Record;
        folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../..","QA","Passages"));
        Directory.CreateDirectory(folder);
        foreach(var fox in FindObjectsByType<CampusFox>())fox.gameObject.SetActive(false);
        foreach(var wolf in FindObjectsByType<CampusWolf>())wolf.gameObject.SetActive(false);
        player.InputEnabled=false;
        var doors=FindObjectsByType<CampusDoor>();int bad=0;
        foreach(var door in doors)
        {
            var leaf=door.transform.Find("Door leaf");
            bool fits=door.frame!=null && Mathf.Abs(leaf.localScale.x-1.392f)<.001f;
            if(fits)foreach(var p in new[]{new Vector3(.002f,1.2f,-.4f),new Vector3(1.398f,1.2f,-.4f),new Vector3(.7f,2.396f,-.4f)})
            {
                var ray=new Ray(door.frame.TransformPoint(p),door.frame.forward);bool covered=false;
                foreach(var r in door.frame.GetComponentsInChildren<Renderer>())
                    if(r.bounds.IntersectRay(ray,out float distance) && distance<.8f)covered=true;
                fits&=covered;
            }
            if(!fits)bad++;
        }
        // The original scene contains 77 CampusDoor components; preserve every doorway.
        Check(doors.Length==77 && bad==0,"All "+doors.Length+" doorways have fitted leaves and covered side/top clearances (bad="+bad+")");
        var sample=System.Array.Find(doors,x=>x.room=="113");
        if(sample==null)sample=System.Array.Find(doors,x=>x.room=="104");
        Vector3 outside=sample.transform.TransformPoint(new Vector3(.7f,.05f,-2.15f));
        // Isolate one unlit doorway: compare the same surface at 1 m and 6 m,
        // rather than averaging a whole frame containing unrelated light sources.
        var nightLamps=FindObjectsByType<UnsteadyLight>();
        var lampStates=new bool[nightLamps.Length];
        for(int i=0;i<nightLamps.Length;i++)
        {
            lampStates[i]=nightLamps[i].enabled;
            nightLamps[i].enabled=false;nightLamps[i].GetComponent<Light>().enabled=false;
        }
        player.flashlight.enabled=false;
        var doorRegion=new Rect(.38f,.25f,.24f,.5f);
        var centre=sample.transform.TransformPoint(new Vector3(.7f,1.2f,0));
        player.Teleport(sample.transform.TransformPoint(new Vector3(.7f,.05f,-1)),sample.transform.eulerAngles.y);
        player.view.transform.LookAt(centre);yield return null;
        float near=Capture(player.view,"door-near-no-torch.png",doorRegion);
        player.Teleport(sample.transform.TransformPoint(new Vector3(.7f,.05f,-6)),sample.transform.eulerAngles.y);
        player.view.transform.LookAt(centre);yield return null;
        float far=Capture(player.view,"door-far-no-torch.png",doorRegion);
        Check(near>.002f && near<.08f,"Door contours are faintly visible at 1 m: region luminance="+near.ToString("F4"));
        Check(far<.0015f && far<near*.2f,"Same unlit doorway disappears at 6 m: region luminance="+far.ToString("F4"));
        for(int i=0;i<nightLamps.Length;i++)nightLamps[i].enabled=lampStates[i];
        Check(player.proximityLight!=null && player.proximityLight.range<3,"Contour visibility comes from a small local fill");
        player.Teleport(outside,sample.transform.eulerAngles.y);
        player.view.transform.localRotation=Quaternion.Euler(12,0,0);
        yield return null;
        player.flashlight.enabled=false;
        float dark=Capture(player.view,"door-dark.png");
        player.ToggleFlashlight();
        float lit=Capture(player.view,"door-lit.png");
        Check(dark<.025f,"Without flashlight no broad ambient illumination: mean luminance="+dark.ToString("F4"));
        Check(lit>dark+.015f,"Narrow flashlight beam reveals door and wall: mean luminance="+lit.ToString("F4"));
        var roomSign=System.Array.Find(FindObjectsByType<TextMesh>(),x=>x.text.StartsWith(sample.room+" /"));
        if(roomSign!=null)
        {
            var signView=roomSign.transform.parent.position+roomSign.transform.parent.forward*2.3f;
            signView.y=.05f;player.Teleport(signView);
            player.view.transform.LookAt(roomSign.transform.position);
            Capture(player.view,"door-sign-lit.png");
            player.flashlight.enabled=false;Capture(player.view,"door-sign-dark.png");
            player.flashlight.enabled=true;
            player.Teleport(outside,sample.transform.eulerAngles.y);
            player.view.transform.localRotation=Quaternion.Euler(12,0,0);
        }
        player.RefreshTarget();Check(player.Target==sample,"Fitted door is still interactable");
        sample.Interact(player);yield return new WaitForSeconds(1.25f);
        Check(sample.IsOpen,"Fitted door opens");
        Capture(player.view,"door-open.png");
        for(int i=0;i<80;i++){player.Move(Vector2.up,false,.02f);yield return null;}
        Check(sample.transform.InverseTransformPoint(player.transform.position).z>.4f,"Player crosses fitted open doorway");
        player.Teleport(outside,sample.transform.eulerAngles.y);
        sample.Interact(player);yield return new WaitForSeconds(.4f);
        for(int i=0;i<80;i++){player.Move(Vector2.up,false,.02f);yield return null;}
        Check(sample.transform.InverseTransformPoint(player.transform.position).z<-.2f,"Closed leaf blocks player");

        player.Teleport(new Vector3(0,.05f,-9),0);player.view.transform.localRotation=Quaternion.Euler(4,0,0);
        yield return null;
        player.flashlight.enabled=true;Capture(player.view,"corridor-lit.png");
        player.flashlight.enabled=false;Capture(player.view,"corridor-dark.png");
        player.Teleport(new Vector3(17,.05f,20),90);player.flashlight.enabled=true;
        yield return null;
        Capture(player.view,"north-corridor-lit.png");
        player.flashlight.enabled=false;Capture(player.view,"north-corridor-dark.png");
        player.Teleport(new Vector3(0,.05f,-22),0);yield return null;Capture(player.view,"entrance-dark.png");

        int working=0,steady=0;
        Light sampleLamp=null;
        foreach(var light in FindObjectsByType<Light>())
        {
            if(light==player.flashlight || light==player.proximityLight)continue;
            var flicker=light.GetComponent<UnsteadyLight>();
            if(flicker!=null && flicker.enabled && flicker.NominalIntensity>0)
            {
                working++;
                if(Vector3.Distance(light.transform.position,new Vector3(0,2.9f,0))<.1f)sampleLamp=light;
            }
            else if(light.enabled && light.intensity>0)steady++;
        }
        Check(working>0 && steady==0,"All working scene lamps flicker; none burn steadily (working="+working+", steady="+steady+")");
        Check(sampleLamp!=null,"Corridor has a local flickering light pool");
        if(sampleLamp!=null)
        {
            player.Teleport(new Vector3(0,.05f,-4),0);player.view.transform.localRotation=Quaternion.Euler(6,0,0);
            float end=Time.time+7, brightPool=-1, darkPool=-1;
            float min=float.MaxValue,max=0;
            while(Time.time<end)
            {
                yield return null;
                float strength=sampleLamp.enabled ? sampleLamp.intensity : 0;
                min=Mathf.Min(min,strength);max=Mathf.Max(max,strength);
                if(strength>sampleLamp.GetComponent<UnsteadyLight>().NominalIntensity*.74f && brightPool<0)
                    brightPool=Capture(player.view,"corridor-lamp-on.png");
                if(strength==0 && darkPool<0)darkPool=Capture(player.view,"corridor-lamp-off.png");
            }
            Check(min==0 && max>.48f,"Actual corridor lamp varies and briefly switches off");
            Check(brightPool>darkPool+.008f && darkPool<.02f,
                "Lamp outage removes its light pool, leaving only local visibility: on="+brightPool.ToString("F4")+", off="+darkPool.ToString("F4"));
        }

        player.Teleport(new Vector3(0,.05f,-10));
        for(int i=0;i<15;i++)player.Move(Vector2.zero,false,.02f);
        player.InputEnabled=true;
        Check(player.TryJump(),"Grounded player can jump");
        float start=player.transform.position.y,apex=start;
        player.Move(Vector2.zero,false,.02f);
        Check(!player.TryJump(),"No repeated jump in air");
        bool landingNoise=false;
        System.Action<Vector3,float> onNoise=(p,r)=>{if(r>=6 && Vector3.Distance(p,player.transform.position)<.2f)landingNoise=true;};
        CampusNoise.Emitted+=onNoise;
        for(int i=0;i<70;i++){player.Move(Vector2.zero,false,.02f);apex=Mathf.Max(apex,player.transform.position.y);yield return null;}
        CampusNoise.Emitted-=onNoise;
        Check(apex-start>.7f && apex-start<1f,"Jump reaches expected height: "+(apex-start).ToString("F3")+" m");
        Check(Mathf.Abs(player.transform.position.y-start)<.06f,"Player lands back on floor");
        Check(landingNoise,"Landing makes noise enemies can hear");
        player.SetCrouched(true);Check(!player.TryJump(),"Cannot jump while crouching");player.SetCrouched(false);
        player.InputEnabled=false;Check(!player.TryJump(),"Cannot jump with input disabled");player.InputEnabled=true;
        var ceiling=GameObject.CreatePrimitive(PrimitiveType.Cube);
        ceiling.transform.position=new Vector3(0,2.2f,-10);ceiling.transform.localScale=new Vector3(2,.1f,2);
        Physics.SyncTransforms();Check(player.TryJump(),"Jump starts below low ceiling");
        float lowApex=player.transform.position.y;
        for(int i=0;i<70;i++){player.Move(Vector2.zero,false,.02f);lowApex=Mathf.Max(lowApex,player.transform.position.y);yield return null;}
        Check(lowApex-start<.4f && Mathf.Abs(player.transform.position.y-start)<.06f,"Ceiling stops ascent and player lands");
        Destroy(ceiling);player.InputEnabled=false;
        report.Insert(0,passed?"PASS: Passage and jumping checks":"FAIL: Passage and jumping checks");
        File.WriteAllLines(Path.Combine(folder,"checks.txt"),report);
        Application.logMessageReceived-=Record;
        Debug.Log("CAMPUS_QA_PASSAGES_"+(passed?"PASS":"FAIL"));Application.Quit(passed?0:1);
    }
    float Capture(Camera camera,string name,Rect? region=null)
    {
        var rt=new RenderTexture(1280,720,24);var old=camera.targetTexture;var active=RenderTexture.active;
        camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;
        var tex=new Texture2D(1280,720,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1280,720),0,0);tex.Apply();
        var pixels=tex.GetPixels32();double luminance=0;int count=0;
        var area=region??new Rect(0,0,1,1);
        for(int y=Mathf.FloorToInt(area.yMin*720);y<Mathf.FloorToInt(area.yMax*720);y++)
            for(int x=Mathf.FloorToInt(area.xMin*1280);x<Mathf.FloorToInt(area.xMax*1280);x++)
            {
                var p=pixels[y*1280+x];luminance+=(.2126*p.r+.7152*p.g+.0722*p.b)/255;count++;
            }
        File.WriteAllBytes(Path.Combine(folder,name),tex.EncodeToPNG());
        camera.targetTexture=old;RenderTexture.active=active;rt.Release();Destroy(rt);Destroy(tex);
        return (float)(luminance/count);
    }
}
