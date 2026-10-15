using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Opt-in standalone verification; never runs during a normal game.
public sealed class CampusAnimationCheck : MonoBehaviour
{
    readonly List<string> checks = new List<string>();
    readonly List<string> errors = new List<string>();
    string output;
    void OnEnable() { Application.logMessageReceived += Record; }
    void OnDisable() { Application.logMessageReceived -= Record; }
    void Record(string message, string trace, LogType type)
    { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) errors.Add(message); }
    void Check(bool passed, string text) { checks.Add((passed ? "PASS: " : "FAIL: ") + text); }

    public IEnumerator Run(FirstPersonExplorer player)
    {
        output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../..", "QA", "Characters", "Animation"));
        Directory.CreateDirectory(output);
        player.InputEnabled = false;
        var fox = FindAnyObjectByType<CampusFox>();
        var dog = FindAnyObjectByType<CampusDog>();
        var wolf = FindAnyObjectByType<CampusWolf>();
        var characters = new[] { fox.gameObject, dog.gameObject, wolf.gameObject };
        foreach (var character in characters)
        {
            var animation = character.GetComponent<CampusCharacterAnimation>();
            var skin = character.GetComponentInChildren<SkinnedMeshRenderer>();
            Check(animation != null && animation.Animator != null && animation.Animator.runtimeAnimatorController != null,
                character.name + " has a connected animation controller");
            Check(skin != null && skin.bones.Length >= 20 && skin.sharedMesh.bindposes.Length >= 20,
                character.name + " uses a skinned skeleton");
            if (skin != null) checks.Add("INFO: " + character.name + " initial bounds=" + skin.bounds + " scale=" + skin.transform.lossyScale);
            animation.Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            Check(animation != null && !animation.Animator.applyRootMotion,
                character.name + " animation does not duplicate AI movement");
        }
        // First exercise actual chasing, then isolate motion for visual inspection.
        player.Teleport(new Vector3(0, .05f, 10), 180);
        CampusNoise.Emit(player.transform.position, 9);
        yield return new WaitForSeconds(.55f);
        var foxAnimation = fox.GetComponent<CampusCharacterAnimation>();
        Check(fox.State == CampusFox.Behavior.Chase && foxAnimation.MovementSpeed > 2.8f,
            "Fox pursuit drives the running animation from real displacement");
        Check(ClipWeight(foxAnimation.Animator, "Run") > .65f, "Run take is active during pursuit");
        fox.enabled = false;
        wolf.enabled = false;
        var controller = fox.GetComponent<CharacterController>();
        var skinFox = fox.GetComponentInChildren<SkinnedMeshRenderer>();
        var before = new Mesh(); skinFox.BakeMesh(before);
        Place(fox.transform, controller, new Vector3(0, .04f, 5), 0);
        for (int i = 0; i < 55; i++)
        { controller.Move((Vector3.forward*1.4f+Vector3.down*2)*Time.deltaTime); yield return null; }
        Check(ClipWeight(foxAnimation.Animator, "Walk") > .8f, "Walk take follows patrol speed");
        var after = new Mesh(); skinFox.BakeMesh(after);
        float changed = 0;
        var a = before.vertices; var b = after.vertices;
        for (int i = 0; i < a.Length; i++) changed = Mathf.Max(changed,
            skinFox.transform.TransformVector(a[i]-b[i]).magnitude);
        checks.Add("INFO: Maximum local deformation="+changed);
        Check(changed > .08f && changed < .9f, "Animation deforms the mesh with bounded limb movement");
        Destroy(before); Destroy(after);
        Capture(fox.transform.position+new Vector3(1.35f, 1.25f, 2.5f), fox.transform.position+Vector3.up*.85f, "game-walk.png");
        for (int i = 0; i < 40; i++)
        { controller.Move((Vector3.forward*3.25f+Vector3.down*2)*Time.deltaTime); yield return null; }
        Check(ClipWeight(foxAnimation.Animator, "Run") > .9f, "Run take follows chase speed");
        Capture(fox.transform.position+new Vector3(1.35f, 1.25f, 2.5f), fox.transform.position+Vector3.up*.85f, "game-run.png");
        Vector3 stopped = fox.transform.position;
        yield return new WaitForSeconds(.5f);
        Check(ClipWeight(foxAnimation.Animator, "Idle") > .9f, "Stopping blends back to idle");
        Check(Vector3.Distance(stopped, fox.transform.position) < .001f, "Idle clips do not move the character root");
        foxAnimation.Animator.SetBool("Listening", true);
        foxAnimation.enabled = false;
        yield return new WaitForSeconds(.3f);
        Check(foxAnimation.Animator.GetCurrentAnimatorStateInfo(0).IsName("Listen"), "Search/listening take can play");
        foxAnimation.Animator.SetBool("Listening", false);
        foxAnimation.enabled = true;

        player.Teleport(new Vector3(2.9f, .05f, -21.7f), 90);
        dog.Interact(player);
        yield return new WaitForSeconds(.7f);
        var dogAnimation = dog.GetComponent<CampusCharacterAnimation>();
        Check(dogAnimation.Animator.GetCurrentAnimatorStateInfo(0).IsName("Greet"), "Talking to Nikita triggers his greeting");
        Capture(new Vector3(2.1f, 1.25f, -21.7f),
            dog.transform.position+Vector3.up*.9f, "game-nikita-greet.png");
        dogAnimation.PlayGesture("Headphones");
        yield return new WaitForSeconds(1.15f);
        Check(dogAnimation.Animator.GetCurrentAnimatorStateInfo(0).IsName("Headphones"), "Headphone adjustment take plays");
        Capture(new Vector3(2.1f, 1.25f, -21.7f),
            dog.transform.position+Vector3.up*.9f, "game-nikita-headphones.png");
        int chalkAfterGift = player.GetComponent<CampusDistraction>().ThrowsLeft;
        dog.Interact(player);
        dog.Interact(player);
        yield return new WaitForSeconds(.6f);
        Check(dogAnimation.Animator.GetCurrentAnimatorStateInfo(0).IsName("Dance"),
            "Nikita dances after the third conversation");
        Check(player.GetComponent<CampusDistraction>().ThrowsLeft == chalkAfterGift,
            "Repeated conversations do not grant extra chalk");
        Capture(new Vector3(2.1f, 1.25f, -21.7f),
            dog.transform.position+Vector3.up*.9f, "game-nikita-dance.png");
        yield return new WaitForSeconds(2f);
        Check(dogAnimation.Animator.GetCurrentAnimatorStateInfo(0).IsName("Locomotion"),
            "Nikita returns to idle after dancing");
        wolf.enabled = true;
        player.Teleport(new Vector3(34, .05f, 11), 180);
        yield return new WaitForSeconds(.55f);
        var wolfAnimation = wolf.GetComponent<CampusCharacterAnimation>();
        Check(wolf.State == CampusWolf.Behavior.PreparingAlert &&
            wolfAnimation.Animator.GetCurrentAnimatorStateInfo(0).IsName("Alert"), "Spotting the player triggers Ulyadin's alert gesture");
        Capture(wolf.transform.position+wolf.transform.forward*2.6f+Vector3.up*1.2f,
            wolf.transform.position+Vector3.up*.9f, "game-ulyadin-alert.png");
        wolf.enabled = false;

        Place(fox.transform, controller, new Vector3(-7.7f, .04f, -20), 270);
        for (int i = 0; i < 170; i++)
        { controller.Move((Vector3.left*1.4f+Vector3.down*2)*Time.deltaTime); yield return null; }
        Check(fox.transform.position.y > .65f && ClipWeight(foxAnimation.Animator, "Walk") > .7f,
            "Walking character climbs the entrance staircase without root-motion conflicts");
        var placement = fox.GetComponent<CampusFootPlacement>();
        Check(placement != null && placement.MaximumCorrection > .04f && placement.MaximumCorrection < .5f,
            "Leg IK adapts the feet to stair heights with bounded correction");
        Capture(fox.transform.position+new Vector3(2.4f, 1.3f, -.8f), fox.transform.position+Vector3.up*.9f, "game-stairs.png");
        checks.Add("INFO: Final bounds="+skinFox.bounds);
        Check(skinFox.bounds.size.y > 1.3f && skinFox.bounds.size.y < 2.1f, "Skinned bounds remain suitable for culling");
        foreach (var error in errors) checks.Add("RUNTIME ERROR: " + error);
        bool passed = !checks.Exists(x => x.StartsWith("FAIL") || x.StartsWith("RUNTIME ERROR"));
        checks.Insert(0, passed ? "PASS: Campus animation checks" : "FAIL: Campus animation checks");
        File.WriteAllLines(Path.Combine(output, "runtime-checks.txt"), checks);
        Debug.Log("CAMPUS_QA_ANIMATION_"+(passed ? "PASS" : "FAIL"));
        Application.Quit(passed ? 0 : 1);
    }

    static float ClipWeight(Animator animator, string name)
    {
        float weight = 0;
        foreach (var info in animator.GetCurrentAnimatorClipInfo(0)) if (info.clip.name == name) weight += info.weight;
        return weight;
    }
    static void Place(Transform target, CharacterController controller, Vector3 position, float yaw)
    { controller.enabled = false; target.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0)); controller.enabled = true; }
    void Capture(Vector3 position, Vector3 lookAt, string filename)
    {
        var cameraObject = new GameObject("Animation QA camera");
        var camera = cameraObject.AddComponent<Camera>();
        cameraObject.transform.SetPositionAndRotation(position, Quaternion.LookRotation(lookAt-position));
        camera.fieldOfView = 43; camera.nearClipPlane = .08f; camera.farClipPlane = 30;
        camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.03f, .04f, .045f);
        var target = new RenderTexture(1000, 800, 24);
        camera.targetTexture = target;
        camera.Render();
        var previous = RenderTexture.active;
        RenderTexture.active = target;
        var image = new Texture2D(1000, 800, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0,0,1000,800),0,0); image.Apply();
        File.WriteAllBytes(Path.Combine(output, filename), image.EncodeToPNG());
        RenderTexture.active = previous;
        camera.targetTexture = null;
        target.Release(); Destroy(target); Destroy(image); Destroy(cameraObject);
    }
}
