using UnityEngine;

// Follow actual world movement, including collision stops, rather than playing a walking loop.
public sealed class CampusCharacterFootsteps : MonoBehaviour
{
    public int StepsPlayed { get; private set; }
    AudioSource sound;
    AudioLowPassFilter soundFilter;
    CharacterController controller;
    Transform viewer;
    Vector3 previousPosition;
    float travelled;
    float voicePitch;
    int variant;

    void Awake()
    {
        var feet=new GameObject("Spatial footsteps");feet.transform.SetParent(transform,false);
        feet.transform.localPosition=Vector3.up*.1f;
        sound=CampusAudio.SpatialSource(feet,13);sound.priority=90;
        soundFilter=feet.AddComponent<AudioLowPassFilter>();
        controller=GetComponent<CharacterController>();
        var player=FindAnyObjectByType<FirstPersonExplorer>();
        if(player!=null)viewer=player.view.transform;
        voicePitch=GetComponent<CampusFox>()!=null ? 1.12f : GetComponent<CampusWolf>()!=null ? .85f : 1;
        previousPosition=transform.position;
    }

    void OnDisable() { if(sound!=null)sound.Stop();travelled=0; }

    void LateUpdate()
    {
        Vector3 delta=transform.position-previousPosition;previousPosition=transform.position;delta.y=0;
        var session=CampusSession.Instance;
        bool active=session!=null && session.Started && !session.Paused && !session.Finished;
        if(!active)
        {
            if(sound.isPlaying)sound.Stop();travelled=0;return;
        }
        float distance=delta.magnitude;
        if(distance>.75f || Time.deltaTime<=0 || distance/Time.deltaTime<.2f ||
            controller!=null && !controller.isGrounded)
        {travelled=0;return;}
        travelled+=distance;
        float stride=distance/Time.deltaTime>2.4f ? 1.05f : .7f;
        if(travelled<stride)return;
        travelled-=stride;
        if(viewer==null || Vector3.Distance(sound.transform.position,viewer.position)>sound.maxDistance)return;
        bool blocked=CampusAudio.Muffle(soundFilter,transform.position+Vector3.up*.9f,viewer.position);
        sound.pitch=voicePitch+(variant%3-1)*.035f;
        sound.PlayOneShot(CampusAudio.CharacterStep(variant++),blocked ? .16f : .55f);
        StepsPlayed++;
    }
}
