using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Opt-in standalone checks, including samples from the actual stereo audio mix.
public sealed class CampusAudioCheck : MonoBehaviour
{
    readonly List<string> report=new List<string>();
    readonly float[] mix=new float[1024];
    bool passed=true;
    void Check(bool ok,string text){report.Add((ok?"PASS: ":"FAIL: ")+text);passed&=ok;}
    void Record(string text,string trace,LogType type)
    {if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert)Check(false,"Runtime error: "+text);}
    float Level()
    {
        AudioListener.GetOutputData(mix,0);double sum=0;
        foreach(float sample in mix)sum+=sample*sample;
        return Mathf.Sqrt((float)(sum/mix.Length));
    }

    public IEnumerator Run(FirstPersonExplorer player)
    {
        Application.logMessageReceived+=Record;
        player.InputEnabled=false;
        var lamps=FindObjectsByType<UnsteadyLight>();
        foreach(var lamp in lamps)lamp.enabled=false;
        foreach(var audio in FindObjectsByType<AudioSource>())audio.Stop();
        var fox=FindAnyObjectByType<CampusFox>();fox.enabled=false;
        var wolf=FindAnyObjectByType<CampusWolf>();wolf.enabled=false;
        var footsteps=fox.GetComponent<CampusCharacterFootsteps>();
        var controller=fox.GetComponent<CharacterController>();
        var source=fox.transform.Find("Spatial footsteps").GetComponent<AudioSource>();
        var filter=source.GetComponent<AudioLowPassFilter>();
        controller.enabled=false;fox.transform.position=new Vector3(0,.05f,-10);controller.enabled=true;
        player.Teleport(new Vector3(0,.05f,-13));
        for(int i=0;i<8;i++){controller.Move(Vector3.down*.04f);yield return null;}
        int start=footsteps.StepsPlayed;float movingLevel=0;
        for(int i=0;i<80;i++)
        {
            controller.Move(new Vector3(.025f,-.03f,0));yield return null;
            movingLevel=Mathf.Max(movingLevel,Level());
        }
        Check(footsteps.StepsPlayed>=start+2,"Moving character produces repeated spatial footsteps");
        Check(movingLevel>.00002f,"Footsteps reach actual listener mix: peak RMS="+movingLevel.ToString("F6"));
        start=footsteps.StepsPlayed;
        yield return new WaitForSeconds(.5f);
        Check(footsteps.StepsPlayed==start,"Stationary character produces no footsteps");
        controller.enabled=false;fox.transform.position+=Vector3.right*3;controller.enabled=true;
        yield return null;
        Check(footsteps.StepsPlayed==start,"Teleport produces no false footstep");

        // Exercise the same footstep path from inside room 113, across its real door.
        var door=System.Array.Find(FindObjectsByType<CampusDoor>(),x=>x.room=="113");
        Vector3 inside=door.PassageCenter+Vector3.back*1.8f;inside.y=.05f;
        player.Teleport(door.PassageCenter+Vector3.forward*1.8f+Vector3.up*.05f,180);
        controller.enabled=false;fox.transform.position=inside;controller.enabled=true;
        for(int i=0;i<8;i++){controller.Move(Vector3.down*.04f);yield return null;}
        float closedLevel=0;
        for(int i=0;i<36;i++)
        {controller.Move(new Vector3(.025f,-.03f,0));yield return null;closedLevel=Mathf.Max(closedLevel,Level());}
        Check(filter.cutoffFrequency<1000,"Closed classroom door muffles footsteps");
        yield return new WaitForSeconds(.3f);
        door.Interact(player);yield return new WaitForSeconds(1.2f);
        float openLevel=0;
        for(int i=0;i<36;i++)
        {controller.Move(new Vector3(-.025f,-.03f,0));yield return null;openLevel=Mathf.Max(openLevel,Level());}
        Check(filter.cutoffFrequency>10000,"Opening classroom door restores clear footsteps");
        Check(openLevel>closedLevel*1.5f,"Door opening increases audible footsteps: closed="+closedLevel.ToString("F6")+", open="+openLevel.ToString("F6"));
        source.Stop();

        var sampleLamp=System.Array.Find(lamps,x=>Vector3.Distance(x.transform.position,new Vector3(0,2.9f,0))<.1f);
        player.Teleport(new Vector3(0,.05f,-2));sampleLamp.enabled=true;
        var buzz=sampleLamp.GetComponent<AudioSource>();
        Check(buzz!=null && buzz.clip==CampusAudio.LampBuzz && buzz.loop,"Fixture has a shared spatial ballast loop");
        bool on=false,off=false;float buzzLevel=0,end=Time.time+7;
        while(Time.time<end)
        {
            yield return null;
            var light=sampleLamp.GetComponent<Light>();
            if(light.intensity>.5f && buzz.isPlaying && buzz.volume>0)on=true;
            if(light.intensity==0 && buzz.volume==0)off=true;
            buzzLevel=Mathf.Max(buzzLevel,Level());
        }
        Check(on && off,"Lamp sound follows actual light, including outages");
        Check(buzzLevel>.00001f,"Lamp buzz reaches actual listener mix: peak RMS="+buzzLevel.ToString("F6"));
        player.Teleport(new Vector3(0,.05f,-12));yield return null;
        Check(!buzz.isPlaying,"Distant lamp stops its audio source");
        player.Teleport(new Vector3(0,.05f,-2));yield return null;
        CampusSession.Instance.Begin();
        // Session pause uses the same property as the Escape menu; accessible setter is intentionally private.
        typeof(CampusSession).GetProperty("Paused").SetValue(CampusSession.Instance,true);
        yield return null;
        Check(!buzz.isPlaying && !source.isPlaying,"Pause stops lamps and character footsteps");
        CampusSession.Instance.Begin();yield return null;
        Check(buzz.isPlaying,"Returning to play restores nearby lamp audio");

        report.Insert(0,passed?"PASS: Campus spatial audio checks":"FAIL: Campus spatial audio checks");
        File.WriteAllLines(Path.GetFullPath(Path.Combine(Application.dataPath,"../../..","QA","audio-checks.txt")),report);
        Application.logMessageReceived-=Record;
        Debug.Log("CAMPUS_QA_AUDIO_"+(passed?"PASS":"FAIL"));Application.Quit(passed?0:1);
    }
}
