using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class WeaponIntegration
{
    const string WeaponModel = "Assets/Weapons/ak47.fbx";
    const string ArmsModel = "Assets/Weapons/fox_ak_arms.fbx";
    const string TextureFolder = "Assets/Weapons/Textures/";
    const string SleevePath = "Assets/Weapons/fps_sleeve.mat";

    [MenuItem("Furr/Weapons/Install AK-47 and furry arms")]
    public static void Install()
    {
        AssetDatabase.Refresh();
        Texture("ak_albedo.png", false, true);
        Texture("ak_normal.png", true, false);
        Texture("ak_metal_smooth.png", false, false);
        var weapon = (ModelImporter)AssetImporter.GetAtPath(WeaponModel);
        var arms = (ModelImporter)AssetImporter.GetAtPath(ArmsModel);
        if (weapon == null || arms == null) throw new Exception("AK-47 or arm model missing");
        weapon.importAnimation = false; weapon.importCameras = false; weapon.importLights = false;
        arms.importAnimation = false; arms.importCameras = false; arms.importLights = false;
        weapon.SaveAndReimport(); arms.SaveAndReimport();

        const string materialPath = "Assets/Weapons/ak47.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null) { material = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(material, materialPath); }
        material.color = Color.white;
        material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(TextureFolder + "ak_albedo.png");
        material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(TextureFolder + "ak_normal.png"));
        material.EnableKeyword("_NORMALMAP");
        material.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(TextureFolder + "ak_metal_smooth.png"));
        material.EnableKeyword("_METALLICGLOSSMAP");
        EditorUtility.SetDirty(material);
        const string flashPath = "Assets/Weapons/muzzle_flash.mat";
        if (AssetDatabase.LoadAssetAtPath<Material>(flashPath) == null)
        {
            var flashMaterial = new Material(Shader.Find("Unlit/Color"));
            flashMaterial.color = new Color(1f, .72f, .25f);
            AssetDatabase.CreateAsset(flashMaterial, flashPath);
        }
        var sleeveMaterial = AssetDatabase.LoadAssetAtPath<Material>(SleevePath);
        if (sleeveMaterial == null)
        {
            sleeveMaterial = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(sleeveMaterial, SleevePath);
        }
        sleeveMaterial.color = new Color(.035f, .04f, .04f);
        sleeveMaterial.SetFloat("_Glossiness", .18f);
        EditorUtility.SetDirty(sleeveMaterial);
        AssetDatabase.SaveAssets();

        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Campus.unity");
        if (!AddToOpenScene()) throw new Exception("Cannot add weapon to player");
        EditorSceneManager.SaveScene(scene);
        Debug.Log("AK47_INTEGRATION_OK");
    }

    public static bool AddToOpenScene()
    {
        var player = UnityEngine.Object.FindAnyObjectByType<FirstPersonExplorer>();
        if (player == null || player.view == null) return false;
        var existing = player.GetComponent<CampusRifle>();
        if (existing != null)
        {
            PositionView(existing.weaponRoot);
            foreach (var renderer in existing.weaponRoot.GetComponentsInChildren<Renderer>())
                if (renderer.name.Contains("Sleeve")) renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(SleevePath);
            ConfigureLighting(player, existing.weaponRoot);
            return true;
        }
        var gunAsset = AssetDatabase.LoadAssetAtPath<GameObject>(WeaponModel);
        var armsAsset = AssetDatabase.LoadAssetAtPath<GameObject>(ArmsModel);
        var gunMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Weapons/ak47.mat");
        var sleeveMaterial = AssetDatabase.LoadAssetAtPath<Material>(SleevePath);
        if (gunAsset == null || armsAsset == null || gunMaterial == null) return false;

        var view = new GameObject("AK-47 and furry arms").transform;
        view.SetParent(player.view.transform, false);
        PositionView(view);
        var gun = (GameObject)PrefabUtility.InstantiatePrefab(gunAsset, view);
        gun.transform.localPosition = new Vector3(.10f, -.15f, .48f);
        foreach (var renderer in gun.GetComponentsInChildren<Renderer>()) renderer.sharedMaterial = gunMaterial;
        var arms = (GameObject)PrefabUtility.InstantiatePrefab(armsAsset, view);
        foreach (var renderer in arms.GetComponentsInChildren<Renderer>())
        {
            string materialName = renderer.name.Contains("Fur") ? "v3_fox_FurV3.mat" : "v3_fox_BodyV3.mat";
            renderer.sharedMaterial = renderer.name.Contains("Sleeve") ? sleeveMaterial
                : AssetDatabase.LoadAssetAtPath<Material>("Assets/Characters/Materials/" + materialName);
            if (renderer.sharedMaterial == null) throw new Exception("Missing furry arm material: " + materialName);
        }
        int viewLayer = LayerMask.NameToLayer("Ignore Raycast");
        foreach (var part in view.GetComponentsInChildren<Transform>()) part.gameObject.layer = viewLayer;
        ConfigureLighting(player, view);

        var flash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        flash.name = "Muzzle flash"; flash.transform.SetParent(view, false);
        flash.transform.localPosition = new Vector3(.10f, -.08f, 1.10f);
        flash.transform.localScale = new Vector3(.045f, .045f, .11f);
        UnityEngine.Object.DestroyImmediate(flash.GetComponent<Collider>());
        flash.layer = LayerMask.NameToLayer("Ignore Raycast");
        flash.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Weapons/muzzle_flash.mat");
        var light = flash.AddComponent<Light>(); light.type = LightType.Point; light.range = 2; light.intensity = 2;
        light.color = new Color(1, .65f, .3f);
        flash.SetActive(false);

        var rifle = player.gameObject.AddComponent<CampusRifle>();
        rifle.player = player; rifle.view = player.view; rifle.weaponRoot = view; rifle.muzzleFlash = flash;
        return true;
    }

    static void Texture(string filename, bool normal, bool srgb)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(TextureFolder + filename);
        if (importer == null) throw new Exception("Missing AK texture: " + filename);
        importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        importer.sRGBTexture = srgb;
        importer.maxTextureSize = 2048;
        importer.SaveAndReimport();
    }

    static void ConfigureLighting(FirstPersonExplorer player, Transform view)
    {
        int layer = LayerMask.NameToLayer("Ignore Raycast");
        player.flashlight.cullingMask &= ~(1 << layer);
        var fill = view.Find("Weapon fill");
        if (fill == null)
        {
            fill = new GameObject("Weapon fill").transform;
            fill.SetParent(view, false);
        }
        fill.localPosition = new Vector3(0, -.12f, .52f);
        fill.gameObject.layer = layer;
        var light = fill.GetComponent<Light>();
        if (light == null) light = fill.gameObject.AddComponent<Light>();
        light.type = LightType.Point; light.range = 2; light.intensity = .42f;
        light.color = new Color(.84f, .91f, .86f); light.cullingMask = 1 << layer;
    }

    static void PositionView(Transform view)
    {
        view.localPosition = new Vector3(.02f, -.03f, .05f);
        view.localScale = Vector3.one * .72f;
    }

    public static void InstallAndBuild() { Install(); CampusBuilder.Build(); }
}
