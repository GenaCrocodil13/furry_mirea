using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class CampusBuilder
{
    const string ScenePath = "Assets/Scenes/Campus.unity";
    static Material plaster, teal, trim, metal, wood, black, floor, ceiling, lamp, deadLamp, emergencyLamp, red, paper, glass;
    static Material courtyardGlass, stone, stair, mosaic, mosaicAcross;
    static Font font;
    static Material textMaterial;

    [MenuItem("Furr/1. Generate campus (replaces current scene)")]
    public static void Generate()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Generated");
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        textMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Generated/Depth Text.mat");
        if (textMaterial == null) { textMaterial = new Material(Shader.Find("Campus/Depth Text")); AssetDatabase.CreateAsset(textMaterial, "Assets/Generated/Depth Text.mat"); }
        textMaterial.mainTexture = font.material.mainTexture;
        plaster = Mat("Plaster", new Color(.72f, .7f, .64f));
        teal = Mat("Burgundy dado", new Color(.31f, .12f, .15f));
        trim = Mat("Edges", new Color(.13f, .08f, .09f));
        metal = Mat("Old steel", new Color(.3f, .3f, .29f), .25f);
        wood = Mat("Oak", new Color(.31f, .2f, .13f));
        black = Mat("Rubber", new Color(.025f, .03f, .035f));
        floor = Mat("Terrazzo", new Color(.53f, .53f, .5f), .15f);
        ceiling = Mat("Ceiling", new Color(.64f, .64f, .6f));
        paper = Mat("Paper", new Color(.78f, .74f, .57f));
        red = Mat("Red", new Color(.42f, .06f, .045f));
        glass = Mat("Night windows", new Color(.025f, .06f, .1f), .7f);
        courtyardGlass = Mat("Courtyard glazing", new Color(.24f, .31f, .34f, .12f), .2f);
        courtyardGlass.SetFloat("_Mode", 3);
        courtyardGlass.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        courtyardGlass.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        courtyardGlass.SetInt("_ZWrite", 0);
        courtyardGlass.DisableKeyword("_ALPHATEST_ON");
        courtyardGlass.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        courtyardGlass.EnableKeyword("_ALPHABLEND_ON");
        courtyardGlass.SetOverrideTag("RenderType", "Transparent");
        courtyardGlass.renderQueue = 3000;
        EditorUtility.SetDirty(courtyardGlass);
        stone = Mat("Courtyard stone", new Color(.44f, .43f, .39f));
        stair = Mat("Stair burgundy", new Color(.35f, .09f, .12f));
        mosaic = Mat("Mosaic floor", new Color(.75f, .75f, .72f), .08f);
        mosaicAcross = Mat("Mosaic floor across", new Color(.75f, .75f, .72f), .08f);
        lamp = Mat("Fluorescent", new Color(.6f, .81f, .7f));
        lamp.EnableKeyword("_EMISSION"); lamp.SetColor("_EmissionColor", new Color(.65f, 1, .81f) * 2);
        deadLamp = Mat("Unlit fluorescent", new Color(.12f, .17f, .16f));
        emergencyLamp = Mat("Emergency fluorescent", new Color(.42f, .035f, .025f));
        emergencyLamp.EnableKeyword("_EMISSION"); emergencyLamp.SetColor("_EmissionColor", new Color(.9f, .06f, .035f));
        MakeFloorTexture();
        MakeMosaicTexture();

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(.17f, .21f, .25f);
        RenderSettings.ambientEquatorColor = new Color(.10f, .13f, .14f);
        RenderSettings.ambientGroundColor = new Color(.035f, .042f, .04f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.022f, .037f, .044f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = .021f;
        RenderSettings.skybox = null;

        var structure = new GameObject("01 · Architecture").transform;
        Box("Corridor floor", new Vector3(0, -.12f, 0), new Vector3(4.8f, .24f, 28), mosaic, structure);
        Box("Corridor ceiling", new Vector3(0, 3.35f, 0), new Vector3(4.8f, .2f, 28), ceiling, structure);
        EntranceHall(structure);
        for (int row = 0; row < 3; row++)
        {
            float z = -9 + row * 9;
            for (int side = -1; side <= 1; side += 2)
            {
                int number = 101 + row * 2 + (side == 1 ? 1 : 0);
                Room(side, z, row == 2 && side == 1 ? 120 : number, structure);
            }
        }
        // Close the short gaps beyond the three classroom bays.
        for (int side = -1; side <= 1; side += 2)
        {
            Wall("End wall", new Vector3(side * 2.4f, 1.6f, -13.75f), new Vector3(.22f, 3.2f, .5f), structure);
            Wall("End wall", new Vector3(side * 2.4f, 1.6f, 13.75f), new Vector3(.22f, 3.2f, .5f), structure);
        }
        Wall("Exit side L", new Vector3(-1.55f, 1.6f, 14), new Vector3(1.7f, 3.2f, .22f), structure);
        Wall("Exit side R", new Vector3(1.55f, 1.6f, 14), new Vector3(1.7f, 3.2f, .22f), structure);
        Box("Exit header", new Vector3(0, 2.8f, 14), new Vector3(1.4f, .8f, .22f), plaster, structure);
        MakeDoor("СЕВЕРНЫЙ ПЕРЕХОД", new Vector3(-.7f, 0, 14), 0, false, structure);
        Sign("ПЕРЕХОД", new Vector3(0, 2.7f, 13.82f), Quaternion.Euler(0, 180, 0), 1.2f, lamp, structure);
        Box("North vestibule floor", new Vector3(0, -.1f, 15.8f), new Vector3(4.8f, .2f, 3.6f), mosaic, structure);
        Wall("North vestibule left", new Vector3(-2.4f, 1.6f, 16), new Vector3(.2f, 3.2f, 4), structure);
        Wall("North vestibule right", new Vector3(2.4f, 1.6f, 16), new Vector3(.2f, 3.2f, 4), structure);
        Box("North vestibule roof", new Vector3(0, 3.35f, 15.8f), new Vector3(4.8f, .2f, 3.6f), ceiling, structure);
        NorthernGallery(structure);
        EastWing(structure);
        SouthWing(structure);
        CampusCourtyard.Build(structure);
        CampusUpperFloors.Build(structure);
        CampusExterior.Build();

        var details = new GameObject("02 · Corridor details").transform;
        for (int z = -12; z <= 12; z += 3)
        {
            Box("Ceiling seam", new Vector3(0, 3.235f, z), new Vector3(4.7f, .018f, .025f), trim, details, false);
            if (z % 6 == 0) Fixture(new Vector3(0, 3.15f, z), details, z == 0, 1.5f, z != -6 && z != 6);
        }
        Box("Ceiling cable tray", new Vector3(-1.83f, 3.07f, 0), new Vector3(.18f, .12f, 27.8f), metal, details);
        for (int side = -1; side <= 1; side += 2)
        {
            Bench(new Vector3(side * 1.88f, 0, -4.2f), side == 1 ? -90 : 90, details);
            Bench(new Vector3(side * 1.88f, 0, 4.7f), side == 1 ? -90 : 90, details);
        }
        var board = new GameObject("Notice board").transform;
        board.SetParent(details); board.position = new Vector3(-2.24f, 1.8f, -4.8f); board.rotation = Quaternion.Euler(0, 90, 0);
        LocalBox("Cork", new Vector3(0, 0, 0), new Vector3(2.1f, 1.05f, .06f), wood, board);
        for (int i = 0; i < 4; i++)
        {
            LocalBox("Notice", new Vector3(-.75f + i * .49f, -.04f, .04f), new Vector3(.38f, .64f, .01f), paper, board, false);
            for (int line = 0; line < 5; line++) LocalBox("Ink", new Vector3(-.75f + i * .49f, .12f - line * .07f, .048f), new Vector3(.27f, .009f, .002f), trim, board, false);
        }
        Sign("ОБЪЯВЛЕНИЯ", board.TransformPoint(new Vector3(0, .69f, .02f)), board.rotation, 1.9f, trim, details);
        Box("Fire cabinet", new Vector3(2.22f, 1.55f, 10.7f), new Vector3(.24f, .85f, .65f), red, details);
        Sign("ПК", new Vector3(2.077f, 1.58f, 10.7f), Quaternion.Euler(0, -90, 0), .45f, paper, details);
        Sign("01   /   УЧЕБНЫЙ КОРПУС", new Vector3(0, 2.3f, -13.84f), Quaternion.identity, 2.7f, paper, details);
        var random = new System.Random(19);
        for (int i = 0; i < 13; i++)
        {
            var sheet = Box("Dropped paper", new Vector3((float)random.NextDouble() * 3.3f - 1.65f, .012f, (float)random.NextDouble() * 22 - 11), new Vector3(.24f, .008f, .33f), paper, details, false);
            sheet.transform.Rotate(0, random.Next(180), 0);
        }

        var player = new GameObject("Player");
        player.tag = "Player"; player.layer = LayerMask.NameToLayer("Ignore Raycast");
        player.transform.position = new Vector3(-3.45f, .08f, -20f);
        player.transform.rotation = Quaternion.Euler(0, -90, 0);
        var controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f; controller.radius = .28f; controller.center = new Vector3(0, .9f, 0); controller.stepOffset = .25f;
        var explorer = player.AddComponent<FirstPersonExplorer>();
        player.AddComponent<CampusDistraction>();
        var cameraObject = new GameObject("Eyes"); cameraObject.transform.SetParent(player.transform, false);
        cameraObject.transform.localPosition = new Vector3(0, 1.65f, 0);
        var camera = cameraObject.AddComponent<Camera>(); camera.tag = "MainCamera"; camera.fieldOfView = 72;
        camera.nearClipPlane = .04f; camera.farClipPlane = 80;
        camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = RenderSettings.fogColor;
        camera.allowHDR = true; cameraObject.AddComponent<AudioListener>();
        cameraObject.AddComponent<CampusImageEffect>().shader = Shader.Find("Hidden/CampusAtmosphere");
        var torch = new GameObject("Flashlight"); torch.transform.SetParent(cameraObject.transform, false); torch.transform.localPosition = new Vector3(.16f, -.13f, .12f);
        var spotlight = torch.AddComponent<Light>(); spotlight.type = LightType.Spot; spotlight.range = 15; spotlight.intensity = 1.6f;
        spotlight.spotAngle = 46; spotlight.innerSpotAngle = 25; spotlight.color = new Color(1, .91f, .74f); spotlight.shadows = LightShadows.Soft;
        explorer.view = camera; explorer.flashlight = spotlight;
        var session = new GameObject("Session").AddComponent<CampusSession>(); session.player = explorer;
        var ambience = new GameObject("Ventilation ambience").AddComponent<AudioSource>();
        // Generated audio clips are created at runtime, not serialized as temporary objects.
        ambience.gameObject.AddComponent<CampusAmbience>();

        QualitySettings.pixelLightCount = 3;
        QualitySettings.shadows = ShadowQuality.All;
        QualitySettings.shadowDistance = 20;
        QualitySettings.shadowResolution = ShadowResolution.High;
        QualitySettings.antiAliasing = 2;
        QualitySettings.vSyncCount = 0;
        PlayerSettings.companyName = "Furr";
        PlayerSettings.productName = "Выживание в МИРЭА";
        PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = false;
        PlayerSettings.colorSpace = ColorSpace.Linear;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        var serializedSettings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        var input = serializedSettings.FindProperty("activeInputHandler");
        if (input != null) { input.intValue = 0; serializedSettings.ApplyModifiedPropertiesWithoutUndo(); }
        NewCharacterIntegration.AddToOpenScene();
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("CAMPUS_GENERATED: " + ScenePath);
    }

    static void EntranceHall(Transform structure)
    {
        var hall = new GameObject("Entrance hall").transform; hall.SetParent(structure);
        var ivory = Mat("Entrance ivory", new Color(.83f, .81f, .74f));
        var whiteStone = Mat("Entrance white stone", new Color(.88f, .87f, .82f));
        var darkTile = Mat("Entrance dark tile", new Color(.25f, .21f, .21f));
        var tread = Mat("Entrance stair tread", new Color(.78f, .76f, .71f), .12f);
        tread.mainTexture = mosaic.mainTexture;
        tread.mainTextureScale = new Vector2(1, 1);
        EditorUtility.SetDirty(tread);
        Box("Hall tile", new Vector3(0, -.12f, -20), new Vector3(14, .24f, 12), darkTile, hall);
        Box("High hall ceiling", new Vector3(0, 7.35f, -20), new Vector3(14, .2f, 12), ceiling, hall);
        Wall("Hall west south", new Vector3(-7, 3.7f, -24.1f), new Vector3(.22f, 7.4f, 3.8f), hall);
        Wall("Hall west north", new Vector3(-7, 3.7f, -17.05f), new Vector3(.22f, 7.4f, 1.9f), hall);
        Wall("Hall west corner", new Vector3(-7, 3.7f, -14.125f), new Vector3(.22f, 7.4f, .25f), hall);
        Box("Grand stair portal lintel", new Vector3(-7, 5.3f, -20.1f), new Vector3(.22f, 4.2f, 4.2f), ivory, hall);
        Box("Upper stair bridge wall", new Vector3(-7, 1.65f, -15.175f), new Vector3(.22f, 3.3f, 1.85f), ivory, hall);
        Box("Upper stair bridge lintel", new Vector3(-7, 6.6f, -15.175f), new Vector3(.22f, 1.6f, 1.85f), ivory, hall);
        Wall("Hall east south", new Vector3(7, 3.7f, -23.2f), new Vector3(.22f, 7.4f, 5.6f), hall);
        Wall("Hall east north", new Vector3(7, 3.7f, -14.8f), new Vector3(.22f, 7.4f, 1.6f), hall);
        Box("Hall east passage lintel", new Vector3(7, 5.3f, -18), new Vector3(.22f, 4.2f, 4.8f), plaster, hall);
        Wall("Hall entrance left", new Vector3(-4.1f, 3.7f, -26), new Vector3(5.8f, 7.4f, .22f), hall);
        Wall("Hall entrance right", new Vector3(4.1f, 3.7f, -26), new Vector3(5.8f, 7.4f, .22f), hall);
        Box("Entrance glazing", new Vector3(0, 1.7f, -26), new Vector3(2.4f, 3.4f, .1f), courtyardGlass, hall);
        Box("Entrance door mullion", new Vector3(0, 1.7f, -25.91f), new Vector3(.06f, 3.4f, .09f), metal, hall, false);
        foreach (float x in new[] { -.35f, .35f })
            Box("Entrance pull handle", new Vector3(x, 1.12f, -25.8f), new Vector3(.06f, .4f, .08f), metal, hall, false);
        Box("Entrance transom", new Vector3(0, 5.4f, -26), new Vector3(2.4f, 4f, .22f), plaster, hall);
        Wall("Hall to corridor left", new Vector3(-4.7f, 3.7f, -14), new Vector3(4.6f, 7.4f, .22f), hall);
        Wall("Hall to corridor right", new Vector3(4.7f, 3.7f, -14), new Vector3(4.6f, 7.4f, .22f), hall);
        Box("Corridor ground lintel", new Vector3(0, 3f, -14), new Vector3(4.8f, .6f, .22f), plaster, hall);
        Box("Corridor upper lintel", new Vector3(0, 6.62f, -14), new Vector3(4.8f, 1.56f, .22f), plaster, hall);
        foreach (float x in new[] { -1.9f, 1.9f })
        {
            Box("White entrance column", new Vector3(x, 3.7f, -18.5f), new Vector3(.56f, 7.4f, .56f), whiteStone, hall);
            Box("Column plinth", new Vector3(x, .22f, -18.5f), new Vector3(.85f, .44f, .85f), whiteStone, hall);
            Box("Column capital", new Vector3(x, 7.13f, -18.5f), new Vector3(.92f, .3f, .92f), whiteStone, hall, false);
            Box("Turnstile", new Vector3(x * .53f, .48f, -23.8f), new Vector3(.28f, .96f, 1.15f), metal, hall);
        }
        Box("Pale lobby floor border west", new Vector3(-5.6f, .012f, -20), new Vector3(.22f, .024f, 11.2f), floor, hall, false);
        Box("Pale lobby floor border east", new Vector3(5.6f, .012f, -20), new Vector3(.22f, .024f, 11.2f), floor, hall, false);
        Box("Pale lobby floor border north", new Vector3(0, .012f, -15.2f), new Vector3(11.4f, .024f, .22f), floor, hall, false);
        foreach (float x in new[] { -.72f, .72f })
            Box("Entrance red floor guide", new Vector3(x, .019f, -19.2f), new Vector3(.035f, .012f, 9), red, hall, false);
        Box("Tactile guide", new Vector3(0, .011f, -19.5f), new Vector3(.28f, .012f, 9), paper, hall, false);
        Box("Hall sofa seat", new Vector3(-5.9f, .4f, -16.7f), new Vector3(1.3f, .8f, 2.2f), black, hall);
        Box("Hall sofa back", new Vector3(-6.65f, .86f, -16.7f), new Vector3(.2f, 1.2f, 2.2f), black, hall);
        EntranceGrandStair(hall, ivory, whiteStone, darkTile, tread);
        Sign("МИРЭА", new Vector3(0, 3.65f, -25.82f), Quaternion.identity, 3.4f, teal, hall);
        Box("Entrance ceiling light", new Vector3(0, 7.22f, -20.5f), new Vector3(1.1f, .06f, 2.2f), lamp, hall, false);
        var light = new GameObject("Entrance diffuse light").AddComponent<Light>();
        light.transform.SetParent(hall); light.transform.position = new Vector3(0, 5.5f, -20.5f);
        light.type = LightType.Point; light.range = 12; light.intensity = 1.6f;
        light.color = new Color(1f, .9f, .79f); light.shadows = LightShadows.None;
    }

    static void EntranceGrandStair(Transform hall, Material ivory, Material whiteStone, Material darkTile, Material tread)
    {
        var bay = new GameObject("Grand entrance staircase").transform; bay.SetParent(hall);
        Box("Stair bay floor", new Vector3(-11.75f, -.12f, -20), new Vector3(9.5f, .24f, 12), darkTile, bay);
        Box("Stair bay ceiling", new Vector3(-11.75f, 7.35f, -20), new Vector3(9.5f, .2f, 12), ceiling, bay);
        Box("Stair bay west wall", new Vector3(-16.5f, 3.7f, -20), new Vector3(.22f, 7.4f, 12), ivory, bay);
        Box("Stair bay south wall", new Vector3(-11.75f, 3.7f, -26), new Vector3(9.5f, 7.4f, .22f), ivory, bay);
        Box("Stair bay north wall", new Vector3(-11.75f, 3.7f, -14), new Vector3(9.5f, 7.4f, .22f), ivory, bay);
        foreach (float z in new[] { -25.86f, -14.14f })
            Box("Burgundy stair skirting", new Vector3(-11.75f, .11f, z), new Vector3(9.5f, .22f, .04f), stair, bay, false);

        var baluster = EntranceBalusterMesh();
        EntranceFlight(bay, -7.75f, -13.25f, -20, 3.4f, 0, 1.9f,
            tread, whiteStone, baluster, new[] { -21.62f, -18.38f }, null);
        Box("Broad middle landing", new Vector3(-14.75f, 1.78f, -20),
            new Vector3(3f, .24f, 10.5f), stair, bay);
        Box("Middle landing pale mosaic", new Vector3(-14.75f, 1.907f, -20),
            new Vector3(2.92f, .014f, 10.42f), tread, bay, false);
        EntranceFlight(bay, -15.15f, -9.65f, -24, 2.5f, 1.9f, 3.8f,
            tread, whiteStone, baluster, new[] { -22.82f }, new[] { -25.18f });
        EntranceFlight(bay, -15.15f, -9.65f, -16, 2.5f, 1.9f, 3.8f,
            tread, whiteStone, baluster, new[] { -17.18f }, new[] { -14.82f });
        Box("Upper stair gallery", new Vector3(-8.7f, 3.68f, -20),
            new Vector3(1.9f, .24f, 10.5f), stair, bay);
        Box("Upper gallery mosaic", new Vector3(-8.7f, 3.807f, -20),
            new Vector3(1.86f, .014f, 10.42f), tread, bay, false);
        Box("Bridge into second floor", new Vector3(-4.9f, 3.68f, -15.15f),
            new Vector3(5.8f, .24f, 1.7f), stair, bay);
        Box("Bridge mosaic", new Vector3(-4.9f, 3.807f, -15.15f),
            new Vector3(5.76f, .014f, 1.66f), tread, bay, false);

        Box("Upper gallery ivory parapet", new Vector3(-9.65f, 4.34f, -20),
            new Vector3(.22f, 1.08f, 5.5f), ivory, bay);
        Box("Upper gallery burgundy coping", new Vector3(-9.65f, 4.91f, -20),
            new Vector3(.3f, .08f, 5.6f), stair, bay, false);
        for (int i = 1; i < 8; i++) EntranceBaluster(bay, baluster, whiteStone, -7f + i * .56f, 3.8f, -16f);
        EntranceNewel(bay, whiteStone, -7f, 3.8f, -16f);
        EntranceNewel(bay, whiteStone, -2.5f, 3.8f, -16f);
        Box("Upper bridge handrail", new Vector3(-4.75f, 4.8f, -16f),
            new Vector3(4.5f, .12f, .18f), stair, bay);

        var emblemGold = Mat("Entrance emblem brass", new Color(.62f, .48f, .23f), .55f);
        var emblemBlue = Mat("Entrance emblem enamel", new Color(.12f, .25f, .34f), .45f);
        var emblem = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        emblem.name = "Entrance wall emblem"; emblem.transform.SetParent(bay);
        emblem.transform.position = new Vector3(-9.84f, 4.32f, -20.1f);
        emblem.transform.localScale = new Vector3(.11f, .72f, 1.05f);
        emblem.GetComponent<Renderer>().sharedMaterial = emblemGold;
        Object.DestroyImmediate(emblem.GetComponent<Collider>());
        var enamel = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        enamel.name = "Blue emblem centre"; enamel.transform.SetParent(bay);
        enamel.transform.position = new Vector3(-9.925f, 4.32f, -20.1f);
        enamel.transform.localScale = new Vector3(.08f, .4f, .42f);
        enamel.GetComponent<Renderer>().sharedMaterial = emblemBlue;
        Object.DestroyImmediate(enamel.GetComponent<Collider>());

        Box("Middle landing mirror frame", new Vector3(-16.32f, 3.12f, -20),
            new Vector3(.14f, 2.3f, 1.65f), wood, bay, false);
        Box("Middle landing mirror", new Vector3(-16.23f, 3.12f, -20),
            new Vector3(.035f, 2f, 1.38f), glass, bay, false);
        foreach (float z in new[] { -25.83f, -14.17f })
        {
            Box("Framed stair information", new Vector3(-11.65f, 3.2f, z),
                new Vector3(2.45f, 1.35f, .08f), wood, bay, false);
            Box("Stair information face", new Vector3(-11.65f, 3.2f, z + (z < -20 ? .05f : -.05f)),
                new Vector3(2.23f, 1.13f, .015f), paper, bay, false);
            Box("Stair wall light", new Vector3(-14.5f, 4.8f, z + (z < -20 ? .08f : -.08f)),
                new Vector3(.72f, .14f, .08f), lamp, bay, false);
        }
        Box("Chandelier stem", new Vector3(-11.7f, 6.78f, -20), new Vector3(.08f, 1f, .08f), metal, bay, false);
        var chandelier = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        chandelier.name = "Entrance crystal chandelier"; chandelier.transform.SetParent(bay);
        chandelier.transform.position = new Vector3(-11.7f, 6.22f, -20);
        chandelier.transform.localScale = new Vector3(1.45f, .33f, 1.45f);
        var crystal = Mat("Entrance chandelier crystal", new Color(.78f, .81f, .79f), .8f);
        chandelier.GetComponent<Renderer>().sharedMaterial = crystal;
        Object.DestroyImmediate(chandelier.GetComponent<Collider>());
        for (int ring = 0; ring < 3; ring++)
        {
            int count = 16 - ring * 4;
            float radius = .68f - ring * .2f;
            for (int i = 0; i < count; i++)
            {
                float angle = i * Mathf.PI * 2 / count;
                Box("Chandelier glass drop", new Vector3(-11.7f + Mathf.Cos(angle) * radius,
                        5.88f - ring * .16f, -20 + Mathf.Sin(angle) * radius),
                    new Vector3(.055f, .42f - ring * .06f, .055f), crystal, bay, false);
            }
        }
        var portalLight = new GameObject("Stair portal fill light").AddComponent<Light>();
        portalLight.transform.SetParent(bay); portalLight.transform.position = new Vector3(-7.9f, 2.7f, -20);
        portalLight.type = LightType.Point; portalLight.range = 8; portalLight.intensity = 1.3f;
        portalLight.color = new Color(1f, .91f, .8f); portalLight.shadows = LightShadows.None;
        var glow = new GameObject("Stair chandelier light").AddComponent<Light>();
        glow.transform.SetParent(bay); glow.transform.position = new Vector3(-11.7f, 5.95f, -20);
        glow.type = LightType.Point; glow.range = 11; glow.intensity = 2f;
        glow.color = new Color(1f, .9f, .78f); glow.shadows = LightShadows.None;
    }

    static void EntranceFlight(Transform parent, float startX, float endX, float z, float width,
        float startY, float endY, Material tread, Material whiteStone, Mesh baluster,
        float[] balustradeZ, float[] wallRailZ)
    {
        const int steps = 11;
        float run = Mathf.Abs(endX - startX), stepLength = run / steps;
        float direction = Mathf.Sign(endX - startX);
        for (int i = 0; i < steps; i++)
        {
            float x = Mathf.Lerp(startX, endX, (i + .5f) / steps);
            float height = Mathf.Lerp(startY, endY, (i + 1f) / steps);
            Box("Burgundy stair riser", new Vector3(x, height * .5f, z),
                new Vector3(stepLength, height, width), stair, parent);
            Box("Pale mosaic stair tread", new Vector3(x, height + .012f, z),
                new Vector3(stepLength - .012f, .024f, width - .02f), tread, parent, false);
            Box("Burgundy stair nosing", new Vector3(x - direction * (stepLength * .5f - .025f), height + .026f, z),
                new Vector3(.05f, .025f, width), stair, parent, false);
            if (balustradeZ != null)
                foreach (float railZ in balustradeZ)
                    EntranceBaluster(parent, baluster, whiteStone, x, height, railZ);
        }
        float slope = Mathf.Atan2(endY - startY, endX - startX) * Mathf.Rad2Deg;
        float railLength = Mathf.Sqrt(run * run + (endY - startY) * (endY - startY));
        if (balustradeZ != null)
            foreach (float railZ in balustradeZ)
            {
                EntranceNewel(parent, whiteStone, startX, startY, railZ);
                EntranceNewel(parent, whiteStone, endX, endY, railZ);
                var rail = Box("Burgundy balustrade handrail",
                    new Vector3((startX + endX) * .5f, (startY + endY) * .5f + 1f, railZ),
                    new Vector3(railLength, .12f, .18f), stair, parent);
                rail.transform.rotation = Quaternion.Euler(0, 0, slope);
            }
        if (wallRailZ != null)
            foreach (float railZ in wallRailZ)
            {
                var rail = Box("Burgundy wall handrail",
                    new Vector3((startX + endX) * .5f, (startY + endY) * .5f + 1f, railZ),
                    new Vector3(railLength, .1f, .14f), stair, parent, false);
                rail.transform.rotation = Quaternion.Euler(0, 0, slope);
            }
    }

    static void EntranceBaluster(Transform parent, Mesh mesh, Material whiteStone, float x, float y, float z)
    {
        var obj = new GameObject("Turned white baluster"); obj.transform.SetParent(parent);
        obj.transform.position = new Vector3(x, y, z);
        obj.AddComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = obj.AddComponent<MeshRenderer>(); renderer.sharedMaterial = whiteStone;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
    }

    static void EntranceNewel(Transform parent, Material whiteStone, float x, float y, float z)
    {
        Box("White stair newel", new Vector3(x, y + .53f, z), new Vector3(.38f, 1.06f, .38f), whiteStone, parent);
        Box("Burgundy newel cap", new Vector3(x, y + 1.09f, z), new Vector3(.48f, .11f, .48f), stair, parent, false);
    }

    static Mesh EntranceBalusterMesh()
    {
        const string path = "Assets/Generated/Entrance turned baluster.asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool existing = mesh != null;
        float[] heights = { 0, .09f, .17f, .25f, .34f, .45f, .56f, .68f, .78f, .87f, .94f, 1f };
        float[] radii = { .12f, .13f, .085f, .065f, .105f, .13f, .12f, .08f, .065f, .085f, .12f, .12f };
        const int sides = 10;
        var vertices = new Vector3[heights.Length * sides];
        var triangles = new int[(heights.Length - 1) * sides * 6];
        for (int ring = 0; ring < heights.Length; ring++)
            for (int side = 0; side < sides; side++)
            {
                float angle = side * Mathf.PI * 2 / sides;
                vertices[ring * sides + side] = new Vector3(Mathf.Cos(angle) * radii[ring],
                    heights[ring], Mathf.Sin(angle) * radii[ring]);
            }
        int index = 0;
        for (int ring = 0; ring < heights.Length - 1; ring++)
            for (int side = 0; side < sides; side++)
            {
                int a = ring * sides + side, b = ring * sides + (side + 1) % sides;
                int c = (ring + 1) * sides + side, d = (ring + 1) * sides + (side + 1) % sides;
                triangles[index++] = a; triangles[index++] = c; triangles[index++] = b;
                triangles[index++] = b; triangles[index++] = c; triangles[index++] = d;
            }
        if (existing) mesh.Clear();
        else mesh = new Mesh { name = "Entrance turned baluster" };
        mesh.vertices = vertices; mesh.triangles = triangles;
        mesh.RecalculateNormals(); mesh.RecalculateBounds();
        if (existing) EditorUtility.SetDirty(mesh);
        else AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    static void NorthernGallery(Transform structure)
    {
        var gallery = new GameObject("North gallery").transform; gallery.SetParent(structure);
        Box("Gallery tile", new Vector3(17, -.12f, 20), new Vector3(38.8f, .24f, 4.8f), mosaicAcross, gallery);
        Box("Gallery ceiling", new Vector3(17, 3.35f, 20), new Vector3(38.8f, .2f, 4.8f), ceiling, gallery);
        Wall("Gallery west end", new Vector3(-2.4f, 1.6f, 20), new Vector3(.22f, 3.2f, 4.8f), gallery);
        for (int bay = 0; bay < 4; bay++) GalleryRoom(.65f + bay * 6.1f, 115 + bay, gallery);
        GlazedWallZ(2.4f, 31.6f, 17.6f, gallery);
        for (float x = 5; x <= 30; x += 5)
            Fixture(new Vector3(x, 3.15f, 20), gallery, x == 15, 1.5f, x == 5 || x == 15 || x == 30);
        Sign("СТОЛОВАЯ  →", new Vector3(22, 2.65f, 22.25f), Quaternion.Euler(0, 180, 0), 2f, paper, gallery);
        var dining = new GameObject("Cafeteria").transform; dining.SetParent(structure);
        Box("Cafeteria tile", new Vector3(29, -.12f, 28.9f), new Vector3(14, .24f, 13), floor, dining);
        Box("Cafeteria ceiling", new Vector3(29, 3.35f, 28.9f), new Vector3(14, .2f, 13), ceiling, dining);
        Wall("Cafeteria west", new Vector3(22, 1.6f, 28.9f), new Vector3(.22f, 3.2f, 13), dining);
        Wall("Cafeteria east", new Vector3(36, 1.6f, 28.9f), new Vector3(.22f, 3.2f, 13), dining);
        Wall("Cafeteria north", new Vector3(29, 1.6f, 35.4f), new Vector3(14, 3.2f, .22f), dining);
        Wall("Cafeteria south left", new Vector3(25.15f, 1.6f, 22.4f), new Vector3(6.3f, 3.2f, .22f), dining);
        Wall("Cafeteria south right", new Vector3(32.85f, 1.6f, 22.4f), new Vector3(6.3f, 3.2f, .22f), dining);
        Box("Cafeteria door lintel", new Vector3(29, 2.8f, 22.4f), new Vector3(1.4f, .8f, .22f), plaster, dining);
        MakeDoor("СТОЛОВАЯ", new Vector3(28.3f, 0, 22.4f), 0, false, dining);
        Box("Serving counter", new Vector3(29, .57f, 33.3f), new Vector3(9, 1.14f, 1), wood, dining);
        for (int row = 0; row < 2; row++) for (int col = 0; col < 3; col++)
            Desk(new Vector3(24.5f + col * 4.2f, 0, 26 + row * 2.8f), 0, dining);
        Fixture(new Vector3(26, 3.15f, 28), dining, false);
        Fixture(new Vector3(32, 3.15f, 28), dining, false);
    }

    static void EastWing(Transform structure)
    {
        var wing = new GameObject("East wing").transform; wing.SetParent(structure);
        Box("East corridor tile", new Vector3(34, -.12f, -2.2f), new Vector3(4.8f, .24f, 39.6f), mosaic, wing);
        Box("East corridor ceiling", new Vector3(34, 3.35f, -2.2f), new Vector3(4.8f, .2f, 39.6f), ceiling, wing);
        GlazedWallX(31.6f, -22, -20.4f, wing);
        // Open the courtyard side at the two eastern stairwells.
        GlazedWallX(31.6f, -15.6f, -11.8f, wing);
        GlazedWallX(31.6f, -10.2f, 12.2f, wing);
        GlazedWallX(31.6f, 13.8f, 17.6f, wing);
        float[] eastRoomZ = { -15f, -6f, 3f, 12f };
        int[] eastRoomNumbers = { 188, 186, 185, 183 };
        for (int i = 0; i < eastRoomZ.Length; i++)
            Room(1, eastRoomZ[i], eastRoomNumbers[i], wing, 34);
        Wall("East inner south end", new Vector3(36.4f, 1.6f, -20.75f), new Vector3(.22f, 3.2f, 2.5f), wing);
        Wall("East inner north end", new Vector3(36.4f, 1.6f, 19.25f), new Vector3(.22f, 3.2f, 5.5f), wing);
        for (float z = -18; z <= 18; z += 6)
            Fixture(new Vector3(34, 3.15f, z), wing, z == -12, 1.5f,
                z == -18 || z == -12 || z == 12 || z == 18, z == -12);
        Wall("East exit left", new Vector3(32.45f, 1.6f, -22), new Vector3(1.7f, 3.2f, .22f), wing);
        Wall("East exit right", new Vector3(35.55f, 1.6f, -22), new Vector3(1.7f, 3.2f, .22f), wing);
        Box("East exit lintel", new Vector3(34, 2.8f, -22), new Vector3(1.4f, .8f, .22f), plaster, wing);
        MakeDoor("ВЫХОД", new Vector3(34.7f, 0, -22), 180, true, wing);
        Sign("ВЫХОД", new Vector3(34, 2.7f, -21.82f), Quaternion.identity, 1.3f, lamp, wing);
        Box("East exit landing", new Vector3(34, -.12f, -24), new Vector3(4.8f, .24f, 4), floor, wing);
        Wall("East exit landing left", new Vector3(31.6f, 1.6f, -24), new Vector3(.22f, 3.2f, 4), wing);
        Wall("East exit landing right", new Vector3(36.4f, 1.6f, -24), new Vector3(.22f, 3.2f, 4), wing);
        Box("East exit landing roof", new Vector3(34, 3.35f, -24), new Vector3(4.8f, .2f, 4), ceiling, wing);
    }

    static void SouthWing(Transform structure)
    {
        var wing = new GameObject("South wing").transform; wing.SetParent(structure);
        Box("South corridor mosaic", new Vector3(19.3f, -.12f, -18), new Vector3(24.6f, .24f, 4.8f), mosaicAcross, wing);
        Box("South corridor ceiling", new Vector3(19.3f, 3.35f, -18), new Vector3(24.6f, .2f, 4.8f), ceiling, wing);
        Wall("Courtyard corner", new Vector3(8.4f, 1.6f, -15.6f), new Vector3(2.8f, 3.2f, .22f), wing);
        GlazedWallZ(9.8f, 31.6f, -15.6f, wing);
        for (int bay = 0; bay < 4; bay++) GalleryRoom(10.05f + bay * 6.1f, 111 + bay, wing, true);
        for (float x = 10; x <= 30; x += 5)
            Fixture(new Vector3(x, 3.15f, -18), wing, false, 1.5f, x == 10 || x == 20 || x == 30);
        Box("South upper facade", new Vector3(19.2f, 6.4f, -28), new Vector3(24.4f, 6.4f, .35f), plaster, wing);
        Box("South facade cornice", new Vector3(19.2f, 9.6f, -28.17f), new Vector3(24.6f, .2f, .4f), stone, wing, false);
        for (int level = 0; level < 2; level++) for (int bay = 0; bay < 7; bay++)
        {
            float x = 8.7f + bay * 3.45f, y = 4.9f + level * 2.7f;
            Box("Upper window", new Vector3(x, y, -28.2f), new Vector3(1.75f, 1.8f, .06f), glass, wing, false);
            Box("Upper window mullion", new Vector3(x, y, -28.25f), new Vector3(.05f, 1.8f, .07f), metal, wing, false);
            Box("Upper window sill", new Vector3(x, y - .95f, -28.22f), new Vector3(1.95f, .08f, .22f), stone, wing, false);
        }
    }

    static void GalleryRoom(float x, int number, Transform parent, bool south = false)
    {
        float near = south ? -20.4f : 22.4f;
        float far = south ? -28 : 30;
        float centre = (near + far) * .5f;
        var room = new GameObject("Room " + number).transform; room.SetParent(parent);
        Box("Floor", new Vector3(x, -.12f, centre), new Vector3(6.1f, .24f, 7.6f), floor, room);
        Box("Ceiling", new Vector3(x, 3.35f, centre), new Vector3(6.1f, .2f, 7.6f), ceiling, room);
        Wall("Outer wall", new Vector3(x, 1.6f, far), new Vector3(6.1f, 3.2f, .22f), room);
        Wall("Side left", new Vector3(x - 3.05f, 1.6f, centre), new Vector3(.22f, 3.2f, 7.6f), room);
        Wall("Side right", new Vector3(x + 3.05f, 1.6f, centre), new Vector3(.22f, 3.2f, 7.6f), room);
        Wall("Door left", new Vector3(x - 1.875f, 1.6f, near), new Vector3(2.35f, 3.2f, .22f), room);
        Wall("Door right", new Vector3(x + 1.875f, 1.6f, near), new Vector3(2.35f, 3.2f, .22f), room);
        Box("Door lintel", new Vector3(x, 2.8f, near), new Vector3(1.4f, .8f, .22f), plaster, room);
        MakeDoor(number.ToString(), new Vector3(south ? x - .7f : x + .7f, 0, near), south ? 0 : 180, false, room);
        room.GetComponentInChildren<CampusDoor>().swing = 95;
        string label = number == 111 ? "111 / ОХРАНА" : number == 112 ? "112 / ХРАНИЛИЩЕ" :
            number == 113 ? "113 / АУДИТОРИЯ" : number == 114 ? "114 / АРХИВ" : number + " / АУДИТОРИЯ";
        Sign(label, new Vector3(x, 2.7f, near + (south ? .16f : -.16f)),
            Quaternion.Euler(0, south ? 0 : 180, 0), 1.75f, paper, room);
        Box("Window", new Vector3(x, 1.83f, far + (south ? -.13f : .13f)), new Vector3(2.2f, 1.55f, .035f), glass, room, false);
        Box("Window mullion", new Vector3(x, 1.83f, far + (south ? -.16f : .16f)), new Vector3(.06f, 1.6f, .04f), plaster, room, false);
        Box("Window sill", new Vector3(x, 1.01f, far + (south ? -.18f : .18f)), new Vector3(2.4f, .08f, .25f), stone, room, false);
        Fixture(new Vector3(x, 3.15f, centre), room, false, .85f);
        if (number == 111 || number == 112 || number == 114)
        {
            Desk(new Vector3(x - .9f, 0, centre + (south ? -1 : 1)), south ? 180 : 0, room);
            Box("Storage cabinet", new Vector3(x + 2.25f, .95f, centre), new Vector3(.6f, 1.9f, 1.5f), metal, room);
        }
        else
            for (int row = 0; row < 2; row++) for (int col = 0; col < 2; col++)
                Desk(new Vector3(x - 1.4f + col * 2.8f, 0, centre - .6f + row * 1.75f), south ? 180 : 0, room);
    }

    static void GlazedWallX(float x, float minZ, float maxZ, Transform parent)
    {
        float middle = (minZ + maxZ) * .5f, length = maxZ - minZ;
        Box("Courtyard window sill", new Vector3(x, .53f, middle), new Vector3(.22f, 1.06f, length), plaster, parent);
        Box("Courtyard window head", new Vector3(x, 2.91f, middle), new Vector3(.22f, .82f, length), plaster, parent);
        Box("Courtyard glass", new Vector3(x, 1.81f, middle), new Vector3(.08f, 1.5f, length), courtyardGlass, parent);
        for (float z = minZ; z <= maxZ; z += 3.6f)
            Box("Window mullion", new Vector3(x, 1.81f, z), new Vector3(.18f, 1.5f, .15f), metal, parent);
    }

    static void GlazedWallZ(float minX, float maxX, float z, Transform parent)
    {
        float middle = (minX + maxX) * .5f, length = maxX - minX;
        Box("Gallery window sill", new Vector3(middle, .53f, z), new Vector3(length, 1.06f, .22f), plaster, parent);
        Box("Gallery window head", new Vector3(middle, 2.91f, z), new Vector3(length, .82f, .22f), plaster, parent);
        Box("Gallery glass", new Vector3(middle, 1.81f, z), new Vector3(length, 1.5f, .08f), courtyardGlass, parent);
        for (float x = minX; x <= maxX; x += 3.6f)
            Box("Gallery mullion", new Vector3(x, 1.81f, z), new Vector3(.15f, 1.5f, .18f), metal, parent);
    }

    static void Room(int side, float z, int number, Transform structure, float corridorX = 0)
    {
        float x = corridorX + side * 6.1f;
        var room = new GameObject("Room " + number).transform; room.SetParent(structure);
        Box("Floor", new Vector3(x, -.12f, z), new Vector3(7.4f, .24f, 9), floor, room);
        Box("Ceiling", new Vector3(x, 3.35f, z), new Vector3(7.4f, .2f, 9), ceiling, room);
        if (number == 120)
        {
            // The west stairwell has a full-size courtyard-side doorway instead of glass.
            Wall("Stair courtyard wall south", new Vector3(9.8f, 1.6f, z - 2.65f), new Vector3(.22f, 3.2f, 3.7f), room);
            Wall("Stair courtyard wall north", new Vector3(9.8f, 1.6f, z + 2.65f), new Vector3(.22f, 3.2f, 3.7f), room);
            Box("Stair doorway lintel", new Vector3(9.8f, 2.8f, z), new Vector3(.22f, .8f, 1.6f), plaster, room);
        }
        else if (corridorX == 0 && side == 1) WindowedRoomOuterWall(corridorX + 9.8f, z, room);
        else Wall("Outer wall", new Vector3(corridorX + side * 9.8f, 1.6f, z), new Vector3(.22f, 3.2f, 9), room);
        Wall("Partition", new Vector3(x, 1.6f, z - 4.5f), new Vector3(7.4f, 3.2f, .22f), room);
        if (number >= 105) Wall("Partition end", new Vector3(x, 1.6f, z + 4.5f), new Vector3(7.4f, 3.2f, .22f), room);
        Wall("Corridor left of door", new Vector3(corridorX + side * 2.4f, 1.6f, z - 2.6f), new Vector3(.22f, 3.2f, 3.8f), room);
        Wall("Corridor right of door", new Vector3(corridorX + side * 2.4f, 1.6f, z + 2.6f), new Vector3(.22f, 3.2f, 3.8f), room);
        Box("Door lintel", new Vector3(corridorX + side * 2.4f, 2.8f, z), new Vector3(.22f, .8f, 1.4f), plaster, room);
        MakeDoor(number.ToString(), new Vector3(corridorX + side * 2.4f, 0, z + side * .7f), side * 90, false, room);
        string roomLabel = number == 104 ? "104  /  ПРЕПОДАВАТЕЛЬСКАЯ" :
            number == 103 ? "103  /  МЕДПУНКТ" :
            number == 120 ? "120  /  ЛЕСТНИЦА" : number + "  /  АУДИТОРИЯ";
        Sign(roomLabel, new Vector3(corridorX + side * 2.245f, 2.7f, z), Quaternion.Euler(0, -side * 90, 0), 1.65f, paper, room);
        Fixture(new Vector3(x, 3.15f, z), room, false, .85f);
        for (int i = -1; i <= 1 && number != 120; i++)
        {
            var window = new GameObject("Window").transform; window.SetParent(room);
            window.position = new Vector3(corridorX + side * 9.66f, 1.95f, z + i * 2.5f); window.rotation = Quaternion.Euler(0, -side * 90, 0);
            LocalBox("Dark pane", Vector3.zero, new Vector3(1.9f, 1.7f, .035f), corridorX == 0 && side == 1 ? courtyardGlass : glass, window);
            foreach (float dx in new[] { -.98f, 0, .98f }) LocalBox("Mullion", new Vector3(dx, 0, .04f), new Vector3(.07f, 1.85f, .1f), plaster, window);
            foreach (float dy in new[] { -.87f, .3f, .87f }) LocalBox("Window frame", new Vector3(0, dy, .04f), new Vector3(2, .07f, .1f), plaster, window);
            LocalBox("Sill", new Vector3(0, -.9f, .13f), new Vector3(2.2f, .08f, .35f), plaster, window);
            for (int rib = 0; rib < 9; rib++) LocalBox("Radiator", new Vector3(-.67f + rib * .17f, -1.48f, .08f), new Vector3(.1f, .53f, .22f), metal, window);
        }
        if (number == 104)
        {
            Desk(new Vector3(4.6f, 0, .2f), 0, room);
            var key = new GameObject("Exit key"); key.transform.SetParent(room); key.transform.position = new Vector3(4.6f, .88f, .05f);
            key.AddComponent<CampusKey>(); var collider = key.AddComponent<BoxCollider>(); collider.size = new Vector3(.45f, .12f, .4f);
            LocalBox("Key tag", new Vector3(-.06f, .005f, 0), new Vector3(.15f, .025f, .1f), red, key.transform, false);
            LocalBox("Key shaft", new Vector3(.09f, .005f, 0), new Vector3(.19f, .02f, .025f), metal, key.transform, false);
            LocalBox("Key tooth", new Vector3(.16f, .005f, .035f), new Vector3(.035f, .02f, .07f), metal, key.transform, false);
            Sign("ВЫХОД", new Vector3(4.6f, .862f, .28f), Quaternion.Euler(-90, 0, 90), .38f, paper, room);
            for (int i = 0; i < 4; i++) Box("Archive cabinet", new Vector3(8.7f, 1.05f, -2.8f + i * 1.35f), new Vector3(.7f, 2.1f, 1.05f), metal, room);
        }
        else if (number == 103)
        {
            Box("Examination couch", new Vector3(x - 1, .55f, z - 1.2f), new Vector3(2.1f, .7f, .85f), paper, room);
            Box("Medicine cabinet", new Vector3(x - 2.8f, 1.05f, z + 2.8f), new Vector3(.7f, 2.1f, 1.2f), metal, room);
            Desk(new Vector3(x + 1.5f, 0, z + 1.2f), 0, room);
            Sign("МЕДПУНКТ", new Vector3(x, 2.2f, z + 4.23f), Quaternion.Euler(0, 180, 0), 2.1f, paper, room, false);
        }
        else if (number == 120)
        {
            Sign("ЛЕСТНИЦА  /  ДВОР", new Vector3(x, 2.7f, z + 4.23f), Quaternion.Euler(0, 180, 0), 2.3f, paper, room, false);
        }
        else
        {
            for (int row = 0; row < 3; row++)
                for (int col = 0; col < 2; col++) Desk(new Vector3(x - 1.65f + col * 3, 0, z - 1.6f + row * 1.7f), 0, room);
            Box("Blackboard frame", new Vector3(x, 1.8f, z + 4.32f), new Vector3(3.8f, 1.3f, .08f), wood, room);
            Box("Blackboard", new Vector3(x, 1.8f, z + 4.26f), new Vector3(3.65f, 1.15f, .025f), trim, room);
            Sign(number == 103 ? "НЕ ОСТАВАЙТЕСЬ ПОСЛЕ ПАР" : "ЗАНЯТИЯ ОКОНЧЕНЫ", new Vector3(x, 1.8f, z + 4.23f), Quaternion.Euler(0, 180, 0), 2.9f, paper, room, false);
        }
    }

    static void WindowedRoomOuterWall(float x, float z, Transform parent)
    {
        Box("Courtyard room sill", new Vector3(x, .54f, z), new Vector3(.22f, 1.08f, 9), plaster, parent);
        Box("Courtyard room head", new Vector3(x, 3.01f, z), new Vector3(.22f, .38f, 9), plaster, parent);
        foreach (float offset in new[] { -3.975f, -1.25f, 1.25f, 3.975f })
        {
            float width = Mathf.Abs(offset) > 3 ? 1.05f : .6f;
            Box("Window pier", new Vector3(x, 1.95f, z + offset), new Vector3(.22f, 1.74f, width), plaster, parent);
        }
    }

    static void MakeDoor(string name, Vector3 hinge, float yaw, bool exit, Transform parent)
    {
        var pivot = new GameObject("Door " + name).transform; pivot.SetParent(parent); pivot.position = hinge; pivot.rotation = Quaternion.Euler(0, yaw, 0);
        var door = pivot.gameObject.AddComponent<CampusDoor>(); door.room = name; door.exitDoor = exit;
        if (exit) door.swing = 95;
        LocalBox("Door leaf", new Vector3(.7f, 1.2f, 0), new Vector3(1.34f, 2.36f, .085f), exit ? metal : wood, pivot);
        LocalBox("Upper panel", new Vector3(.7f, 1.65f, -.055f), new Vector3(1.05f, .88f, .03f), exit ? trim : teal, pivot, false);
        LocalBox("Lower panel", new Vector3(.7f, .55f, -.055f), new Vector3(1.05f, .68f, .03f), exit ? trim : teal, pivot, false);
        LocalBox("Handle", new Vector3(1.16f, 1.04f, -.105f), new Vector3(.2f, .045f, .08f), metal, pivot, false);
        LocalBox("Inner handle", new Vector3(1.16f, 1.04f, .105f), new Vector3(.2f, .045f, .08f), metal, pivot, false);
        var frame = new GameObject("Frame " + name).transform; frame.SetParent(parent); frame.position = hinge; frame.rotation = pivot.rotation;
        LocalBox("Jamb", new Vector3(-.065f, 1.23f, 0), new Vector3(.09f, 2.46f, .25f), trim, frame);
        LocalBox("Jamb", new Vector3(1.465f, 1.23f, 0), new Vector3(.09f, 2.46f, .25f), trim, frame);
        LocalBox("Top", new Vector3(.7f, 2.43f, 0), new Vector3(1.6f, .1f, .25f), trim, frame);
    }

    static void Desk(Vector3 position, float yaw, Transform parent)
    {
        var desk = new GameObject("Desk").transform; desk.SetParent(parent); desk.position = position; desk.rotation = Quaternion.Euler(0, yaw, 0);
        LocalBox("Desktop", new Vector3(0, .81f, 0), new Vector3(1.6f, .09f, .75f), wood, desk);
        foreach (float x in new[] { -.66f, .66f }) foreach (float z in new[] { -.26f, .26f }) LocalBox("Desk leg", new Vector3(x, .39f, z), new Vector3(.045f, .78f, .045f), metal, desk);
        LocalBox("Chair seat", new Vector3(0, .45f, -.7f), new Vector3(.48f, .07f, .45f), wood, desk);
        LocalBox("Chair back", new Vector3(0, .76f, -.92f), new Vector3(.48f, .48f, .055f), wood, desk);
        foreach (float x in new[] { -.19f, .19f }) foreach (float z in new[] { -.87f, -.53f }) LocalBox("Chair leg", new Vector3(x, .22f, z), new Vector3(.035f, .44f, .035f), metal, desk);
    }

    static void Bench(Vector3 position, float yaw, Transform parent)
    {
        var bench = new GameObject("Bench").transform; bench.SetParent(parent); bench.position = position; bench.rotation = Quaternion.Euler(0, yaw, 0);
        for (int i = 0; i < 4; i++) LocalBox("Seat slat", new Vector3(0, .48f, -.19f + i * .12f), new Vector3(2.2f, .055f, .095f), wood, bench);
        LocalBox("Back", new Vector3(0, .83f, -.23f), new Vector3(2.2f, .38f, .055f), wood, bench);
        foreach (float x in new[] { -.8f, .8f }) LocalBox("Bench support", new Vector3(x, .22f, 0), new Vector3(.08f, .44f, .43f), metal, bench);
    }

    static void Fixture(Vector3 position, Transform parent, bool flicker, float intensity = 1.5f,
        bool powered = true, bool emergency = false)
    {
        Box("Fluorescent housing", position, new Vector3(.42f, .09f, 1.5f), metal, parent, false);
        var diffuser = Box("Light diffuser", position + Vector3.down * .055f,
            new Vector3(.33f, .035f, 1.38f), !powered ? deadLamp : emergency ? emergencyLamp : lamp, parent, false);
        if (!powered) return;
        var lightObject = new GameObject("Ceiling light"); lightObject.transform.SetParent(parent); lightObject.transform.position = position + Vector3.down * .25f;
        lightObject.transform.rotation = Quaternion.LookRotation(Vector3.down);
        var light = lightObject.AddComponent<Light>(); light.type = LightType.Spot;
        light.color = emergency ? new Color(1f, .16f, .11f) : new Color(.68f, .89f, .83f);
        light.intensity = emergency ? intensity * .8f : intensity; light.range = 7; light.spotAngle = 120;
        // Classroom lights need shadows to keep them from shining through the walls.
        light.shadows = LightShadows.Soft; light.shadowStrength = .85f;
        if (flicker)
        {
            var unstable = lightObject.AddComponent<UnsteadyLight>();
            unstable.offset = 3 + position.x * .13f + position.z * .17f;
            unstable.diffuser = diffuser.GetComponent<Renderer>();
        }
    }

    static void Wall(string name, Vector3 position, Vector3 size, Transform parent)
    {
        Box(name, position, size, plaster, parent);
        Box("Burgundy wall band", new Vector3(position.x, 1.13f, position.z), new Vector3(size.x + .012f, .28f, size.z + .012f), teal, parent, false);
        Box("Paint border", new Vector3(position.x, 1.29f, position.z), new Vector3(size.x + .022f, .035f, size.z + .022f), trim, parent, false);
        Box("Skirting", new Vector3(position.x, .07f, position.z), new Vector3(size.x + .03f, .14f, size.z + .03f), trim, parent, false);
    }

    static GameObject Box(string name, Vector3 position, Vector3 size, Material material, Transform parent, bool collider = true)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cube); obj.name = name; obj.transform.SetParent(parent); obj.transform.position = position; obj.transform.localScale = size;
        var renderer = obj.GetComponent<Renderer>(); renderer.sharedMaterial = material;
        if (Mathf.Min(size.x, Mathf.Min(size.y, size.z)) < .045f)
            renderer.shadowCastingMode = ShadowCastingMode.Off;
        if (!collider) Object.DestroyImmediate(obj.GetComponent<Collider>());
        return obj;
    }

    static GameObject LocalBox(string name, Vector3 position, Vector3 size, Material material, Transform parent, bool collider = true)
    {
        var obj = Box(name, Vector3.zero, size, material, parent, collider); obj.transform.localPosition = position; obj.transform.localRotation = Quaternion.identity; return obj;
    }

    static void Sign(string text, Vector3 position, Quaternion rotation, float width, Material background, Transform parent, bool backing = true)
    {
        var root = new GameObject("Sign " + text).transform; root.SetParent(parent); root.position = position; root.rotation = rotation;
        if (backing) LocalBox("Plate", Vector3.zero, new Vector3(width, .27f, .024f), background, root, false);
        var obj = new GameObject("Label"); obj.transform.SetParent(root, false); obj.transform.localPosition = new Vector3(0, 0, .018f); obj.transform.localRotation = Quaternion.Euler(0, 180, 0);
        var mesh = obj.AddComponent<TextMesh>(); mesh.text = text; mesh.font = font; mesh.fontSize = 64; mesh.characterSize = .047f;
        mesh.anchor = TextAnchor.MiddleCenter; mesh.alignment = TextAlignment.Center; mesh.color = backing ? new Color(.06f, .10f, .10f) : new Color(.7f, .76f, .67f);
        obj.GetComponent<MeshRenderer>().sharedMaterial = textMaterial;
        obj.AddComponent<CampusTextAtlas>();
        float measured = obj.GetComponent<Renderer>().bounds.size.magnitude;
        if (measured > width * .91f) obj.transform.localScale = Vector3.one * (width * .91f / measured);
    }

    static Material Mat(string name, Color color, float smooth = .05f)
    {
        string path = "Assets/Generated/" + name + ".mat";
        var result = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (result == null) { result = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(result, path); }
        result.color = color; result.SetFloat("_Glossiness", smooth); result.enableInstancing = true;
        EditorUtility.SetDirty(result); return result;
    }

    static void MakeFloorTexture()
    {
        const int size = 128;
        var texture = new Texture2D(size, size); var random = new System.Random(23);
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
        {
            float value = x < 2 || y < 2 ? .38f : .78f + (float)random.NextDouble() * .22f;
            texture.SetPixel(x, y, new Color(value, value, value));
        }
        texture.Apply(); File.WriteAllBytes("Assets/Generated/Terrazzo.png", texture.EncodeToPNG()); Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset("Assets/Generated/Terrazzo.png");
        floor.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Generated/Terrazzo.png"); floor.mainTextureScale = new Vector2(8, 40);
    }

    static void MakeMosaicTexture()
    {
        const int size = 128, cells = 8;
        var random = new System.Random(29);
        var sites = new Vector2[cells, cells];
        var shades = new float[cells, cells];
        for (int y = 0; y < cells; y++) for (int x = 0; x < cells; x++)
        {
            sites[x, y] = new Vector2(x + .23f + (float)random.NextDouble() * .54f,
                y + .23f + (float)random.NextDouble() * .54f);
            shades[x, y] = .66f + (float)random.NextDouble() * .3f;
        }
        var texture = new Texture2D(size, size);
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
        {
            float px = (x + .5f) * cells / size, py = (y + .5f) * cells / size;
            int cx = Mathf.FloorToInt(px), cy = Mathf.FloorToInt(py);
            float closest = float.MaxValue, next = float.MaxValue, shade = .7f;
            for (int oy = -1; oy <= 1; oy++) for (int ox = -1; ox <= 1; ox++)
            {
                int sx = (cx + ox + cells) % cells, sy = (cy + oy + cells) % cells;
                Vector2 site = sites[sx, sy] + new Vector2(cx + ox - sx, cy + oy - sy);
                float distance = (new Vector2(px, py) - site).sqrMagnitude;
                if (distance < closest) { next = closest; closest = distance; shade = shades[sx, sy]; }
                else if (distance < next) next = distance;
            }
            float color = next - closest < .08f ? .4f : shade + (float)random.NextDouble() * .025f;
            texture.SetPixel(x, y, new Color(color, color, color * .98f));
        }
        texture.Apply(); File.WriteAllBytes("Assets/Generated/Mosaic.png", texture.EncodeToPNG()); Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset("Assets/Generated/Mosaic.png");
        var importer = (TextureImporter)AssetImporter.GetAtPath("Assets/Generated/Mosaic.png");
        importer.filterMode = FilterMode.Trilinear;
        importer.anisoLevel = 8;
        importer.SaveAndReimport();
        var asset = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Generated/Mosaic.png");
        mosaic.mainTexture = asset; mosaic.mainTextureScale = new Vector2(4, 18);
        mosaicAcross.mainTexture = asset; mosaicAcross.mainTextureScale = new Vector2(20, 3);
        EditorUtility.SetDirty(mosaic); EditorUtility.SetDirty(mosaicAcross);
    }

    [MenuItem("Furr/2. Build Windows")]
    public static void Build()
    {
        if (!File.Exists(ScenePath)) Generate();
        Directory.CreateDirectory("Builds/Windows-Optimized");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { ScenePath }, locationPathName = "Builds/Windows-Optimized/Furr.exe",
            target = BuildTarget.StandaloneWindows64, options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded) throw new System.Exception("Campus build failed: " + report.summary.result);
        Debug.Log("CAMPUS_BUILD_OK: " + report.summary.totalSize + " bytes");
    }

    public static void GenerateAndBuild() { Generate(); Build(); }
}
