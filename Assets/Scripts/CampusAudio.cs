using UnityEngine;

public static class CampusAudio
{
    static AudioClip lampBuzz;
    static AudioClip[] characterSteps;
    public static AudioClip MakeStep() => Make("Footstep", .16f, 0);
    public static AudioClip MakeCreak() => Make("Door creak", .7f, 1);
    public static AudioClip MakeSlam() => Make("Door slam", .25f, 3);
    public static AudioClip MakeHum() => Make("Ventilation", 4, 2);
    public static AudioClip LampBuzz => lampBuzz != null ? lampBuzz : lampBuzz=Make("Flickering ballast", 2.4f, 4);
    public static AudioClip CharacterStep(int variant)
    {
        if(characterSteps==null)
            characterSteps=new[]{Make("Shoe heel 1",.23f,5),Make("Shoe heel 2",.23f,6),Make("Shoe heel 3",.23f,7)};
        return characterSteps[variant%characterSteps.Length];
    }

    public static AudioSource SpatialSource(GameObject owner,float distance)
    {
        var source=owner.AddComponent<AudioSource>();
        source.playOnAwake=false;source.spatialBlend=1;source.dopplerLevel=0;
        source.minDistance=.7f;source.maxDistance=distance;source.rolloffMode=AudioRolloffMode.Linear;
        return source;
    }

    public static bool Muffle(AudioLowPassFilter filter,Vector3 origin,Vector3 listener)
    {
        bool blocked=Physics.Linecast(origin,listener,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        filter.cutoffFrequency=blocked ? 950 : 18000;
        return blocked;
    }

    static AudioClip Make(string name, float duration, int kind)
    {
        const int rate = 22050;
        var samples = new float[(int)(duration * rate)];
        var random = new System.Random(74 + kind);
        float low = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float t = (float)i / rate;
            float noise = (float)random.NextDouble() * 2 - 1;
            low = Mathf.Lerp(low, noise, .08f);
            if (kind == 0) samples[i] = (low * .8f + Mathf.Sin(t * 430) * .15f) * Mathf.Exp(-t * 28);
            else if (kind == 1) samples[i] = (Mathf.Sin(t * 1100 + Mathf.Sin(t * 29) * 3) * .2f + low * .35f) * Mathf.Sin(Mathf.PI * t / duration);
            else if (kind == 3) samples[i] = (low * .8f + Mathf.Sin(t * 235) * .25f) * Mathf.Exp(-t * 18);
            else if (kind == 4)
            {
                float crackle=Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*47)*Mathf.Sin(t*113)),8);
                samples[i]=Mathf.Sin(2*Mathf.PI*100*t)*.07f+Mathf.Sin(2*Mathf.PI*150*t)*.025f+noise*crackle*.14f;
            }
            else if(kind>=5)
            {
                float heel=Mathf.Exp(-t*48),toe=t>.045f ? Mathf.Exp(-(t-.045f)*55)*.4f : 0;
                samples[i]=(low*.85f+Mathf.Sin(2*Mathf.PI*(90+kind*7)*t)*.12f)*(heel+toe)+noise*Mathf.Exp(-t*85)*.055f;
            }
            else samples[i] = Mathf.Sin(2 * Mathf.PI * 50 * t) * .12f + Mathf.Sin(2 * Mathf.PI * 100 * t) * .035f;
        }
        var clip = AudioClip.Create(name, samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
