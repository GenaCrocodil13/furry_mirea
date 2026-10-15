using UnityEngine;

public sealed class CampusRifle : MonoBehaviour
{
    public Camera view;
    public FirstPersonExplorer player;
    public Transform weaponRoot;
    public GameObject muzzleFlash;

    public int AmmoInMagazine { get; private set; } = 30;
    public int ReserveAmmo { get; private set; } = 90;
    public bool IsReloading { get; private set; }
    public float ReloadRemaining { get; private set; }
    public bool LastShotHit { get; private set; }
    public RaycastHit LastHit { get; private set; }

    const int MagazineSize = 30;
    const float ShotInterval = .1f;
    const float ReloadDuration = 2f;
    const float Range = 100f;

    AudioSource sound;
    AudioClip shot;
    Vector3 restPosition;
    Quaternion restRotation;
    float nextShotAt;
    float flashUntil;
    float recoil;

    void Awake()
    {
        if (player == null) player = GetComponentInParent<FirstPersonExplorer>();
        if (view == null && player != null) view = player.view;
        if (weaponRoot != null)
        {
            restPosition = weaponRoot.localPosition;
            restRotation = weaponRoot.localRotation;
        }
        if (muzzleFlash != null) muzzleFlash.SetActive(false);
        sound = gameObject.AddComponent<AudioSource>();
        sound.spatialBlend = 0;
        sound.playOnAwake = false;
        shot = MakeShotSound();
    }

    void Update()
    {
        if (muzzleFlash != null && Time.time >= flashUntil) muzzleFlash.SetActive(false);
        if (!CanUse()) return;

        if (IsReloading)
        {
            ReloadRemaining -= Time.deltaTime;
            if (ReloadRemaining <= 0)
            {
                int count = Mathf.Min(MagazineSize - AmmoInMagazine, ReserveAmmo);
                AmmoInMagazine += count;
                ReserveAmmo -= count;
                ReloadRemaining = 0;
                IsReloading = false;
            }
        }

        if (player == null || !player.InputEnabled || Cursor.lockState != CursorLockMode.Locked) return;
        if (Input.GetKeyDown(KeyCode.R)) Reload();
        if (Input.GetMouseButton(0)) Fire();
    }

    void LateUpdate()
    {
        if (weaponRoot == null || (view != null && weaponRoot == view.transform)) return;
        recoil = Mathf.MoveTowards(recoil, 0, Time.deltaTime * 1.8f);
        float mouseX = CanUse() && player != null && player.InputEnabled ? Input.GetAxisRaw("Mouse X") : 0;
        float mouseY = CanUse() && player != null && player.InputEnabled ? Input.GetAxisRaw("Mouse Y") : 0;
        float reloadMotion = IsReloading
            ? Mathf.Sin(Mathf.PI * (1 - Mathf.Clamp01(ReloadRemaining / ReloadDuration))) : 0;
        Vector3 sway = new Vector3(-mouseX * .005f, -mouseY * .005f - reloadMotion * .16f, -recoil);
        weaponRoot.localPosition = Vector3.Lerp(weaponRoot.localPosition, restPosition + sway, 1 - Mathf.Exp(-18 * Time.deltaTime));
        Quaternion target = restRotation * Quaternion.Euler(-mouseY * 1.3f + recoil * 22 + reloadMotion * 25,
            -mouseX * 1.3f, recoil * 9 - reloadMotion * 18);
        weaponRoot.localRotation = Quaternion.Slerp(weaponRoot.localRotation, target, 1 - Mathf.Exp(-18 * Time.deltaTime));
    }

    public bool Fire()
    {
        if (!CanUse() || IsReloading || view == null || Time.time < nextShotAt) return false;
        if (AmmoInMagazine == 0) { Reload(); return false; }

        AmmoInMagazine--;
        nextShotAt = Time.time + ShotInterval;
        recoil = Mathf.Min(recoil + .08f, .18f);
        LastShotHit = Physics.Raycast(view.transform.position, view.transform.forward, out RaycastHit hit,
            Range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        LastHit = LastShotHit ? hit : default;
        if (muzzleFlash != null)
        {
            muzzleFlash.SetActive(true);
            flashUntil = Time.time + .045f;
        }
        sound.PlayOneShot(shot, .5f);
        return true;
    }

    public bool Reload()
    {
        if (!CanUse() || IsReloading || AmmoInMagazine == MagazineSize || ReserveAmmo == 0) return false;
        IsReloading = true;
        ReloadRemaining = ReloadDuration;
        return true;
    }

    bool CanUse()
    {
        var session = CampusSession.Instance;
        return session != null && session.Started && !session.Paused && !session.Finished;
    }

    static AudioClip MakeShotSound()
    {
        const int rate = 22050;
        var samples = new float[(int)(.22f * rate)];
        var random = new System.Random(47);
        float low = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float t = (float)i / rate;
            float noise = (float)random.NextDouble() * 2 - 1;
            low = Mathf.Lerp(low, noise, .18f);
            samples[i] = (noise * .65f + low * .35f + Mathf.Sin(t * 190 * 6.28318f) * .15f)
                * Mathf.Exp(-t * 24);
        }
        var clip = AudioClip.Create("Rifle shot", samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
