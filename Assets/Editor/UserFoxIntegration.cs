using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class UserFoxIntegration
{
    const string Model = "Assets/Characters/Models/lisa_user.fbx";
    const string Prefab = "Assets/Characters/Prefabs/lisa_user.prefab";
    const string Textures = "Assets/Characters/Textures/UserFox/";

    [MenuItem("Furr/Characters/Add user fox to campus")]
    public static void Integrate()
    {
        AssetDatabase.Refresh();
        Texture("lisa_albedo.png", false, true);
        Texture("lisa_normal.png", true, false);
        Texture("lisa_metal_smooth.png", false, false);
        var importer = (ModelImporter)AssetImporter.GetAtPath(Model);
        if (importer == null) throw new Exception("Missing user fox FBX");
        importer.animationType = ModelImporterAnimationType.Generic;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.importAnimation = false;
        importer.importCameras = false;
        importer.importLights = false;
        importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
        importer.SaveAndReimport();

        const string materialPath = "Assets/Characters/Materials/lisa_user_head.mat";
        var face = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (face == null) { face = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(face, materialPath); }
        face.color = Color.white;
        face.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Textures + "lisa_albedo.png");
        face.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Textures + "lisa_normal.png"));
        face.EnableKeyword("_NORMALMAP");
        face.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Textures + "lisa_metal_smooth.png"));
        face.SetFloat("_GlossMapScale", 1);
        face.EnableKeyword("_METALLICGLOSSMAP");
        EditorUtility.SetDirty(face);

        var root = new GameObject("Lisa");
        var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Model), root.transform);
        foreach (var renderer in model.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            if (renderer.sharedMesh == null || renderer.bones.Length == 0 || renderer.bones.Any(x => x == null))
                throw new Exception("Invalid skin: " + renderer.name);
            renderer.quality = SkinQuality.Bone4;
            var materials = renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
            {
                if (renderer.name == "Lisa_Head") materials[i] = face;
                else
                {
                    string name = materials[i].name.Replace(" (Instance)", "");
                    materials[i] = AssetDatabase.LoadAssetAtPath<Material>("Assets/Characters/Materials/v3_" + name + ".mat");
                    if (materials[i] == null) throw new Exception("Missing body material: " + name);
                }
            }
            renderer.sharedMaterials = materials;
        }
        var bones = model.GetComponentsInChildren<Transform>();
        // Lower the existing A-pose arms without changing the model's bind poses.
        foreach (var arm in bones.Where(x => x.name == "upperarm01.L" || x.name == "upperarm01.R"))
        {
            float side = Mathf.Sign(root.transform.InverseTransformPoint(arm.position).x);
            arm.Rotate(root.transform.forward, -side * 28, Space.World);
        }
        var npc = root.AddComponent<CampusFox>();
        npc.head = bones.First(x => x.name == "head");
        var collider = root.GetComponent<CharacterController>();
        collider.center = new Vector3(0, .9f, 0); collider.height = 1.8f; collider.radius = .27f;
        collider.stepOffset = .2f;
        PrefabUtility.SaveAsPrefabAsset(root, Prefab);
        UnityEngine.Object.DestroyImmediate(root);
        AssetDatabase.SaveAssets();

        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Campus.unity");
        AddToOpenScene();
        UnityEngine.Object.FindAnyObjectByType<FirstPersonExplorer>().flashlight.intensity = 1.6f;
        EditorSceneManager.SaveScene(scene);
        Debug.Log("USER_FOX_INTEGRATION_OK");
    }

    public static void AddToOpenScene()
    {
        if (UnityEngine.Object.FindAnyObjectByType<CampusFox>() != null) return;
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
        if (prefab == null) return;
        var npc = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        npc.transform.SetPositionAndRotation(new Vector3(0, .02f, 5f), Quaternion.Euler(0, 180, 0));
    }

    static void Texture(string filename, bool normal, bool srgb)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(Textures + filename);
        if (importer == null) throw new Exception("Missing texture: " + filename);
        importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        importer.sRGBTexture = srgb;
        importer.maxTextureSize = 4096;
        importer.SaveAndReimport();
    }

    public static void IntegrateAndBuild() { Integrate(); CampusBuilder.Build(); }
}
