using UnityEngine;

public sealed class CampusDoor : CampusInteractable
{
    public string room = "Аудитория";
    public bool exitDoor;
    public float swing = -95;
    public Transform frame;
    public bool IsOpen { get; private set; }
    public Vector3 PassageCenter { get; private set; }
    Quaternion closed;
    AudioSource sound;
    AudioClip creak, slam;
    public override string Prompt => exitDoor && !CampusSession.Instance.HasKey
        ? "Выход заперт · нужен ключ из 104"
        : (IsOpen ? "Закрыть · " : "Открыть · ") + room;

    void Awake()
    {
        closed = transform.localRotation;
        PassageCenter = transform.TransformPoint(new Vector3(.7f, 0, 0));
        sound = gameObject.AddComponent<AudioSource>();
        sound.spatialBlend = 1;
        sound.maxDistance = 12;
        sound.rolloffMode = AudioRolloffMode.Linear;
        creak = CampusAudio.MakeCreak();
        slam = CampusAudio.MakeSlam();
    }

    void Update()
    {
        var target = closed * Quaternion.Euler(0, IsOpen ? swing : 0, 0);
        transform.localRotation = Quaternion.RotateTowards(transform.localRotation, target, (IsOpen ? 95 : 360) * Time.deltaTime);
    }

    public override void Interact(FirstPersonExplorer player)
    {
        if (exitDoor && !CampusSession.Instance.HasKey)
        {
            CampusSession.Instance.Notify("Ключ остался в преподавательской. Аудитория 104.");
            return;
        }
        IsOpen = !IsOpen;
        if (IsOpen)
        {
            sound.pitch = 1;
            sound.PlayOneShot(creak, .35f);
        }
        else
        {
            sound.pitch = 1;
            sound.PlayOneShot(slam, .8f);
            CampusNoise.Emit(player.transform.position, 9f);
        }
    }

    public void ForceOpenForFox()
    {
        if (exitDoor || IsOpen) return;
        IsOpen = true;
        sound.pitch = .85f;
        sound.PlayOneShot(creak, .35f);
    }
}
