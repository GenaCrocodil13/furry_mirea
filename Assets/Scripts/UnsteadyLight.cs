using UnityEngine;

[RequireComponent(typeof(Light))]
public sealed class UnsteadyLight : MonoBehaviour
{
    Light lamp;
    float baseline;
    Transform viewer;
    MaterialPropertyBlock properties;
    Color emission;
    AudioSource buzz;
    AudioLowPassFilter soundFilter;
    float nextSoundCheck;
    bool soundBlocked;
    public float offset;
    public Renderer diffuser;
    public float NominalIntensity => baseline;
    void Awake()
    {
        lamp = GetComponent<Light>(); baseline = lamp.intensity;
        var player = FindAnyObjectByType<FirstPersonExplorer>();
        if (player != null) viewer = player.view.transform;
        if (diffuser != null)
        {
            properties = new MaterialPropertyBlock();
            emission = diffuser.sharedMaterial.GetColor("_EmissionColor");
        }
        if(enabled && baseline>0)
        {
            buzz=CampusAudio.SpatialSource(gameObject,8);
            buzz.clip=CampusAudio.LampBuzz;buzz.loop=true;buzz.priority=180;
            soundFilter=gameObject.AddComponent<AudioLowPassFilter>();
        }
    }
    void OnDisable() { if(buzz!=null)buzz.Stop(); }
    public float BrightnessAt(float time)
    {
        float t = time + offset;
        // Independent short outages, with uneven bursts between them.
        float cycle = 4.2f + Mathf.Repeat(offset, 2.1f);
        if (Mathf.Repeat(t, cycle) < .16f + .25f * Mathf.PerlinNoise(offset + 10, 3)) return 0;
        float glow = .72f + .28f * Mathf.PerlinNoise(t * .7f, offset);
        if (Mathf.PerlinNoise(t * 1.8f, offset) > .54f)
            glow *= Mathf.Lerp(.18f, 1, Mathf.PerlinNoise(t * 20, offset + 7));
        return glow;
    }
    void Update()
    {
        float brightness = BrightnessAt(Time.time);
        float distance = viewer == null ? 0 : Vector3.Distance(viewer.position, transform.position);
        // Lights fade out well beyond their small pools; distant shadow maps are unnecessary.
        float proximity = 1 - Mathf.InverseLerp(16, 20, distance);
        if (viewer != null) proximity *= 1 - Mathf.InverseLerp(5, 7, Mathf.Abs(viewer.position.y - transform.position.y));
        lamp.enabled = proximity > 0 && brightness > 0;
        lamp.intensity = baseline * brightness * proximity;
        UpdateSound(brightness,distance);
        if (diffuser != null)
        {
            diffuser.GetPropertyBlock(properties);
            properties.SetColor("_EmissionColor", emission * brightness);
            diffuser.SetPropertyBlock(properties);
        }
    }
    void UpdateSound(float brightness,float distance)
    {
        if(buzz==null)return;
        var session=CampusSession.Instance;
        bool audible=viewer!=null && distance<8 && Mathf.Abs(viewer.position.y-transform.position.y)<3.4f &&
            session!=null && session.Started && !session.Paused && !session.Finished;
        if(!audible){if(buzz.isPlaying)buzz.Stop();return;}
        if(Time.time>=nextSoundCheck)
        {
            soundBlocked=CampusAudio.Muffle(soundFilter,transform.position+Vector3.down*.15f,viewer.position);
            nextSoundCheck=Time.time+.2f;
        }
        buzz.volume=.22f*brightness*(soundBlocked ? .2f : 1);
        if(!buzz.isPlaying)
        {
            buzz.time=Mathf.Repeat(offset,buzz.clip.length);buzz.Play();
        }
    }
}
