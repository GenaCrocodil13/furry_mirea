using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public sealed class CampusAmbience : MonoBehaviour
{
    void Start()
    {
        var source = GetComponent<AudioSource>();
        source.clip = CampusAudio.MakeHum(); source.loop = true; source.volume = .18f; source.spatialBlend = 0; source.Play();
    }
}
