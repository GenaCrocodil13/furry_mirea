using UnityEditor;
using UnityEngine;

// The map is deliberately an approximation of the Pulse floor plan, not a surveyed model.
// Levels are built around the existing first-floor coordinates in CampusBuilder.
public static class CampusUpperFloors
{
    const float Storey = 3.8f;
    static Material plaster, dado, trim, floor, roomFloor, ceiling, stair, glass, doorWood, metal, lamp, deadLamp, sign;
    static Font font;
    static Material textMaterial;

    public static void Build(Transform root)
    {
        plaster = Load("Plaster"); dado = Load("Burgundy dado"); trim = Load("Edges");
        floor = Load("Mosaic floor"); roomFloor = Load("Terrazzo"); ceiling = Load("Ceiling");
        stair = Load("Stair burgundy"); glass = Load("Courtyard glazing");
        doorWood = Load("Oak"); metal = Load("Old steel"); lamp = Load("Fluorescent");
        deadLamp = Load("Unlit fluorescent");
        sign = Load("Paper");
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        textMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Generated/Depth Text.mat");

        var upper = new GameObject("Upper floors 2–4").transform;
        upper.SetParent(root);
        BuildFullFloor(upper, 1);
        BuildFullFloor(upper, 2);
        BuildFourthFloor(upper);

        var stairs = new GameObject("Three courtyard stairwells").transform;
        stairs.SetParent(root);
        BuildStairwell(stairs, "A · 120", 9.8f, 17.8f, 5f, 16.5f, 9f, 6.7f, true, 3);
        BuildStairwell(stairs, "B · 183", 24f, 31.6f, 9f, 17.4f, 13f, 10f, false, 2);
        BuildStairwell(stairs, "C · 186/188", 24f, 31.6f, -15f, -6.4f, -11f, -13.7f, false, 3);
    }

    static void BuildFullFloor(Transform parent, int level)
    {
        float y = level * Storey;
        int hundred = (level + 1) * 100;
        var root = Child(parent, "Этаж " + (level + 1));
        Box("West corridor", new Vector3(0, y - .12f, .8f), new Vector3(4.8f, .24f, 33.6f), floor, root);
        Box("North corridor", new Vector3(17, y - .12f, 20), new Vector3(38.8f, .24f, 4.8f), floor, root);
        Box("East corridor", new Vector3(34, y - .12f, -2.4f), new Vector3(4.8f, .24f, 40), floor, root);
        Box("East lower turn", new Vector3(28.8f, y - .12f, -20), new Vector3(5.6f, .24f, 4.8f), floor, root);
        Box("West ceiling", new Vector3(0, y + 3.35f, .8f), new Vector3(4.8f, .2f, 33.6f), ceiling, root, false);
        Box("North ceiling", new Vector3(17, y + 3.35f, 20), new Vector3(38.8f, .2f, 4.8f), ceiling, root, false);
        Box("East ceiling", new Vector3(34, y + 3.35f, -2.4f), new Vector3(4.8f, .2f, 40), ceiling, root, false);

        // An enclosed, flat bridge passes through the classroom strip to stair A.
        BridgeToA(root, y);
        GlassWallX(root, 2.4f, -16, 7.8f, y);
        GlassWallX(root, 2.4f, 10.2f, 17.6f, y);
        GlassWallZ(root, 17.6f, 2.4f, 31.6f, y);
        GlassWallX(root, 31.6f, -22, -12.1f, y);
        GlassWallX(root, 31.6f, -9.9f, 12.1f, y);
        GlassWallX(root, 31.6f, 13.9f, 17.6f, y);
        Wall(root, "West end", new Vector3(-2.4f, y + 1.6f, 18.8f), new Vector3(.22f, 3.2f, 2.4f), y);
        Wall(root, "West lower end", new Vector3(0, y + 1.6f, -16), new Vector3(4.8f, 3.2f, .22f), y);
        Wall(root, "East lower end", new Vector3(31.2f, y + 1.6f, -22.4f), new Vector3(10.4f, 3.2f, .22f), y);
        // The entrance stair gallery joins the second-floor corridor here.
        if (level != 1)
            Wall(root, "West exterior end", new Vector3(-2.4f, y + 1.6f, -15.13f), new Vector3(.22f, 3.2f, 1.75f), y);
        Wall(root, "West exterior upper gap", new Vector3(-2.4f, y + 1.6f, 17.83f), new Vector3(.22f, 3.2f, 9.15f), y);
        Wall(root, "North exterior west gap", new Vector3(-1.13f, y + 1.6f, 22.4f), new Vector3(2.55f, 3.2f, .22f), y);
        Wall(root, "North exterior east gap", new Vector3(33.53f, y + 1.6f, 22.4f), new Vector3(5.75f, 3.2f, .22f), y);
        Wall(root, "East exterior lower gap", new Vector3(36.4f, y + 1.6f, -21.63f), new Vector3(.22f, 3.2f, .75f), y);
        Wall(root, "East exterior upper gap", new Vector3(36.4f, y + 1.6f, 21.93f), new Vector3(.22f, 3.2f, .95f), y);

        for (int i = 0; i < 5; i++)
            RoomOnSide(root, "Запад", -2.4f, y, -11.2f + i * 6.1f, hundred + 2 + i * 4, false);
        for (int i = 0; i < 5; i++)
            RoomOnNorth(root, y, 3.2f + i * 6.1f, hundred + 22 + i * 3);
        for (int i = 0; i < 7; i++)
            RoomOnSide(root, "Восток", 36.4f, y, -18.2f + i * 6.1f, hundred + 50 + i * 5, true);
        LightsAlong(root, y);
        Label(root, (level + 1) + " ЭТАЖ", new Vector3(0, y + 2.75f, 17.5f), Quaternion.identity, 1.6f);
    }

    static void BuildFourthFloor(Transform parent)
    {
        float y = 3 * Storey;
        var nw = Child(parent, "Этаж 4 · северо-западное крыло");
        Box("West corridor", new Vector3(0, y - .12f, 7.8f), new Vector3(4.8f, .24f, 19.6f), floor, nw);
        Box("North short corridor", new Vector3(9, y - .12f, 20), new Vector3(22.8f, .24f, 4.8f), floor, nw);
        Box("West ceiling", new Vector3(0, y + 3.35f, 7.8f), new Vector3(4.8f, .2f, 19.6f), ceiling, nw, false);
        Box("North ceiling", new Vector3(9, y + 3.35f, 20), new Vector3(22.8f, .2f, 4.8f), ceiling, nw, false);
        BridgeToA(nw, y);
        GlassWallX(nw, 2.4f, -2, 7.8f, y);
        GlassWallX(nw, 2.4f, 10.2f, 17.6f, y);
        GlassWallZ(nw, 17.6f, 2.4f, 20.4f, y);
        Wall(nw, "West wing end", new Vector3(0, y + 1.6f, -2), new Vector3(4.8f, 3.2f, .22f), y);
        Wall(nw, "North wing end", new Vector3(20.4f, y + 1.6f, 20), new Vector3(.22f, 3.2f, 4.8f), y);
        Wall(nw, "West exterior upper gap", new Vector3(-2.4f, y + 1.6f, 19.38f), new Vector3(.22f, 3.2f, 6.05f), y);
        Wall(nw, "North exterior west gap", new Vector3(-1.13f, y + 1.6f, 22.4f), new Vector3(2.55f, 3.2f, .22f), y);
        Wall(nw, "North exterior east gap", new Vector3(19.43f, y + 1.6f, 22.4f), new Vector3(1.95f, 3.2f, .22f), y);
        for (int i = 0; i < 3; i++)
            RoomOnSide(nw, "Запад", -2.4f, y, 1.1f + i * 6.1f, 401 + i * 8, false);
        for (int i = 0; i < 3; i++)
            RoomOnNorth(nw, y, 3.2f + i * 6.1f, 425 + i * 5);
        LightsAlong(nw, y, true);

        // This block is reached from stair C only. There is no 4F link across the yard.
        var se = Child(parent, "Этаж 4 · отдельный юго-восточный блок");
        Box("East corridor", new Vector3(34, y - .12f, -12.7f), new Vector3(4.8f, .24f, 15.4f), floor, se);
        Box("Short lower turn", new Vector3(27.8f, y - .12f, -18), new Vector3(7.6f, .24f, 4.8f), floor, se);
        Box("East ceiling", new Vector3(34, y + 3.35f, -12.7f), new Vector3(4.8f, .2f, 15.4f), ceiling, se, false);
        Box("Turn ceiling", new Vector3(27.8f, y + 3.35f, -18), new Vector3(7.6f, .2f, 4.8f), ceiling, se, false);
        GlassWallX(se, 31.6f, -15.6f, -12.1f, y);
        GlassWallX(se, 31.6f, -9.9f, -5f, y);
        Wall(se, "Block north end", new Vector3(34, y + 1.6f, -5), new Vector3(4.8f, 3.2f, .22f), y);
        Wall(se, "Block south end", new Vector3(30.2f, y + 1.6f, -20.4f), new Vector3(12.4f, 3.2f, .22f), y);
        Wall(se, "East exterior lower gap", new Vector3(36.4f, y + 1.6f, -20.28f), new Vector3(.22f, 3.2f, 1.45f), y);
        Wall(se, "East exterior upper gap", new Vector3(36.4f, y + 1.6f, -6.18f), new Vector3(.22f, 3.2f, 2.35f), y);
        RoomOnSide(se, "Восток", 36.4f, y, -16.5f, 438, true);
        RoomOnSide(se, "Восток", 36.4f, y, -10.4f, 450, true);
        Label(se, "АКТОВЫЙ ЗАЛ →", new Vector3(36.18f, y + 2.65f, -10.4f), Quaternion.Euler(0, -90, 0), 2f);
        LightsAlong(se, y, false, true);
    }

    static void BridgeToA(Transform parent, float y)
    {
        Box("Bridge to stair 120", new Vector3(6.1f, y - .12f, 9), new Vector3(7.4f, .24f, 2.4f), floor, parent);
        Box("Bridge ceiling", new Vector3(6.1f, y + 3.35f, 9), new Vector3(7.4f, .2f, 2.4f), ceiling, parent, false);
        Wall(parent, "Bridge south", new Vector3(6.1f, y + 1.6f, 7.8f), new Vector3(7.4f, 3.2f, .2f), y);
        Wall(parent, "Bridge north", new Vector3(6.1f, y + 1.6f, 10.2f), new Vector3(7.4f, 3.2f, .2f), y);
    }

    static void BuildStairwell(Transform parent, string name, float minX, float maxX,
        float minZ, float maxZ, float corridorZ, float courtyardZ, bool corridorWest, int topLevel)
    {
        var root = Child(parent, "Лестница " + name);
        float corridorX = corridorWest ? minX : maxX;
        float yardX = corridorWest ? maxX : minX;
        float near = corridorWest ? minX + 1.6f : maxX - 1.6f;
        float far = corridorWest ? maxX - 1.6f : minX + 1.6f;
        float firstFlightZ = corridorWest ? corridorZ + 1.5f : corridorZ - .2f;
        float secondFlightZ = firstFlightZ + 2.8f;
        float landingMinZ = firstFlightZ - (corridorWest ? 2.1f : 1.1f);
        float landingMaxZ = secondFlightZ + 1.1f;

        Box("Ground-level stair lobby", new Vector3((minX + maxX) / 2, -.12f, (minZ + maxZ) / 2),
            new Vector3(maxX - minX, .24f, maxZ - minZ), roomFloor, root);
        // The unobstructed south strip connects the corridor and the courtyard door at floor 1.
        Box("Courtyard access path", new Vector3((minX + maxX) / 2, .012f, courtyardZ),
            new Vector3(maxX - minX - .4f, .018f, 1.5f), floor, root, false);

        for (int level = 0; level <= topLevel; level++)
        {
            float y = level * Storey;
            var storey = Child(root, "Уровень " + (level + 1));
            if (level > 0)
            {
                Box("Main landing", new Vector3((corridorX + near) / 2, y - .12f, (landingMinZ + landingMaxZ) / 2),
                    new Vector3(Mathf.Abs(near - corridorX), .24f, landingMaxZ - landingMinZ), stair, storey);
            }
            if (level < topLevel)
            {
                Box("Mid landing", new Vector3((far + yardX) / 2, y + 1.78f, (landingMinZ + landingMaxZ) / 2),
                    new Vector3(Mathf.Abs(yardX - far), .24f, landingMaxZ - landingMinZ), stair, storey);
                Flight(storey, near, far, firstFlightZ, y, y + 1.9f);
                Flight(storey, far, near, secondFlightZ, y + 1.9f, y + Storey);
            }

            // Each floor is a real enclosed room. The east/west opening is the corridor entrance.
            Wall(storey, "South wall", new Vector3((minX + maxX) / 2, y + 1.6f, minZ),
                new Vector3(maxX - minX, 3.2f, .22f), y);
            Wall(storey, "North wall", new Vector3((minX + maxX) / 2, y + 1.6f, maxZ),
                new Vector3(maxX - minX, 3.2f, .22f), y);
            SplitWallForDoor(storey, corridorX, minZ, maxZ, corridorZ, y);
            if (level == 0)
            {
                SplitWallForDoor(storey, yardX, minZ, maxZ, courtyardZ, y);
                Door(storey, "ЛЕСТНИЦА " + name, corridorX, y, corridorZ, corridorWest ? 90 : -90);
                Door(storey, "ВО ДВОР", yardX, y, courtyardZ, corridorWest ? 90 : -90);
            }
            else
            {
                Wall(storey, "Courtyard exterior", new Vector3(yardX, y + 1.6f, (minZ + maxZ) / 2),
                    new Vector3(.22f, 3.2f, maxZ - minZ), y);
                Door(storey, "ЛЕСТНИЦА " + name, corridorX, y, corridorZ, corridorWest ? 90 : -90);
            }
            Box("Stairwell ceiling lamp", new Vector3((minX + maxX) / 2, y + 3.12f, corridorZ),
                new Vector3(.5f, .06f, 1.2f), lamp, storey, false);
            PointLight(storey, new Vector3((minX + maxX) / 2, y + 2.9f, corridorZ), 6f, 1.2f);
            Label(storey, (level + 1) + " ЭТАЖ", new Vector3(corridorX + (corridorWest ? .14f : -.14f), y + 2.73f, corridorZ),
                Quaternion.Euler(0, corridorWest ? 90 : -90, 0), 1.45f);
        }
        Box("Stairwell roof", new Vector3((minX + maxX) / 2, topLevel * Storey + 3.35f, (minZ + maxZ) / 2),
            new Vector3(maxX - minX, .2f, maxZ - minZ), ceiling, root, false);
    }

    static void Flight(Transform parent, float startX, float endX, float z, float lowY, float highY)
    {
        float run = Mathf.Abs(endX - startX);
        float rise = highY - lowY;
        float angle = Mathf.Atan2(rise, run) * Mathf.Rad2Deg * Mathf.Sign(endX - startX);
        var ramp = Box("Walkable staircase ramp", new Vector3((startX + endX) / 2, (lowY + highY) / 2 - .07f, z),
            new Vector3(Mathf.Sqrt(run * run + rise * rise), .14f, 1.62f), stair, parent);
        ramp.transform.rotation = Quaternion.Euler(0, 0, angle);
        for (int i = 0; i < 10; i++)
        {
            float t = (i + .5f) / 10f;
            Box("Step tread", new Vector3(Mathf.Lerp(startX, endX, t), Mathf.Lerp(lowY, highY, t) + .025f, z),
                new Vector3(run / 10f, .04f, 1.68f), trim, parent, false);
        }
        // Low-profile rails cue the direction without narrowing the 1.6 m walkable flight.
        foreach (float side in new[] { -1f, 1f })
        {
            var rail = Box("Stair handrail", new Vector3((startX + endX) / 2, (lowY + highY) / 2 + .88f, z + side * .91f),
                new Vector3(Mathf.Sqrt(run * run + rise * rise), .07f, .07f), metal, parent, false);
            rail.transform.rotation = ramp.transform.rotation;
        }
    }

    static void SplitWallForDoor(Transform parent, float x, float minZ, float maxZ, float doorZ, float y)
    {
        float lowerEnd = doorZ - .85f, upperStart = doorZ + .85f;
        Wall(parent, "Door wall south", new Vector3(x, y + 1.6f, (minZ + lowerEnd) / 2),
            new Vector3(.22f, 3.2f, lowerEnd - minZ), y);
        Wall(parent, "Door wall north", new Vector3(x, y + 1.6f, (maxZ + upperStart) / 2),
            new Vector3(.22f, 3.2f, maxZ - upperStart), y);
        Box("Door lintel", new Vector3(x, y + 2.81f, doorZ), new Vector3(.22f, .78f, 1.7f), plaster, parent);
    }

    static void RoomOnSide(Transform parent, string name, float edgeX, float y, float z, int number, bool east)
    {
        var room = Child(parent, name + " · " + number);
        float centerX = edgeX + (east ? 3.7f : -3.7f);
        float outerX = edgeX + (east ? 7.4f : -7.4f);
        Box("Room floor", new Vector3(centerX, y - .12f, z), new Vector3(7.4f, .24f, 6.1f), roomFloor, room);
        Box("Room ceiling", new Vector3(centerX, y + 3.35f, z), new Vector3(7.4f, .2f, 6.1f), ceiling, room, false);
        Wall(room, "Exterior", new Vector3(outerX, y + 1.6f, z), new Vector3(.22f, 3.2f, 6.1f), y);
        foreach (float d in new[] { -3.05f, 3.05f })
            Wall(room, "Partition", new Vector3(centerX, y + 1.6f, z + d), new Vector3(7.4f, 3.2f, .2f), y);
        SplitWallForDoor(room, edgeX, z - 3.05f, z + 3.05f, z, y);
        Door(room, number.ToString(), edgeX, y, z, east ? -90 : 90);
        Label(room, number.ToString(), new Vector3(edgeX + (east ? -.16f : .16f), y + 2.7f, z + 1.27f),
            Quaternion.Euler(0, east ? -90 : 90, 0), .65f);
        Box("Window", new Vector3(outerX + (east ? .12f : -.12f), y + 1.9f, z),
            new Vector3(.06f, 1.5f, 2.3f), glass, room, false);
    }

    static void RoomOnNorth(Transform parent, float y, float x, int number)
    {
        var room = Child(parent, "Север · " + number);
        Box("Room floor", new Vector3(x, y - .12f, 26.2f), new Vector3(6.1f, .24f, 7.6f), roomFloor, room);
        Box("Room ceiling", new Vector3(x, y + 3.35f, 26.2f), new Vector3(6.1f, .2f, 7.6f), ceiling, room, false);
        Wall(room, "North wall", new Vector3(x, y + 1.6f, 30), new Vector3(6.1f, 3.2f, .22f), y);
        foreach (float d in new[] { -3.05f, 3.05f })
            Wall(room, "Partition", new Vector3(x + d, y + 1.6f, 26.2f), new Vector3(.22f, 3.2f, 7.6f), y);
        float left = x - 3.05f, right = x + 3.05f;
        Wall(room, "Door left", new Vector3((left + x - .85f) / 2, y + 1.6f, 22.4f),
            new Vector3(x - .85f - left, 3.2f, .22f), y);
        Wall(room, "Door right", new Vector3((x + .85f + right) / 2, y + 1.6f, 22.4f),
            new Vector3(right - x - .85f, 3.2f, .22f), y);
        Box("Door lintel", new Vector3(x, y + 2.81f, 22.4f), new Vector3(1.7f, .78f, .22f), plaster, room);
        Door(room, number.ToString(), x - .7f, y, 22.4f, 0, true);
        Label(room, number.ToString(), new Vector3(x + 1.4f, y + 2.7f, 22.22f), Quaternion.identity, .65f);
        Box("Window", new Vector3(x, y + 1.9f, 30.12f), new Vector3(2.3f, 1.5f, .06f), glass, room, false);
    }

    static void LightsAlong(Transform parent, float y, bool westOnly = false, bool southEastOnly = false)
    {
        if (!southEastOnly)
        {
            int bay = 0;
            for (float z = westOnly ? 1 : -12; z <= 16; z += 7)
                LightPanel(parent, new Vector3(0, y + 3.14f, z), bay++ % 2 == 0);
            bay = 0;
            for (float x = 6; x <= (westOnly ? 18 : 30); x += 8)
                LightPanel(parent, new Vector3(x, y + 3.14f, 20), bay++ % 2 == 0 || x >= (westOnly ? 14 : 30));
        }
        if (!westOnly)
        {
            int bay = 0;
            for (float z = -17; z <= (southEastOnly ? -7 : 18); z += 7)
                LightPanel(parent, new Vector3(34, y + 3.14f, z), bay++ % 2 == 0 || z >= 18);
        }
    }

    static void LightPanel(Transform parent, Vector3 position, bool powered)
    {
        Box("Ceiling luminaire", position, new Vector3(.45f, .07f, 1.1f), powered ? lamp : deadLamp, parent, false);
        if (powered) PointLight(parent, position + Vector3.down * .18f, 7f, 1.05f);
    }

    static void PointLight(Transform parent, Vector3 position, float range, float intensity)
    {
        var obj = Child(parent, "Light"); obj.position = position;
        var light = obj.gameObject.AddComponent<Light>(); light.type = LightType.Point;
        light.range = range; light.intensity = intensity; light.color = new Color(.72f, .86f, .79f);
        light.shadows = LightShadows.None;
    }

    static void GlassWallX(Transform parent, float x, float minZ, float maxZ, float y)
    {
        if (maxZ <= minZ) return;
        float centerZ = (minZ + maxZ) / 2, length = maxZ - minZ;
        Box("Courtyard window sill", new Vector3(x, y + .53f, centerZ), new Vector3(.22f, 1.06f, length), plaster, parent);
        Box("Courtyard window head", new Vector3(x, y + 2.91f, centerZ), new Vector3(.22f, .82f, length), plaster, parent);
        Box("Courtyard glazing", new Vector3(x, y + 1.81f, centerZ), new Vector3(.08f, 1.5f, length), glass, parent);
        for (float z = minZ; z < maxZ; z += 3.2f)
            Box("Window mullion", new Vector3(x, y + 1.81f, z), new Vector3(.18f, 1.5f, .09f), metal, parent, false);
    }

    static void GlassWallZ(Transform parent, float z, float minX, float maxX, float y)
    {
        float centerX = (minX + maxX) / 2, length = maxX - minX;
        Box("Courtyard window sill", new Vector3(centerX, y + .53f, z), new Vector3(length, 1.06f, .22f), plaster, parent);
        Box("Courtyard window head", new Vector3(centerX, y + 2.91f, z), new Vector3(length, .82f, .22f), plaster, parent);
        Box("Courtyard glazing", new Vector3(centerX, y + 1.81f, z), new Vector3(length, 1.5f, .08f), glass, parent);
        for (float x = minX; x < maxX; x += 3.2f)
            Box("Window mullion", new Vector3(x, y + 1.81f, z), new Vector3(.09f, 1.5f, .18f), metal, parent, false);
    }

    static void Door(Transform parent, string label, float x, float y, float z, float yaw, bool alongZ = false)
    {
        float dx = alongZ ? 0 : .7f * Mathf.Cos(yaw * Mathf.Deg2Rad);
        float dz = alongZ ? 0 : -.7f * Mathf.Sin(yaw * Mathf.Deg2Rad);
        var pivot = Child(parent, "Door " + label);
        pivot.position = new Vector3(x - dx, y, z - dz);
        pivot.rotation = Quaternion.Euler(0, yaw, 0);
        var door = pivot.gameObject.AddComponent<CampusDoor>(); door.room = label; door.exitDoor = false;
        Box("Door leaf", Vector3.zero, new Vector3(1.34f, 2.36f, .085f), doorWood, pivot).transform.localPosition = new Vector3(.7f, 1.2f, 0);
        Box("Door panel", Vector3.zero, new Vector3(1.04f, 1.53f, .02f), dado, pivot, false).transform.localPosition = new Vector3(.7f, 1.17f, -.05f);
        Box("Handle", Vector3.zero, new Vector3(.17f, .05f, .12f), metal, pivot, false).transform.localPosition = new Vector3(1.13f, 1.03f, -.11f);
        if (alongZ)
        {
            // North-facing room doors use a hinge on the left edge of the opening.
            pivot.position = new Vector3(x, y, z);
        }
    }

    static void Label(Transform parent, string caption, Vector3 position, Quaternion rotation, float width)
    {
        var board = Child(parent, "Sign " + caption); board.position = position; board.rotation = rotation;
        Box("Plate", Vector3.zero, new Vector3(width, .28f, .03f), sign, board, false).transform.localPosition = Vector3.zero;
        var obj = Child(board, "Text"); obj.localPosition = new Vector3(0, 0, .02f);
        obj.localRotation = Quaternion.Euler(0, 180, 0);
        var mesh = obj.gameObject.AddComponent<TextMesh>(); mesh.text = caption; mesh.font = font;
        mesh.fontSize = 64; mesh.characterSize = .045f; mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center; mesh.color = new Color(.07f, .08f, .08f);
        obj.GetComponent<MeshRenderer>().sharedMaterial = textMaterial;
        obj.gameObject.AddComponent<CampusTextAtlas>();
        float measured = obj.GetComponent<Renderer>().bounds.size.magnitude;
        if (measured > width * .9f) obj.localScale = Vector3.one * (width * .9f / measured);
    }

    static void Wall(Transform parent, string name, Vector3 position, Vector3 size, float floorY)
    {
        Box(name, position, size, plaster, parent);
        Box("Wall dado", new Vector3(position.x, floorY + 1.12f, position.z),
            new Vector3(size.x + .012f, .27f, size.z + .012f), dado, parent, false);
        Box("Skirting", new Vector3(position.x, floorY + .07f, position.z),
            new Vector3(size.x + .02f, .14f, size.z + .02f), trim, parent, false);
    }

    static GameObject Box(string name, Vector3 position, Vector3 scale, Material material, Transform parent, bool collider = true)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name; obj.transform.SetParent(parent); obj.transform.position = position;
        obj.transform.localRotation = Quaternion.identity;
        obj.transform.localScale = scale;
        var renderer = obj.GetComponent<Renderer>(); renderer.sharedMaterial = material;
        if (Mathf.Min(scale.x, Mathf.Min(scale.y, scale.z)) < .045f)
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        if (!collider) Object.DestroyImmediate(obj.GetComponent<Collider>());
        return obj;
    }

    static Transform Child(Transform parent, string name)
    {
        var result = new GameObject(name).transform; result.SetParent(parent); return result;
    }

    static Material Load(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Material>("Assets/Generated/" + name + ".mat");
    }
}
