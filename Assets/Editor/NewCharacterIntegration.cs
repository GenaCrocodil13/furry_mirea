using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class NewCharacterIntegration
{
    const string Textures = "Assets/Characters/Textures/NewCharacters/";
    const string Materials = "Assets/Characters/Materials/";

    [MenuItem("Furr/Characters/Add new trio to campus")]
    public static void Integrate()
    {
        AssetDatabase.Refresh();
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Campus.unity");
        var oldFox = UnityEngine.Object.FindAnyObjectByType<CampusFox>();
        if (oldFox != null) UnityEngine.Object.DestroyImmediate(oldFox.gameObject);
        var oldWolf = UnityEngine.Object.FindAnyObjectByType<CampusWolf>();
        if (oldWolf != null) UnityEngine.Object.DestroyImmediate(oldWolf.gameObject);
        var oldDog = UnityEngine.Object.FindAnyObjectByType<CampusDog>();
        if (oldDog != null) UnityEngine.Object.DestroyImmediate(oldDog.gameObject);
        AddToOpenScene();
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("NEW_CHARACTERS_INTEGRATED");
    }

    public static void AddToOpenScene()
    {
        if (UnityEngine.Object.FindAnyObjectByType<CampusFox>() == null)
        {
            var fox = Add("Аня", "lisa_ania2", new Vector3(0, .02f, 5f), 180);
            var collider = fox.AddComponent<CharacterController>();
            collider.center = new Vector3(0, .9f, 0);
            collider.height = 1.8f; collider.radius = .27f; collider.stepOffset = .2f;
            fox.AddComponent<CampusFox>();
            fox.AddComponent<CampusFootPlacement>();
        }
        if (UnityEngine.Object.FindAnyObjectByType<CampusWolf>() == null)
        {
            var wolf = Add("Улядин", "wolf_yla", new Vector3(34, .02f, 5f), 0);
            var collider = wolf.AddComponent<CapsuleCollider>();
            collider.center = new Vector3(0, .87f, 0);
            collider.height = 1.74f; collider.radius = .3f;
            wolf.AddComponent<CampusWolf>();
        }
        if (UnityEngine.Object.FindAnyObjectByType<CampusDog>() == null)
        {
            var dog = Add("Никита", "dog_nikita", new Vector3(4.4f, .02f, -21.7f), -70);
            var collider = dog.AddComponent<CapsuleCollider>();
            collider.center = new Vector3(0, .87f, 0);
            collider.height = 1.74f; collider.radius = .3f;
            dog.AddComponent<CampusDog>();
        }
    }

    static GameObject Add(string name, string stem, Vector3 position, float yaw)
    {
        var asset = CampusAnimationAssets.Model(stem);
        if (asset == null) throw new Exception("Missing character FBX: " + stem);
        var material = CharacterMaterial(stem);
        var root = new GameObject(name);
        var model = (GameObject)PrefabUtility.InstantiatePrefab(asset, root.transform);
        model.name = stem + " model";
        var animator = model.GetComponent<Animator>();
        if (animator == null) animator = model.AddComponent<Animator>();
        animator.runtimeAnimatorController = CampusAnimationAssets.Controller(stem);
        animator.applyRootMotion = false;
        var renderers = model.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) throw new Exception("Character has no renderers: " + stem);
        foreach (var renderer in renderers)
        {
            renderer.sharedMaterial = material;
        }
        // Animation bounds include a safety margin; size the actor from its
        // actual rest mesh so those margins do not shrink it or lift its feet.
        Bounds bounds = RestBounds(renderers[0]);
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(RestBounds(renderers[i]));
        if (bounds.size.y < .01f) throw new Exception("Character has no height: " + stem);
        model.transform.localScale *= 1.75f / bounds.size.y;
        bounds = RestBounds(renderers[0]);
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(RestBounds(renderers[i]));
        model.transform.position += Vector3.up * -bounds.min.y;
        foreach (var renderer in renderers)
            if (renderer is SkinnedMeshRenderer skin)
            {
                // Generic root bones can use a rotated bone coordinate frame.
                // Anchor visibility bounds to the upright model instead.
                skin.rootBone = model.transform;
                Bounds extent = RestBounds(renderer, model.transform);
                extent.Expand(new Vector3(.5f, .16f, .9f));
                skin.localBounds = extent;
                skin.updateWhenOffscreen = false;
            }
        root.transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));
        root.AddComponent<CampusCharacterAnimation>();
        return root;
    }

    static Bounds RestBounds(Renderer renderer, Transform space = null)
    {
        var mesh = renderer is SkinnedMeshRenderer skin ? skin.sharedMesh : renderer.GetComponent<MeshFilter>().sharedMesh;
        Bounds local = mesh.bounds;
        Vector3 centre = renderer.transform.TransformPoint(local.center);
        var world = new Bounds(space == null ? centre : space.InverseTransformPoint(centre), Vector3.zero);
        for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
                for (int z = -1; z <= 1; z += 2)
                {
                    Vector3 corner = renderer.transform.TransformPoint(local.center + Vector3.Scale(local.extents, new Vector3(x,y,z)));
                    world.Encapsulate(space == null ? corner : space.InverseTransformPoint(corner));
                }
        return world;
    }

    static Material CharacterMaterial(string stem)
    {
        string materialPath = Materials + stem + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null)
        {
            material = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(material, materialPath);
        }
        material.color = Color.white;
        material.mainTexture = CharacterTexture(stem + "_albedo.png", false, true);
        material.SetTexture("_BumpMap", CharacterTexture(stem + "_normal.png", true, false));
        material.EnableKeyword("_NORMALMAP");
        material.SetTexture("_MetallicGlossMap", CharacterTexture(stem + "_metal_smooth.png", false, false));
        material.SetFloat("_GlossMapScale", 1);
        material.EnableKeyword("_METALLICGLOSSMAP");
        EditorUtility.SetDirty(material);
        return material;
    }

    static Texture2D CharacterTexture(string filename, bool normal, bool srgb)
    {
        string path = Textures + filename;
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) throw new Exception("Missing character texture: " + path);
        var type = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        if (importer.textureType != type || importer.sRGBTexture != srgb || importer.maxTextureSize != 2048)
        {
            importer.textureType = type;
            importer.sRGBTexture = srgb;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
}
