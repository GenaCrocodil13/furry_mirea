using System.IO;
using UnityEditor;
using UnityEngine;

// Interior courtyard footprint follows the first-floor shell in CampusBuilder.
// The paths end at the three stairwell doors; the surrounding walls must have openings there.
public static class CampusCourtyard
{
    public static void Build(Transform structure)
    {
        Directory.CreateDirectory("Assets/Generated");
        var paving = Mat("Courtyard stone", new Color(.44f, .43f, .39f));
        var path = Mat("Courtyard path", new Color(.59f, .58f, .54f));
        var grass = Mat("Courtyard grass", new Color(.10f, .20f, .13f));
        var bark = Mat("Courtyard bark", new Color(.22f, .17f, .12f));
        var foliage = Mat("Courtyard foliage", new Color(.09f, .19f, .11f));
        var foliageLight = Mat("Courtyard foliage light", new Color(.16f, .26f, .13f));
        var benchWood = Mat("Courtyard bench wood", new Color(.27f, .17f, .11f));
        var iron = Mat("Courtyard iron", new Color(.13f, .16f, .16f), .25f);

        var yard = new GameObject("Courtyard").transform;
        yard.SetParent(structure);

        // Top of the ground is y=0, the same level as the adjacent corridors.
        Box("Courtyard ground", new Vector3(20.7f, -.12f, 1f),
            new Vector3(21.8f, .24f, 33.2f), paving, yard);
        Box("West lawn", new Vector3(12.8f, .012f, -1.5f),
            new Vector3(4.1f, .024f, 20f), grass, yard, false);
        Box("East lawn", new Vector3(28.5f, .012f, -1.5f),
            new Vector3(4.1f, .024f, 20f), grass, yard, false);

        // A wide central route and branches leave room for the player to run from the fox.
        Box("Central path", new Vector3(20.7f, .016f, 1f),
            new Vector3(3.6f, .032f, 32f), path, yard, false);
        Box("West stair path", new Vector3(19.25f, .017f, 6.7f),
            new Vector3(3.1f, .034f, 2.2f), path, yard, false);
        Box("North-east stair path", new Vector3(22.35f, .018f, 10f),
            new Vector3(3.3f, .036f, 2.2f), path, yard, false);
        Box("East stair path", new Vector3(22.35f, .018f, -13.7f),
            new Vector3(3.3f, .036f, 2.2f), path, yard, false);

        // Large trees from the aerial reference; trunks are solid, foliage is visual only.
        Tree(yard, 13.1f, -10.4f, 1f, bark, foliage, foliageLight);
        Tree(yard, 13.2f, 1.1f, .9f, bark, foliageLight, foliage);
        Tree(yard, 28.3f, -5.3f, .9f, bark, foliageLight, foliage);
        Tree(yard, 28.2f, 4.4f, .8f, bark, foliage, foliageLight);

        // The pavilion sits east of the main path and remains walkable.
        Cylinder("Pavilion base", new Vector3(25.2f, .055f, .1f),
            new Vector3(4.8f, .11f, 4.8f), paving, yard);
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.PI / 3f;
            Cylinder("Pavilion column", new Vector3(25.2f + Mathf.Cos(a) * 1.95f, 1.48f,
                    .1f + Mathf.Sin(a) * 1.95f),
                new Vector3(.16f, 1.39f, .16f), iron, yard);
        }
        Sphere("Pavilion canopy", new Vector3(25.2f, 2.94f, .1f),
            new Vector3(5.5f, .5f, 5.5f), iron, yard);

        Bench(yard, new Vector3(16.1f, 0, -4.4f), 90, benchWood, iron);
        Bench(yard, new Vector3(17f, 0, -13f), 0, benchWood, iron);
        Lamp(yard, 16.3f, -12.6f, iron);
        Lamp(yard, 18f, 15.5f, iron);
    }

    static void Tree(Transform parent, float x, float z, float scale,
        Material bark, Material leaves, Material lightLeaves)
    {
        Cylinder("Tree trunk", new Vector3(x, 2.1f * scale, z),
            new Vector3(.32f * scale, 2.1f * scale, .32f * scale), bark, parent);
        Sphere("Tree crown", new Vector3(x, 5f * scale, z),
            new Vector3(3.4f * scale, 3.6f * scale, 3.4f * scale), leaves, parent);
        Sphere("Tree crown side", new Vector3(x + .9f * scale, 4.75f * scale, z + .5f * scale),
            new Vector3(2.4f * scale, 2.7f * scale, 2.4f * scale), lightLeaves, parent);
    }

    static void Bench(Transform parent, Vector3 position, float yaw, Material wood, Material iron)
    {
        var bench = new GameObject("Courtyard bench").transform;
        bench.SetParent(parent);
        bench.position = position;
        bench.rotation = Quaternion.Euler(0, yaw, 0);
        LocalBox("Seat", new Vector3(0, .48f, 0), new Vector3(2.1f, .12f, .58f), wood, bench);
        LocalBox("Back", new Vector3(0, .88f, .24f), new Vector3(2.1f, .74f, .1f), wood, bench);
        foreach (float x in new[] { -.82f, .82f })
            LocalBox("Iron leg", new Vector3(x, .23f, 0), new Vector3(.09f, .46f, .49f), iron, bench);
    }

    static void Lamp(Transform parent, float x, float z, Material iron)
    {
        Cylinder("Courtyard lamp post", new Vector3(x, 2.4f, z),
            new Vector3(.11f, 2.4f, .11f), iron, parent);
        Sphere("Lamp globe", new Vector3(x, 4.85f, z),
            new Vector3(.43f, .43f, .43f), Mat("Courtyard lamp glass", new Color(.78f, .83f, .7f)), parent);
        var light = new GameObject("Courtyard lamp light").AddComponent<Light>();
        light.transform.SetParent(parent);
        light.transform.position = new Vector3(x, 4.65f, z);
        light.type = LightType.Point;
        light.range = 13f;
        light.intensity = 1.8f;
        light.color = new Color(.92f, .86f, .68f);
    }

    static GameObject Box(string name, Vector3 position, Vector3 size,
        Material material, Transform parent, bool collider = true)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(parent);
        obj.transform.position = position;
        obj.transform.localScale = size;
        var renderer = obj.GetComponent<Renderer>(); renderer.sharedMaterial = material;
        if (Mathf.Min(size.x, Mathf.Min(size.y, size.z)) < .045f)
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        if (!collider) Object.DestroyImmediate(obj.GetComponent<Collider>());
        return obj;
    }

    static void LocalBox(string name, Vector3 position, Vector3 size,
        Material material, Transform parent)
    {
        var obj = Box(name, Vector3.zero, size, material, parent);
        obj.transform.localPosition = position;
    }

    static void Cylinder(string name, Vector3 position, Vector3 size,
        Material material, Transform parent)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        obj.name = name;
        obj.transform.SetParent(parent);
        obj.transform.position = position;
        obj.transform.localScale = size;
        obj.GetComponent<Renderer>().sharedMaterial = material;
    }

    static void Sphere(string name, Vector3 position, Vector3 size,
        Material material, Transform parent)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        obj.name = name;
        obj.transform.SetParent(parent);
        obj.transform.position = position;
        obj.transform.localScale = size;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(obj.GetComponent<Collider>());
    }

    static Material Mat(string name, Color color, float smooth = .05f)
    {
        string path = "Assets/Generated/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        material.SetFloat("_Glossiness", smooth);
        material.enableInstancing = true;
        EditorUtility.SetDirty(material);
        return material;
    }
}
