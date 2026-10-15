using UnityEngine;

// AI owns world movement; the Animator only deforms the model in place.
public sealed class CampusCharacterAnimation : MonoBehaviour
{
    static readonly int Speed = Animator.StringToHash("Speed");
    static readonly int Listening = Animator.StringToHash("Listening");
    public Animator Animator { get; private set; }
    public float MovementSpeed { get; private set; }
    CampusFox fox;
    CampusDog dog;
    CampusWolf wolf;
    Vector3 previousPosition;
    float nextIdleGesture;
    CampusWolf.Behavior previousWolfState;

    void Awake()
    {
        Animator = GetComponentInChildren<Animator>();
        fox = GetComponent<CampusFox>();
        dog = GetComponent<CampusDog>();
        wolf = GetComponent<CampusWolf>();
        if(GetComponent<CampusCharacterFootsteps>()==null)gameObject.AddComponent<CampusCharacterFootsteps>();
        previousPosition = transform.position;
        nextIdleGesture = Time.time + 14;
        if (Animator != null)
        {
            Animator.applyRootMotion = false;
            Animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
        }
    }

    void LateUpdate()
    {
        Vector3 displacement = transform.position - previousPosition;
        previousPosition = transform.position;
        if (Animator == null) return;
        var session = CampusSession.Instance;
        bool active = session != null && session.Started && !session.Paused && !session.Finished;
        Animator.speed = active ? 1 : 0;
        if (!active) return;
        displacement.y = 0;
        // Teleports must not become a spurious running animation.
        MovementSpeed = displacement.sqrMagnitude < .25f && Time.deltaTime > 0
            ? displacement.magnitude / Time.deltaTime : 0;
        Animator.SetFloat(Speed, MovementSpeed, .1f, Time.deltaTime);
        bool searching = fox != null && (fox.State == CampusFox.Behavior.Search || fox.State == CampusFox.Behavior.DoorWait);
        Animator.SetBool(Listening, searching);
        if (wolf != null)
        {
            if (wolf.State == CampusWolf.Behavior.PreparingAlert && previousWolfState != wolf.State) PlayGesture("Alert");
            previousWolfState = wolf.State;
        }
        if (dog != null && Time.time >= nextIdleGesture)
        {
            PlayGesture("Headphones");
            nextIdleGesture = Time.time + 24;
        }
    }

    public void PlayGesture(string gesture)
    {
        if (Animator == null) return;
        Animator.ResetTrigger("Greet");
        Animator.ResetTrigger("Headphones");
        Animator.ResetTrigger("Alert");
        if (dog != null) Animator.ResetTrigger("Dance");
        Animator.SetTrigger(gesture);
    }
}
