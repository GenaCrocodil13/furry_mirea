using System.IO;
using UnityEditor;
using UnityEngine;

// Street outside the east exit. Called after CampusBuilder.Generate has made the indoor floor.
public static class CampusExterior
{
    public static void Build()
    {
        var previous = GameObject.Find("05 · Street and exterior");
        if (previous != null) Object.DestroyImmediate(previous);
        Directory.CreateDirectory("Assets/Generated");

        var concrete = Mat("Exterior pavement", new Color(.39f, .40f, .38f));
        var asphalt = Mat("Exterior asphalt", new Color(.105f, .12f, .13f));
        var ivory = Mat("Exterior ivory", new Color(.76f, .76f, .71f));
        var stone = Mat("Exterior masonry", new Color(.48f, .48f, .45f));
        var window = Mat("Exterior dark glass", new Color(.045f, .09f, .115f), .7f);
        var frame = Mat("Exterior window frames", new Color(.23f, .25f, .25f), .4f);
        var paint = Mat("Exterior road paint", new Color(.72f, .73f, .67f));
        var bark = Mat("Exterior tree bark", new Color(.17f, .14f, .10f));
        var leaves = Mat("Exterior leaves", new Color(.085f, .18f, .095f));
        var leavesLight = Mat("Exterior leaves light", new Color(.14f, .24f, .12f));
        var soil = Mat("Exterior soil", new Color(.12f, .105f, .08f));
        var distantBrick = Mat("Exterior opposite brick", new Color(.27f, .24f, .23f));
        var litWindow = Mat("Exterior lit windows", new Color(.5f, .39f, .24f), .6f);
        litWindow.EnableKeyword("_EMISSION");
        litWindow.SetColor("_EmissionColor", new Color(.48f, .34f, .17f));
        EditorUtility.SetDirty(litWindow);

        var root = new GameObject("05 · Street and exterior").transform;
        // Two strips keep the route level with the landing without covering the new south rooms.
        Box("Pavement along south facade", new Vector3(15.8f, -.13f, -34), new Vector3(31.6f, .26f, 12), concrete, root);
        Box("Pavement from east exit", new Vector3(43.8f, -.13f, -33), new Vector3(24.4f, .26f, 14), concrete, root);
        Box("Road", new Vector3(28, -.19f, -46), new Vector3(68, .26f, 12), asphalt, root);
        Box("Opposite pavement", new Vector3(28, -.13f, -55), new Vector3(68, .26f, 6), concrete, root);
        Box("Roadside curb", new Vector3(28, .04f, -40), new Vector3(68, .09f, .16f), stone, root);
        Box("Far curb", new Vector3(28, .04f, -52), new Vector3(68, .09f, .16f), stone, root);
        for (float z = -41; z >= -51; z -= 1.18f)
            Box("Pedestrian crossing", new Vector3(34, -.049f, z), new Vector3(5.5f, .012f, .45f), paint, root, false);
        for (float x = -3; x <= 59; x += 7)
        {
            if (x > 29 && x < 40) continue;
            Box("Road centre dash", new Vector3(x, -.049f, -46), new Vector3(3, .012f, .08f), paint, root, false);
        }

        // The south wing is built by CampusBuilder; only the adjoining east facade belongs here.
        Box("East facade", new Vector3(47, 4.8f, -27.85f), new Vector3(18, 9.6f, .35f), ivory, root);
        Box("East facade return", new Vector3(38.2f, 4.8f, -25.9f), new Vector3(.34f, 9.6f, 4), ivory, root);
        Box("Facade plinth", new Vector3(47, .35f, -28.05f), new Vector3(18.2f, .7f, .18f), stone, root);
        Box("Facade cornice", new Vector3(47, 9.55f, -28.1f), new Vector3(18.6f, .24f, .4f), stone, root);
        for (int level = 0; level < 3; level++)
        {
            float y = 1.7f + level * 2.7f;
            for (int bay = 0; bay < 5; bay++)
            {
                float x = 40 + bay * 3.45f;
                Box("Window surround", new Vector3(x, y, -28.065f), new Vector3(1.9f, 1.95f, .06f), frame, root, false);
                Box("Window glass", new Vector3(x, y, -28.104f), new Vector3(1.62f, 1.67f, .035f), window, root, false);
                Box("Window centre mullion", new Vector3(x, y, -28.131f), new Vector3(.045f, 1.67f, .04f), frame, root, false);
                Box("Window transom", new Vector3(x, y + .16f, -28.131f), new Vector3(1.62f, .045f, .04f), frame, root, false);
                Box("Window sill", new Vector3(x, y - 1.02f, -28.14f), new Vector3(2.1f, .09f, .25f), stone, root, false);
            }
            Box("Floor band", new Vector3(47, y + 1.24f, -28.06f), new Vector3(18.2f, .075f, .16f), stone, root, false);
        }
        Box("Exit canopy", new Vector3(34, 3.25f, -27.12f), new Vector3(6, .17f, 2.25f), stone, root, false);

        // A distant block and a few lit windows give the road a visible edge at night.
        Box("Opposite street building", new Vector3(34, 4.8f, -58.3f), new Vector3(42, 9.6f, .5f), distantBrick, root);
        Box("Opposite building parapet", new Vector3(34, 9.62f, -58.02f), new Vector3(42.4f, .22f, .22f), stone, root, false);
        for (int level = 0; level < 3; level++)
        {
            float y = 1.75f + level * 2.65f;
            for (int bay = 0; bay < 7; bay++)
            {
                float x = 18.1f + bay * 5.3f;
                Box("Opposite window frame", new Vector3(x, y, -57.999f), new Vector3(1.8f, 1.7f, .05f), frame, root, false);
                bool lit = (level == 0 && bay == 2) || (level == 1 && bay == 5) || (level == 2 && bay == 1);
                Box("Opposite window", new Vector3(x, y, -57.955f), new Vector3(1.53f, 1.43f, .04f), lit ? litWindow : window, root, false);
            }
        }

        // Keep the escape line x=32..37 open; trees sit beside the pavement.
        foreach (float x in new[] { 2f, 10f, 18f, 46f, 54f }) Tree(root, x, -36.7f, bark, leaves, leavesLight, soil, stone);
        Tree(root, -2, -54, bark, leaves, leavesLight, soil, stone);
        Tree(root, 58, -54, bark, leaves, leavesLight, soil, stone);
        Tree(root, 14, -55.2f, bark, leaves, leavesLight, soil, stone);
        Tree(root, 54, -55.2f, bark, leaves, leavesLight, soil, stone);
        StreetLamp(root, 24, -37, frame, paint);
        StreetLamp(root, 42, -37, frame, paint);
        StreetLamp(root, 4, -53, frame, paint);
        StreetLamp(root, 55, -53, frame, paint);
        StreetLamp(root, 27, -52.7f, frame, paint);
        StreetLamp(root, 41, -52.7f, frame, paint);
        foreach (float x in new[] { 29.5f, 38.5f })
            Box("Crosswalk bollard", new Vector3(x, .48f, -39.58f), new Vector3(.14f, .96f, .14f), frame, root);

        var marker = new GameObject("Street exit marker").transform;
        marker.SetParent(root); marker.position = new Vector3(34, 0, -40);
        AssetDatabase.SaveAssets();
    }

    static void Tree(Transform parent, float x, float z, Material bark, Material leaves, Material leavesLight, Material soil, Material stone)
    {
        Box("Tree planter rim", new Vector3(x, .17f, z), new Vector3(2.25f, .34f, 2.25f), stone, parent);
        Box("Tree planter soil", new Vector3(x, .348f, z), new Vector3(1.91f, .02f, 1.91f), soil, parent, false);
        Cylinder("Tree trunk", new Vector3(x, 2.45f, z), new Vector3(.33f, 2.3f, .33f), bark, parent);
        Sphere("Tree crown", new Vector3(x, 5.3f, z), new Vector3(3.7f, 3.5f, 3.7f), leaves, parent);
        Sphere("Tree crown left", new Vector3(x - 1.13f, 4.85f, z + .44f), new Vector3(2.4f, 2.6f, 2.4f), leavesLight, parent);
        Sphere("Tree crown right", new Vector3(x + 1.02f, 4.95f, z - .48f), new Vector3(2.4f, 2.5f, 2.4f), leaves, parent);
    }

    static void StreetLamp(Transform parent, float x, float z, Material frame, Material paint)
    {
        Cylinder("Streetlight pole", new Vector3(x, 2.8f, z), new Vector3(.13f, 2.8f, .13f), frame, parent);
        Box("Streetlight arm", new Vector3(x + .48f, 5.45f, z), new Vector3(1, .1f, .1f), frame, parent, false);
        Box("Streetlight head", new Vector3(x + .9f, 5.36f, z), new Vector3(.55f, .13f, .45f), paint, parent, false);
        var light = new GameObject("Streetlight glow").AddComponent<Light>();
        light.transform.SetParent(parent); light.transform.position = new Vector3(x + .9f, 5.15f, z);
        light.type = LightType.Point; light.range = 12; light.intensity = 2.2f;
        light.color = new Color(.78f, .86f, 1f); light.shadows = LightShadows.None;
    }

    static GameObject Box(string name, Vector3 position, Vector3 size, Material material, Transform parent, bool collider = true)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name; obj.transform.SetParent(parent); obj.transform.position = position; obj.transform.localScale = size;
        var renderer = obj.GetComponent<Renderer>(); renderer.sharedMaterial = material;
        if (Mathf.Min(size.x, Mathf.Min(size.y, size.z)) < .045f)
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        if (!collider) Object.DestroyImmediate(obj.GetComponent<Collider>());
        return obj;
    }

    static void Cylinder(string name, Vector3 position, Vector3 size, Material material, Transform parent)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        obj.name = name; obj.transform.SetParent(parent); obj.transform.position = position; obj.transform.localScale = size;
        obj.GetComponent<Renderer>().sharedMaterial = material;
    }

    static void Sphere(string name, Vector3 position, Vector3 size, Material material, Transform parent)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        obj.name = name; obj.transform.SetParent(parent); obj.transform.position = position; obj.transform.localScale = size;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(obj.GetComponent<Collider>());
    }

    static Material Mat(string name, Color color, float smooth = .05f)
    {
        string path = "Assets/Generated/" + name + ".mat";
        var result = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (result == null) { result = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(result, path); }
        result.color = color; result.SetFloat("_Glossiness", smooth); result.enableInstancing = true;
        EditorUtility.SetDirty(result);
        return result;
    }
}
