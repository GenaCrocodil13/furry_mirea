using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class StealthIntegration
{
    const string ScenePath = "Assets/Scenes/Campus.unity";

    [MenuItem("Furr/Stealth/Install stealth prototype")]
    public static void Install()
    {
        // Keep the weapon assets for later, but remove the current first-person weapon view.
        NewCharacterIntegration.Integrate();
        var scene = EditorSceneManager.OpenScene(ScenePath);
        var player = Object.FindAnyObjectByType<FirstPersonExplorer>();
        if (player == null) throw new System.Exception("Player is missing from campus scene");
        var rifle = player.GetComponent<CampusRifle>();
        if (rifle != null)
        {
            if (rifle.weaponRoot != null) Object.DestroyImmediate(rifle.weaponRoot.gameObject);
            Object.DestroyImmediate(rifle);
        }
        var oldView = player.view.transform.Find("AK-47 and furry arms");
        if (oldView != null) Object.DestroyImmediate(oldView.gameObject);
        if (player.GetComponent<CampusDistraction>() == null)
            player.gameObject.AddComponent<CampusDistraction>();

        var fox = Object.FindAnyObjectByType<CampusFox>();
        if (fox == null) throw new System.Exception("Lisa is missing from campus scene");
        foreach (var capsule in fox.GetComponents<CapsuleCollider>()) Object.DestroyImmediate(capsule);
        var controller = fox.GetComponent<CharacterController>();
        if (controller == null) controller = fox.gameObject.AddComponent<CharacterController>();
        controller.center = new Vector3(0, .9f, 0);
        controller.height = 1.8f;
        controller.radius = .27f;
        controller.stepOffset = .2f;
        fox.transform.SetPositionAndRotation(new Vector3(0, .02f, 5f), Quaternion.Euler(0, 180, 0));

        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("STEALTH_INTEGRATION_OK");
    }

    public static void InstallAndBuild() { Install(); CampusBuilder.Build(); }
}
