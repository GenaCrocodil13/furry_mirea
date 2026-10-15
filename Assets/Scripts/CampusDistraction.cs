using UnityEngine;

[RequireComponent(typeof(FirstPersonExplorer))]
public sealed class CampusDistraction : MonoBehaviour
{
    public int ThrowsLeft { get; private set; } = 3;
    FirstPersonExplorer player;

    void Awake() { player = GetComponent<FirstPersonExplorer>(); }

    public void Give(int count) { ThrowsLeft += Mathf.Max(0, count); }

    void Update()
    {
        if (Cursor.lockState == CursorLockMode.Locked && Input.GetKeyDown(KeyCode.Q)) Throw();
    }

    public bool Throw()
    {
        var session = CampusSession.Instance;
        if (ThrowsLeft == 0 || !player.InputEnabled || session == null || !session.Started ||
            session.Paused || session.Finished) return false;

        Transform eyes = player.view.transform;
        var chalk = GameObject.CreatePrimitive(PrimitiveType.Cube);
        chalk.name = "Thrown chalk";
        chalk.transform.position = eyes.position + eyes.forward * .48f + eyes.right * .1f - eyes.up * .12f;
        chalk.transform.localScale = new Vector3(.09f, .07f, .13f);
        chalk.GetComponent<Renderer>().material.color = new Color(.73f, .76f, .7f);
        Physics.IgnoreCollision(chalk.GetComponent<Collider>(), GetComponent<CharacterController>());
        var body = chalk.AddComponent<Rigidbody>();
        body.mass = .08f;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.linearVelocity = (eyes.forward + Vector3.up * .25f).normalized * 8f;
        body.angularVelocity = Random.insideUnitSphere * 8f;
        chalk.AddComponent<CampusThrownDistraction>();
        Destroy(chalk, 12f);
        ThrowsLeft--;
        return true;
    }
}

public sealed class CampusThrownDistraction : MonoBehaviour
{
    bool landed;

    void OnCollisionEnter(Collision collision)
    {
        if (landed) return;
        landed = true;
        CampusNoise.Emit(transform.position, 11f);
        AudioSource.PlayClipAtPoint(CampusAudio.MakeStep(), transform.position, .55f);
    }
}
