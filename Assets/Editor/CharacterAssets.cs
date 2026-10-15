using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class CharacterAssets
{
    [MenuItem("Furr/Characters/Import and validate models")]
    public static void ImportAndValidate()
    {
        ImportVersion("v1");
    }

    [MenuItem("Furr/Characters/Import and validate v2")]
    public static void ImportAndValidateV2()
    {
        ImportVersion("v2");
    }

    [MenuItem("Furr/Characters/Import fox v3")]
    public static void ImportFoxV3()
    {
        ImportVersion("v3");
    }

    private static void ImportVersion(string version)
    {
        Directory.CreateDirectory("Assets/Characters/Materials");
        Directory.CreateDirectory("Assets/Characters/Prefabs");
        Directory.CreateDirectory("QA/Characters");
        AssetDatabase.Refresh();
        var report = new List<string>();
        foreach (string kind in version == "v3" ? new[] { "fox" } : new[] { "dog", "wolf", "fox" })
        foreach (string suffix in new[] { "_" + version, "_viewarms_" + version })
        {
            string path = "Assets/Characters/Models/" + kind + suffix + ".fbx";
            var importer = (ModelImporter)AssetImporter.GetAtPath(path);
            if (importer == null) throw new Exception("Missing model: " + path);
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importAnimation = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            importer.SaveAndReimport();
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
            instance.name = kind + suffix;
            var renderers = instance.GetComponentsInChildren<SkinnedMeshRenderer>();
            if (renderers.Length == 0) throw new Exception("No skinned meshes: " + path);
            int vertices = 0;
            foreach (var renderer in renderers)
            {
                if (renderer.sharedMesh == null || renderer.bones.Length == 0) throw new Exception("Unbound renderer: " + renderer.name);
                foreach (var bone in renderer.bones)
                    if (bone == null) throw new Exception("Missing skeleton bone: " + renderer.name);
                vertices += renderer.sharedMesh.vertexCount;
                var materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    if (materials[i] == null) throw new Exception("Missing material: " + renderer.name);
                    string name = materials[i].name.Replace(" (Instance)", "");
                    string materialPath = "Assets/Characters/Materials/" + (version == "v3" ? "v3_" : "") + name + ".mat";
                    var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
                    if (material == null)
                    {
                        material = new Material(materials[i]); material.shader = Shader.Find("Standard");
                        material.SetFloat("_Glossiness", .12f);
                        AssetDatabase.CreateAsset(material, materialPath);
                    }
                    // Blender exports these diffuse values in linear space.
                    if (version == "v3" || (version == "v2" && name.Contains("V2")))
                        material.color = materials[i].color.gamma;
                    if (name.Contains("HumanFace") || name.Contains("BodyV2") || name.Contains("BodyV3"))
                    {
                        material.color = Color.white;
                        string atlas = version == "v1" ? "_head_albedo.png" : "_body_albedo_" + version + ".png";
                        material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Characters/Textures/" + kind + atlas);
                        if (material.mainTexture == null) throw new Exception("Missing face atlas: " + kind);
                    }
                    EditorUtility.SetDirty(material); materials[i] = material;
                }
                renderer.sharedMaterials = materials;
            }
            PrefabUtility.SaveAsPrefabAsset(instance, "Assets/Characters/Prefabs/" + kind + suffix + ".prefab");
            report.Add("PASS: " + kind + suffix + " / " + renderers.Length + " skinned meshes / " + vertices + " imported vertices / materials linked");
            UnityEngine.Object.DestroyImmediate(instance);
        }
        AssetDatabase.SaveAssets();
        File.WriteAllLines("QA/Characters/unity-import-" + version + ".txt", report);
        CreateReviewScene(version);
        Debug.Log("CHARACTERS_UNITY_IMPORT_OK");
    }

    [MenuItem("Furr/Characters/Open review scene")]
    public static void CreateReviewScene()
    {
        CreateReviewScene("v1");
    }

    [MenuItem("Furr/Characters/Open v2 review scene")]
    public static void CreateReviewSceneV2()
    {
        CreateReviewScene("v2");
    }

    private static void CreateReviewScene(string version)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.42f, .44f, .47f);
        RenderSettings.fog = false; RenderSettings.skybox = null;
        int index = 0;
        foreach (string kind in version == "v3" ? new[] { "fox" } : new[] { "dog", "wolf", "fox" })
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Characters/Prefabs/" + kind + "_" + version + ".prefab");
            var character = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            character.transform.position = new Vector3(version == "v3" ? 0 : (index++ - 1) * 1.25f, 0, 0);
            character.transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        var camera = new GameObject("Review Camera").AddComponent<Camera>();
        camera.transform.position = new Vector3(0, 1.25f, -5);
        camera.transform.LookAt(new Vector3(0, 1.03f, 0));
        camera.orthographic = true; camera.orthographicSize = 1.25f;
        if (version == "v3")
        {
            camera.transform.position = new Vector3(0, 1.65f, -3);
            camera.transform.LookAt(new Vector3(0, 1.63f, 0));
            camera.orthographicSize = .29f;
        }
        camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.06f, .075f, .09f);
        camera.tag = "MainCamera";
        var light = new GameObject("Key").AddComponent<Light>(); light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(45, -25, 0); light.intensity = 1.1f;
        EditorSceneManager.SaveScene(scene, "Assets/Characters/CharacterReview_" + version + ".unity");
        var target = new RenderTexture(1800, 1100, 24);
        target.antiAliasing = 4;
        camera.targetTexture = target; camera.Render();
        var old = RenderTexture.active; RenderTexture.active = target;
        var image = new Texture2D(1800, 1100, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, 1800, 1100), 0, 0); image.Apply();
        File.WriteAllBytes("QA/Characters/unity-review-" + version + ".png", image.EncodeToPNG());
        camera.targetTexture = null; RenderTexture.active = old; target.Release();
        UnityEngine.Object.DestroyImmediate(image); UnityEngine.Object.DestroyImmediate(target);
    }
}
