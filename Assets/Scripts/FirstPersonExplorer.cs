using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class FirstPersonExplorer : MonoBehaviour
{
    public Camera view;
    public Light flashlight;
    public Light proximityLight;
    public float sensitivity = 1.8f;
    public float jumpHeight = .85f;
    const float Gravity = 18f;
    public bool InputEnabled { get; set; } = true;
    public bool IsCrouching { get; private set; }
    public CampusInteractable Target { get; private set; }
    CharacterController controller;
    float pitch, fallSpeed, stepTimer, bob, eyeHeight = 1.65f;
    AudioSource footsteps;
    AudioClip step;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        footsteps = gameObject.AddComponent<AudioSource>();
        footsteps.spatialBlend = 0;
        step = CampusAudio.MakeStep();
    }

    void Update()
    {
        if (!InputEnabled || Cursor.lockState != CursorLockMode.Locked) { Target = null; return; }
        transform.Rotate(0, Input.GetAxisRaw("Mouse X") * sensitivity, 0);
        pitch = Mathf.Clamp(pitch - Input.GetAxisRaw("Mouse Y") * sensitivity, -80, 80);
        view.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
        Vector2 axes = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        SetCrouched(Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl));
        bool sprint = !IsCrouching && Input.GetKey(KeyCode.LeftShift);
        if (Input.GetKeyDown(KeyCode.Space)) TryJump();
        Move(axes, sprint, Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.F)) ToggleFlashlight();
        RefreshTarget();
        if (Input.GetKeyDown(KeyCode.E) && Target != null) Target.Interact(this);
    }

    public void Move(Vector2 axes, bool sprint, float delta)
    {
        axes = Vector2.ClampMagnitude(axes, 1);
        sprint &= !IsCrouching;
        if (controller.isGrounded && fallSpeed < 0) fallSpeed = -2;
        bool wasGrounded = controller.isGrounded;
        fallSpeed = Mathf.Max(fallSpeed - Gravity * delta, -30);
        Vector3 direction = transform.right * axes.x + transform.forward * axes.y;
        var collision = controller.Move((direction * (IsCrouching ? 1.4f : sprint ? 4.4f : 2.5f) + Vector3.up * fallSpeed) * delta);
        if ((collision & CollisionFlags.Above) != 0 && fallSpeed > 0) fallSpeed = 0;
        if (!wasGrounded && controller.isGrounded && fallSpeed < -3 && InputEnabled)
        {
            footsteps.PlayOneShot(step, .3f);
            if (CampusSession.Instance != null && CampusSession.Instance.Started && !CampusSession.Instance.Paused && !CampusSession.Instance.Finished)
                CampusNoise.Emit(transform.position, 6f);
        }
        bool walking = controller.isGrounded && new Vector2(controller.velocity.x, controller.velocity.z).magnitude > .15f;
        bob = walking ? bob + delta * (IsCrouching ? 5 : sprint ? 12 : 8) : 0;
        eyeHeight = Mathf.MoveTowards(eyeHeight, IsCrouching ? 1.07f : 1.65f, delta * 3);
        view.transform.localPosition = new Vector3(0, eyeHeight + (walking ? Mathf.Sin(bob) * (IsCrouching ? .01f : .025f) : 0), 0);
        stepTimer -= delta;
        if (walking && stepTimer <= 0)
        {
            footsteps.pitch = Random.Range(.85f, 1.1f);
            footsteps.PlayOneShot(step, IsCrouching ? .055f : sprint ? .22f : .13f);
            if (InputEnabled && CampusSession.Instance != null && CampusSession.Instance.Started &&
                !CampusSession.Instance.Paused && !CampusSession.Instance.Finished)
                CampusNoise.Emit(transform.position, IsCrouching ? 1.8f : sprint ? 9f : 4.5f);
            stepTimer = IsCrouching ? .7f : sprint ? .32f : .49f;
        }
    }

    public bool TryJump()
    {
        if (!InputEnabled || IsCrouching || !controller.isGrounded || fallSpeed > 0) return false;
        fallSpeed = Mathf.Sqrt(2 * Gravity * jumpHeight);
        return true;
    }

    public void SetCrouched(bool crouch)
    {
        if (crouch == IsCrouching) return;
        if (!crouch && Physics.CheckCapsule(transform.position + Vector3.up * .3f,
            transform.position + Vector3.up * 1.5f, controller.radius * .95f,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return;
        IsCrouching = crouch;
        controller.height = crouch ? 1.15f : 1.8f;
        controller.center = new Vector3(0, controller.height * .5f, 0);
        controller.stepOffset = crouch ? .15f : .25f;
    }

    public void ToggleFlashlight() { flashlight.enabled = !flashlight.enabled; }

    public void RefreshTarget()
    {
        Target = Physics.Raycast(view.transform.position, view.transform.forward, out RaycastHit hit, 2.7f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
            ? hit.collider.GetComponentInParent<CampusInteractable>() : null;
    }

    public void Teleport(Vector3 position, float yaw = 0)
    {
        controller.enabled = false;
        transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));
        controller.enabled = true;
        fallSpeed = 0;
        pitch = 0;
        view.transform.localRotation = Quaternion.identity;
    }
}
