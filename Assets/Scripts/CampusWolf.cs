using UnityEngine;

public sealed class CampusWolf : MonoBehaviour
{
    public enum Behavior { Guard, PreparingAlert, Cooldown }

    public Behavior State { get; private set; } = Behavior.Guard;
    public Vector3 LastHeardPosition { get; private set; }

    const float ViewDistance = 9f;
    const float AlertDelay = 1.5f;
    const float AlertCooldown = 12f;
    const float AlertRadius = 55f;

    Quaternion homeRotation;
    Vector3 lastKnownPosition;
    float alertAt;
    float cooldownUntil;
    bool emittingAlert;

    void Start() { homeRotation = transform.rotation; }

    void OnEnable() { CampusNoise.Emitted += Hear; }
    void OnDisable() { CampusNoise.Emitted -= Hear; }

    void Update()
    {
        var session = CampusSession.Instance;
        if (session == null || !session.Started || session.Paused || session.Finished) return;

        if (CanSee(session.player))
        {
            lastKnownPosition = session.player.transform.position;
            if (State == Behavior.Guard) BeginAlert();
        }

        if (State == Behavior.PreparingAlert && Time.time >= alertAt)
        {
            State = Behavior.Cooldown;
            cooldownUntil = Time.time + AlertCooldown;
            emittingAlert = true;
            try { CampusNoise.Emit(lastKnownPosition, AlertRadius); }
            finally { emittingAlert = false; }
            session.Notify("Улядин поднял тревогу. Аня идёт на шум!");
        }
        else if (State == Behavior.Cooldown && Time.time >= cooldownUntil)
        {
            State = Behavior.Guard;
        }

        Quaternion target = homeRotation * Quaternion.Euler(0, Mathf.Sin(Time.time * .55f) * 32f, 0);
        if (State == Behavior.PreparingAlert)
        {
            Vector3 toward = lastKnownPosition - transform.position;
            toward.y = 0;
            if (toward.sqrMagnitude > .01f) target = Quaternion.LookRotation(toward);
        }
        transform.rotation = Quaternion.Slerp(transform.rotation, target, 1 - Mathf.Exp(-3f * Time.deltaTime));
    }

    void Hear(Vector3 position, float radius)
    {
        if (emittingAlert || State == Behavior.Cooldown) return;
        var session = CampusSession.Instance;
        if (session == null || !session.Started || session.Paused || session.Finished) return;
        if (Mathf.Abs(position.y - transform.position.y) > 2.2f ||
            Vector3.Distance(transform.position, position) > radius) return;

        LastHeardPosition = position;
        lastKnownPosition = position;
        if (State == Behavior.Guard) BeginAlert();
    }

    void BeginAlert()
    {
        State = Behavior.PreparingAlert;
        alertAt = Time.time + AlertDelay;
    }

    bool CanSee(FirstPersonExplorer player)
    {
        if (player == null || player.view == null ||
            Mathf.Abs(player.transform.position.y - transform.position.y) > 2.2f) return false;
        Vector3 toward = player.transform.position - transform.position;
        toward.y = 0;
        if (toward.sqrMagnitude > ViewDistance * ViewDistance ||
            toward.sqrMagnitude > 1.5f * 1.5f && Vector3.Dot(transform.forward, toward.normalized) < .25f)
            return false;

        Vector3 eye = transform.position + Vector3.up * 1.5f;
        Vector3 ray = player.view.transform.position - eye;
        return !Physics.Raycast(eye, ray.normalized, ray.magnitude,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }
}
