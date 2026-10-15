using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Runs only when the standalone player is started with -campusQA.
// Exercises the same movement, interaction ray and door colliders used by the player.
public sealed class CampusSmokeCheck : MonoBehaviour
{
    readonly List<string> checks = new List<string>();
    readonly List<string> errors = new List<string>();
    string output;

    void OnEnable() { Application.logMessageReceived += OnLog; }
    void OnDisable() { Application.logMessageReceived -= OnLog; }
    void OnLog(string message, string trace, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) errors.Add(message);
    }

    IEnumerator Start()
    {
        Application.runInBackground = true;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../..", "QA"));
        Directory.CreateDirectory(output);
        yield return null;
        var session = CampusSession.Instance;
        var player = session.player;
        bool catchOnly = System.Array.Exists(System.Environment.GetCommandLineArgs(), x => x == "-campusQACatch");
        bool foxRouteOnly = System.Array.Exists(System.Environment.GetCommandLineArgs(), x => x == "-campusQAFoxRoute");
        bool foxSouthOnly = System.Array.Exists(System.Environment.GetCommandLineArgs(), x => x == "-campusQAFoxSouth");
        bool displayOnly = System.Array.Exists(System.Environment.GetCommandLineArgs(), x => x == "-campusQADisplay");
        bool mapOnly = System.Array.Exists(System.Environment.GetCommandLineArgs(), x => x == "-campusQAMap");
        bool entranceOnly = System.Array.Exists(System.Environment.GetCommandLineArgs(), x => x == "-campusQAEntrance");
        bool charactersOnly = System.Array.Exists(System.Environment.GetCommandLineArgs(), x => x == "-campusQACharacters");
        bool animationOnly = System.Array.Exists(System.Environment.GetCommandLineArgs(), x => x == "-campusQAAnimation");
        bool performanceOnly = System.Array.Exists(System.Environment.GetCommandLineArgs(), x => x == "-campusQAPerformance");
        bool surfacesOnly = System.Array.Exists(System.Environment.GetCommandLineArgs(), x => x == "-campusQASurfaces");
        bool passagesOnly = System.Array.Exists(System.Environment.GetCommandLineArgs(), x => x == "-campusQAPassages");
        // Hidden windows have no presented screen buffer; camera renders still work.
        bool captureMenu = !catchOnly && !foxRouteOnly && !foxSouthOnly && !displayOnly && !mapOnly && !entranceOnly && !charactersOnly && !animationOnly && !performanceOnly && !surfacesOnly && !passagesOnly &&
            !System.Array.Exists(System.Environment.GetCommandLineArgs(), x => x == "-campusQANoScreen");
        if (captureMenu)
        {
            yield return new WaitForSeconds(.4f);
            yield return new WaitForEndOfFrame();
            var menu = ScreenCapture.CaptureScreenshotAsTexture();
            Check(menu != null, "Menu screenshot captured");
            if (menu != null) { File.WriteAllBytes(Path.Combine(output, "00-menu.png"), menu.EncodeToPNG()); Destroy(menu); }
        }
        if (displayOnly)
        {
            const string modeKey = "CampusDisplayMode", widthKey = "CampusWindowWidth", heightKey = "CampusWindowHeight";
            bool hadMode = PlayerPrefs.HasKey(modeKey), hadWidth = PlayerPrefs.HasKey(widthKey), hadHeight = PlayerPrefs.HasKey(heightKey);
            int savedMode = PlayerPrefs.GetInt(modeKey), savedWidth = PlayerPrefs.GetInt(widthKey), savedHeight = PlayerPrefs.GetInt(heightKey);
            int screenWidth = Screen.width, screenHeight = Screen.height;

            session.SetDisplayMode(FullScreenMode.Windowed);
            for (int i = 0; i < 3; i++) yield return null;
            yield return new WaitForSecondsRealtime(.75f);
            Check(session.DisplayMode == FullScreenMode.Windowed &&
                PlayerPrefs.GetInt(modeKey) == (int)FullScreenMode.Windowed, "Windowed mode is selected and saved");
            Check(Screen.fullScreenMode == FullScreenMode.Windowed, "Windowed mode is applied to screen");

            session.SetDisplayMode(FullScreenMode.FullScreenWindow);
            for (int i = 0; i < 3; i++) yield return null;
            yield return new WaitForSecondsRealtime(.75f);
            Check(session.DisplayMode == FullScreenMode.FullScreenWindow &&
                PlayerPrefs.GetInt(modeKey) == (int)FullScreenMode.FullScreenWindow, "Borderless mode is selected and saved");
            Check(Screen.fullScreenMode == FullScreenMode.FullScreenWindow, "Borderless mode is applied to screen");

            bool focusedBeforeExclusive = Application.isFocused;
            checks.Add("INFO: Game focused before Exclusive request: " + focusedBeforeExclusive);
            if (focusedBeforeExclusive)
            {
                session.SetDisplayMode(FullScreenMode.ExclusiveFullScreen);
                yield return new WaitForSecondsRealtime(2.5f);
                FullScreenMode actualMode = Screen.fullScreenMode;
                checks.Add("INFO: Screen.fullScreenMode after Exclusive request: " + actualMode);
                Check(actualMode == FullScreenMode.ExclusiveFullScreen || actualMode == FullScreenMode.FullScreenWindow,
                    "Exclusive mode is applied or falls back to borderless");
                Check(session.DisplayMode == actualMode && PlayerPrefs.HasKey(modeKey) &&
                    PlayerPrefs.GetInt(modeKey) == (int)actualMode, "Selected and saved modes match the screen");
                if (actualMode == FullScreenMode.FullScreenWindow)
                    checks.Add("NOTE: ExclusiveFullScreen is unavailable; FullScreenWindow fallback is active.");
            }
            else
            {
                Check(false, "Exclusive mode requires the game window to be focused");
            }

            Screen.SetResolution(screenWidth, screenHeight, FullScreenMode.Windowed);
            for (int i = 0; i < 3; i++) yield return null;
            Check(Screen.fullScreenMode == FullScreenMode.Windowed, "Windowed mode is restored before exit");
            if (hadMode) PlayerPrefs.SetInt(modeKey, savedMode); else PlayerPrefs.DeleteKey(modeKey);
            if (hadWidth) PlayerPrefs.SetInt(widthKey, savedWidth); else PlayerPrefs.DeleteKey(widthKey);
            if (hadHeight) PlayerPrefs.SetInt(heightKey, savedHeight); else PlayerPrefs.DeleteKey(heightKey);
            PlayerPrefs.Save();
            Check(PlayerPrefs.HasKey(modeKey) == hadMode && PlayerPrefs.HasKey(widthKey) == hadWidth &&
                PlayerPrefs.HasKey(heightKey) == hadHeight &&
                (!hadMode || PlayerPrefs.GetInt(modeKey) == savedMode) &&
                (!hadWidth || PlayerPrefs.GetInt(widthKey) == savedWidth) &&
                (!hadHeight || PlayerPrefs.GetInt(heightKey) == savedHeight), "Previous display preferences are restored");

            var displayReport = new List<string>(checks);
            foreach (var error in errors) displayReport.Add("RUNTIME ERROR: " + error);
            bool displayPassed = !checks.Exists(x => x.StartsWith("FAIL")) && errors.Count == 0;
            displayReport.Insert(0, displayPassed ? "PASS: Campus display checks" : "FAIL: Campus display checks");
            File.WriteAllLines(Path.Combine(output, "display-checks.txt"), displayReport);
            Debug.Log("CAMPUS_QA_DISPLAY_" + (displayPassed ? "PASS" : "FAIL"));
            Application.Quit(displayPassed ? 0 : 1);
            yield break;
        }
        session.Begin();
        if(System.Array.Exists(System.Environment.GetCommandLineArgs(),x=>x=="-campusQAShadows"))
        {
            yield return StartCoroutine(gameObject.AddComponent<CampusShadowCheck>().Run(player));
            yield break;
        }
        if(System.Array.Exists(System.Environment.GetCommandLineArgs(),x=>x=="-campusQAOverlaps"))
        {
            yield return StartCoroutine(gameObject.AddComponent<CampusOverlapCheck>().Run(player));
            yield break;
        }
        if(System.Array.Exists(System.Environment.GetCommandLineArgs(),x=>x=="-campusQAAudio"))
        {
            yield return StartCoroutine(gameObject.AddComponent<CampusAudioCheck>().Run(player));
            yield break;
        }
        if(passagesOnly)
        {
            yield return StartCoroutine(gameObject.AddComponent<CampusPassageCheck>().Run(player));
            yield break;
        }
        if (surfacesOnly)
        {
            yield return StartCoroutine(gameObject.AddComponent<CampusSurfaceCheck>().Run(player));
            yield break;
        }
        if (animationOnly)
        {
            yield return StartCoroutine(gameObject.AddComponent<CampusAnimationCheck>().Run(player));
            yield break;
        }
        if (charactersOnly)
        {
            var characterFox = FindAnyObjectByType<CampusFox>();
            var characterWolf = FindAnyObjectByType<CampusWolf>();
            var characterDog = FindAnyObjectByType<CampusDog>();
            Check(characterFox != null && characterWolf != null && characterDog != null, "All three characters exist");
            Check(GameObject.Find("Hall display") == null, "Black entrance display is removed");
            if (characterFox != null)
            {
                player.Teleport(new Vector3(0, .05f, 10), 180);
                CampusNoise.Emit(player.transform.position, 9f);
                yield return new WaitForSeconds(.5f);
                Vector3 toPlayer = player.transform.position - characterFox.transform.position;
                toPlayer.y = 0;
                Check(Vector3.Dot(characterFox.transform.forward, toPlayer.normalized) > .7f,
                    "Fox faces player while approaching noise");
                Capture(player.view, "characters-fox-facing-player.png");
            }
            if (characterFox != null) characterFox.gameObject.SetActive(false);
            player.InputEnabled = false;
            if (characterDog != null)
            {
                player.Teleport(new Vector3(2.9f, .05f, -21.7f), 90);
                player.RefreshTarget();
                Capture(player.view, "characters-dog.png");
                Check(player.Target == characterDog, "Dog can be targeted through interaction ray");
                int chalkBefore = player.GetComponent<CampusDistraction>().ThrowsLeft;
                if (player.Target == characterDog) player.Target.Interact(player);
                Check(characterDog.Helped && player.GetComponent<CampusDistraction>().ThrowsLeft == chalkBefore + 1,
                    "Dog gives one spare distraction through E interaction");
            }
            if (characterWolf != null)
            {
                bool alarmHeard = false;
                System.Action<Vector3, float> recordAlarm = (point, radius) =>
                {
                    if (radius >= 50 && Vector3.Distance(point, player.transform.position) < 1f) alarmHeard = true;
                };
                CampusNoise.Emitted += recordAlarm;
                player.Teleport(new Vector3(34, .05f, 12), 180);
                Capture(player.view, "characters-wolf.png");
                yield return new WaitForSeconds(.25f);
                Check(characterWolf.State == CampusWolf.Behavior.PreparingAlert, "Wolf spots player in its corridor");
                yield return new WaitForSeconds(1.5f);
                CampusNoise.Emitted -= recordAlarm;
                Check(alarmHeard && characterWolf.State == CampusWolf.Behavior.Cooldown,
                    "Wolf alerts fox to player's last known position");
            }
            var characterReport = new List<string>(checks);
            foreach (var error in errors) characterReport.Add("RUNTIME ERROR: " + error);
            bool characterPassed = !checks.Exists(x => x.StartsWith("FAIL")) && errors.Count == 0;
            characterReport.Insert(0, characterPassed ? "PASS: Campus character checks" : "FAIL: Campus character checks");
            File.WriteAllLines(Path.Combine(output, "characters-checks.txt"), characterReport);
            Debug.Log("CAMPUS_QA_CHARACTERS_" + (characterPassed ? "PASS" : "FAIL"));
            Application.Quit(characterPassed ? 0 : 1);
            yield break;
        }
        if (entranceOnly)
        {
            var entranceFox = FindAnyObjectByType<CampusFox>();
            if (entranceFox != null) entranceFox.gameObject.SetActive(false);
            player.InputEnabled = false;
            player.Teleport(new Vector3(-3.45f, .05f, -20), 270);
            Capture(player.view, "entrance-spawn.png");
            for (int i = 0; i < 240 && player.transform.position.x > -14.6f; i++)
            { player.Move(Vector2.up, false, .02f); yield return null; }
            Check(player.transform.position.x < -14.2f && player.transform.position.y > 1.65f,
                "Entrance lower flight reaches middle landing");
            player.Teleport(new Vector3(-15.7f, 1.95f, -20), 90);
            Capture(player.view, "entrance-split-stairs.png");
            foreach (float z in new[] { -24f, -16f })
            {
                player.Teleport(new Vector3(-15.45f, 1.95f, z), 90);
                for (int i = 0; i < 135 && player.transform.position.x < -9.25f; i++)
                { player.Move(Vector2.up, false, .02f); yield return null; }
                Check(player.transform.position.x > -9.6f && player.transform.position.y > 3.5f,
                    "Entrance upper flight reaches gallery at z=" + z);
            }
            player.Teleport(new Vector3(-8.8f, 3.85f, -24), 0);
            for (int i = 0; i < 185 && player.transform.position.z < -15.15f; i++)
            { player.Move(Vector2.up, false, .02f); yield return null; }
            Check(player.transform.position.z > -15.5f && player.transform.position.y > 3.5f,
                "Upper gallery connects both stair branches");
            player.transform.rotation = Quaternion.Euler(0, 90, 0);
            for (int i = 0; i < 155 && player.transform.position.x < -1.6f; i++)
            { player.Move(Vector2.up, false, .02f); yield return null; }
            Check(player.transform.position.x > -1.9f && player.transform.position.y > 3.5f,
                "Upper bridge reaches second-floor corridor");
            player.transform.rotation = Quaternion.identity;
            for (int i = 0; i < 45 && player.transform.position.z < -13.4f; i++)
            { player.Move(Vector2.up, false, .02f); yield return null; }
            Check(player.transform.position.z > -13.8f && player.transform.position.y > 3.5f,
                "Second-floor corridor remains passable past the entrance lintel");
            Capture(player.view, "entrance-second-floor.png");
            var entranceReport = new List<string>(checks);
            foreach (var error in errors) entranceReport.Add("RUNTIME ERROR: " + error);
            bool entrancePassed = !checks.Exists(x => x.StartsWith("FAIL")) && errors.Count == 0;
            entranceReport.Insert(0, entrancePassed ? "PASS: Campus entrance checks" : "FAIL: Campus entrance checks");
            File.WriteAllLines(Path.Combine(output, "entrance-checks.txt"), entranceReport);
            Debug.Log("CAMPUS_QA_ENTRANCE_" + (entrancePassed ? "PASS" : "FAIL"));
            Application.Quit(entrancePassed ? 0 : 1);
            yield break;
        }
        if (performanceOnly)
        {
            yield return StartCoroutine(gameObject.AddComponent<CampusPerformanceProbe>().Run(player));
            yield break;
        }
        if (mapOnly)
        {
            var mapFox = FindAnyObjectByType<CampusFox>();
            if (mapFox != null) mapFox.gameObject.SetActive(false);
            var doors = FindObjectsByType<CampusDoor>(FindObjectsSortMode.None);
            var courtyardDoors = new CampusDoor[3];
            foreach (var door in doors)
            {
                if (door.room != "ВО ДВОР") continue;
                var p = door.PassageCenter;
                if (Mathf.Abs(p.x - 17.8f) < .3f && Mathf.Abs(p.z - 6.7f) < .3f) courtyardDoors[0] = door;
                if (Mathf.Abs(p.x - 24f) < .3f && Mathf.Abs(p.z - 10f) < .3f) courtyardDoors[1] = door;
                if (Mathf.Abs(p.x - 24f) < .3f && Mathf.Abs(p.z + 13.7f) < .3f) courtyardDoors[2] = door;
            }
            Check(courtyardDoors[0] != null && courtyardDoors[1] != null && courtyardDoors[2] != null,
                "All three stairwells have doors into the courtyard");
            for (int i = 0; i < courtyardDoors.Length; i++)
                if (courtyardDoors[i] != null) courtyardDoors[i].Interact(player);
            yield return new WaitForSeconds(1.1f);
            player.Teleport(new Vector3(16.4f, .05f, 6.7f), 90);
            for (int i = 0; i < 65; i++) { player.Move(Vector2.up, false, .02f); yield return null; }
            Check(player.transform.position.x > 18.5f && Mathf.Abs(player.transform.position.y) < .3f,
                "West stair door opens onto walkable courtyard");
            Capture(player.view, "map-courtyard.png");
            foreach (float z in new[] { 10f, -13.7f })
            {
                player.Teleport(new Vector3(25.5f, .05f, z), 270);
                for (int i = 0; i < 65; i++) { player.Move(Vector2.up, false, .02f); yield return null; }
                Check(player.transform.position.x < 23.4f && Mathf.Abs(player.transform.position.y) < .3f,
                    "East stair door opens onto walkable courtyard at z=" + z);
            }
            player.Teleport(new Vector3(11.3f, .05f, 10.5f), 90);
            for (int i = 0; i < 105; i++) { player.Move(Vector2.up, false, .02f); yield return null; }
            Check(player.transform.position.x > 15.5f && player.transform.position.y > 1.45f,
                "West stair first flight can be climbed");
            player.Teleport(new Vector3(16.4f, 1.95f, 13.3f), 270);
            for (int i = 0; i < 105; i++) { player.Move(Vector2.up, false, .02f); yield return null; }
            Check(player.transform.position.x < 12f && player.transform.position.y > 3.35f,
                "West stair second flight reaches floor 2");
            foreach (float z in new[] { 12.8f, -11.2f })
            {
                player.Teleport(new Vector3(30.2f, .05f, z), 270);
                for (int i = 0; i < 100; i++) { player.Move(Vector2.up, false, .02f); yield return null; }
                Check(player.transform.position.x < 26f && player.transform.position.y > 1.45f,
                    "East stair first flight can be climbed at z=" + z);
            }
            bool westFourth = Physics.Raycast(new Vector3(0, 13.8f, 10), Vector3.down, 5f);
            bool eastFourth = Physics.Raycast(new Vector3(34, 13.8f, -13), Vector3.down, 5f);
            bool northEastFourth = Physics.Raycast(new Vector3(34, 13.8f, 13), Vector3.down, 5f);
            Check(westFourth && eastFourth && !northEastFourth,
                "Fourth floor exists only in west and south-east sections");
            player.Teleport(new Vector3(0, 11.45f, 12), 0);
            Capture(player.view, "map-fourth-west.png");
            player.Teleport(new Vector3(34, 11.45f, -13), 180);
            Capture(player.view, "map-fourth-east.png");
            player.Teleport(new Vector3(29.4f, .05f, 20), 130);
            Capture(player.view, "map-corner-a.png");
            player.Teleport(new Vector3(29.7f, .05f, 20), 130);
            Capture(player.view, "map-corner-b.png");
            var mapReport = new List<string>(checks);
            foreach (var error in errors) mapReport.Add("RUNTIME ERROR: " + error);
            bool mapPassed = !checks.Exists(x => x.StartsWith("FAIL")) && errors.Count == 0;
            mapReport.Insert(0, mapPassed ? "PASS: Campus map checks" : "FAIL: Campus map checks");
            File.WriteAllLines(Path.Combine(output, "map-checks.txt"), mapReport);
            Debug.Log("CAMPUS_QA_MAP_" + (mapPassed ? "PASS" : "FAIL"));
            Application.Quit(mapPassed ? 0 : 1);
            yield break;
        }
        bool doorOnly = System.Array.Exists(System.Environment.GetCommandLineArgs(), x => x == "-campusQADoor");
        if (doorOnly)
        {
            var hunter = FindAnyObjectByType<CampusFox>();
            var doors = FindObjectsByType<CampusDoor>(FindObjectsSortMode.None);
            var officeDoor = System.Array.Find(doors, door => door.room == "104");
            Check(hunter != null && officeDoor != null, "Fox and office door exist");
            if (hunter != null && officeDoor != null)
            {
                player.Teleport(new Vector3(3.6f, .05f, 0), 90);
                var movement = hunter.GetComponent<CharacterController>();
                movement.enabled = false;
                hunter.transform.SetPositionAndRotation(new Vector3(1f, .02f, 0), Quaternion.Euler(0, 90, 0));
                movement.enabled = true;
                Physics.SyncTransforms();
                CampusNoise.Emit(player.transform.position, 9f);
                yield return new WaitForSeconds(1f);
                Check(hunter.State == CampusFox.Behavior.DoorWait && !officeDoor.IsOpen,
                    "Closed door stops fox during opening delay");
                yield return new WaitForSeconds(3.1f);
                Check(officeDoor.IsOpen, "Fox opens door after delay");
            }
            var doorReport = new List<string>(checks);
            foreach (var error in errors) doorReport.Add("RUNTIME ERROR: " + error);
            bool doorPassed = !checks.Exists(x => x.StartsWith("FAIL")) && errors.Count == 0;
            doorReport.Insert(0, doorPassed ? "PASS: Campus door checks" : "FAIL: Campus door checks");
            File.WriteAllLines(Path.Combine(output, "door-checks.txt"), doorReport);
            Debug.Log("CAMPUS_QA_DOOR_" + (doorPassed ? "PASS" : "FAIL"));
            Application.Quit(doorPassed ? 0 : 1);
            yield break;
        }
        if (foxRouteOnly)
        {
            var hunter = FindAnyObjectByType<CampusFox>();
            var movement = hunter != null ? hunter.GetComponent<CharacterController>() : null;
            Check(hunter != null && hunter.enabled && movement != null, "Fox is ready for route test");
            if (movement != null)
            {
                movement.enabled = false;
                hunter.transform.SetPositionAndRotation(new Vector3(16, .02f, 20), Quaternion.Euler(0, 90, 0));
                movement.enabled = true;
                player.Teleport(new Vector3(34, .05f, 10), 180);
                Physics.SyncTransforms();
                CampusNoise.Emit(player.transform.position, 100f);
                Check(Vector3.Distance(hunter.LastHeardPosition, player.transform.position) < .1f,
                    "Fox hears player in east wing");
                yield return new WaitForSeconds(18f);
                Check(hunter.transform.position.x > 33f && hunter.transform.position.z < 12f,
                    "Fox rounds U corner and reaches east corridor");
            }
            var routeReport = new List<string>(checks);
            foreach (var error in errors) routeReport.Add("RUNTIME ERROR: " + error);
            bool routePassed = !checks.Exists(x => x.StartsWith("FAIL")) && errors.Count == 0;
            routeReport.Insert(0, routePassed ? "PASS: Campus fox route checks" : "FAIL: Campus fox route checks");
            File.WriteAllLines(Path.Combine(output, "fox-route-checks.txt"), routeReport);
            Debug.Log("CAMPUS_QA_FOX_ROUTE_" + (routePassed ? "PASS" : "FAIL"));
            Application.Quit(routePassed ? 0 : 1);
            yield break;
        }
        if (foxSouthOnly)
        {
            var hunter = FindAnyObjectByType<CampusFox>();
            var movement = hunter != null ? hunter.GetComponent<CharacterController>() : null;
            Check(hunter != null && hunter.enabled && movement != null, "Fox is ready for south route test");
            if (movement != null)
            {
                movement.enabled = false;
                hunter.transform.SetPositionAndRotation(new Vector3(34, .02f, -18), Quaternion.Euler(0, 270, 0));
                movement.enabled = true;
                player.Teleport(new Vector3(0, .05f, -18));
                Physics.SyncTransforms();
                CampusNoise.Emit(player.transform.position, 100f);
                Check(Vector3.Distance(hunter.LastHeardPosition, player.transform.position) < .1f,
                    "Fox hears player in entrance hall");
                yield return new WaitForSeconds(20f);
                Check(hunter.transform.position.x < 6.6f && Mathf.Abs(hunter.transform.position.z + 18f) < 2f,
                    "Fox crosses southern connector into entrance hall");
            }
            var southReport = new List<string>(checks);
            foreach (var error in errors) southReport.Add("RUNTIME ERROR: " + error);
            bool southPassed = !checks.Exists(x => x.StartsWith("FAIL")) && errors.Count == 0;
            southReport.Insert(0, southPassed ? "PASS: Campus fox south checks" : "FAIL: Campus fox south checks");
            File.WriteAllLines(Path.Combine(output, "fox-south-checks.txt"), southReport);
            Debug.Log("CAMPUS_QA_FOX_SOUTH_" + (southPassed ? "PASS" : "FAIL"));
            Application.Quit(southPassed ? 0 : 1);
            yield break;
        }
        if (catchOnly)
        {
            var hunter = FindAnyObjectByType<CampusFox>();
            Check(hunter != null && hunter.enabled, "Fox is active for catch test");
            if (hunter != null)
            {
                player.Teleport(hunter.transform.position + hunter.transform.forward * .6f + Vector3.up * .05f, 180);
                Physics.SyncTransforms();
                yield return new WaitForSeconds(.35f);
                Check(session.Failed, "Fox catches nearby player and ends run");
            }
            var catchReport = new List<string>(checks);
            foreach (var error in errors) catchReport.Add("RUNTIME ERROR: " + error);
            bool catchPassed = !checks.Exists(x => x.StartsWith("FAIL")) && errors.Count == 0;
            catchReport.Insert(0, catchPassed ? "PASS: Campus catch checks" : "FAIL: Campus catch checks");
            File.WriteAllLines(Path.Combine(output, "catch-checks.txt"), catchReport);
            Debug.Log("CAMPUS_QA_CATCH_" + (catchPassed ? "PASS" : "FAIL"));
            Application.Quit(catchPassed ? 0 : 1);
            yield break;
        }
        Check(player.GetComponent<CampusRifle>() == null, "Rifle is absent from stealth scene");
        int southRooms = 0, northRooms = 0;
        foreach (var door in FindObjectsByType<CampusDoor>(FindObjectsSortMode.None))
        {
            Vector3 passage = door.PassageCenter;
            if (Mathf.Abs(passage.y) < .4f && passage.x > 7 && passage.x < 32 && Mathf.Abs(passage.z + 20.4f) < .4f) southRooms++;
            if (Mathf.Abs(passage.y) < .4f && passage.x > 0 && passage.x < 22 && Mathf.Abs(passage.z - 22.4f) < .4f) northRooms++;
        }
        Check(southRooms == 4 && northRooms == 4, "Southern and northern galleries have four new room doors each");
        var distraction = player.GetComponent<CampusDistraction>();
        Check(distraction != null && distraction.ThrowsLeft == 3, "Player starts with three distractions");
        var fox = FindAnyObjectByType<CampusFox>();
        Check(FindObjectsByType<CampusFox>(FindObjectsSortMode.None).Length == 1, "One fox pursuer exists in campus");
        var wolf = FindAnyObjectByType<CampusWolf>();
        var dog = FindAnyObjectByType<CampusDog>();
        Check(wolf != null && wolf.GetComponent<CapsuleCollider>() != null, "Wolf guard exists in east wing");
        Check(dog != null && dog.GetComponent<CapsuleCollider>() != null, "Dog helper exists in entrance hall");
        if (fox != null)
        {
            var face = fox.GetComponentInChildren<SkinnedMeshRenderer>();
            Check(face != null && face.sharedMaterial != null && face.sharedMaterial.mainTexture != null &&
                face.sharedMaterial.GetTexture("_BumpMap") != null,
                "New fox model has albedo and normal textures");
            Check(fox.GetComponent<CharacterController>() != null, "Fox has movement collider");
            Vector3 noise = fox.transform.position + new Vector3(0, 0, 2);
            CampusNoise.Emit(noise, 9f);
            yield return null;
            Check(fox.State == CampusFox.Behavior.Investigate && Vector3.Distance(fox.LastHeardPosition, noise) < .1f,
                "Fox investigates nearby noise");
            float distanceToNoise = Vector3.Distance(fox.transform.position, noise);
            yield return new WaitForSeconds(.4f);
            Check(Vector3.Distance(fox.transform.position, noise) < distanceToNoise - .2f,
                "Fox walks toward the noise");
            fox.enabled = false;
            player.Teleport(fox.transform.position + new Vector3(0, .05f, -5), 0);
            player.view.transform.LookAt(fox.transform.position + Vector3.up * 1.5f);
            Capture(player.view, "04-fox-encounter.png");
            fox.gameObject.SetActive(false);
            player.Teleport(new Vector3(0, .05f, -22f));
        }
        player.Teleport(new Vector3(0, .05f, -19.5f), 180);
        Capture(player.view, "00-hall.png");
        player.Teleport(new Vector3(0, .05f, -22f));
        if (distraction != null)
        {
            bool landingHeard = false;
            System.Action<Vector3, float> recordLanding = (point, radius) =>
            {
                if (radius >= 10f) landingHeard = true;
            };
            CampusNoise.Emitted += recordLanding;
            player.InputEnabled = true;
            int beforeThrow = distraction.ThrowsLeft;
            bool thrown = distraction.Throw();
            player.InputEnabled = false;
            Check(thrown && distraction.ThrowsLeft == beforeThrow - 1 &&
                FindAnyObjectByType<CampusThrownDistraction>() != null, "Thrown object consumes one distraction");
            yield return new WaitForSeconds(1.2f);
            CampusNoise.Emitted -= recordLanding;
            Check(landingHeard, "Thrown object emits noise on impact");
        }
        player.SetCrouched(true);
        Check(player.IsCrouching, "Player can crouch");
        player.SetCrouched(false);
        Check(!player.IsCrouching, "Player can stand again");
        for (int i = 0; i < 8; i++) { player.Move(Vector2.zero, false, .02f); yield return null; }
        Capture(player.view, "01-corridor.png");
        Check(player.transform.position.y > -.05f && player.transform.position.y < .2f, "Player rests on floor");

        Vector3 before = player.transform.position;
        for (int i = 0; i < 50; i++) { player.Move(Vector2.up, false, .02f); yield return null; }
        Check(player.transform.position.z > before.z + 2, "Forward movement covers expected distance");
        player.Teleport(new Vector3(0, .05f, -24.9f), 180);
        for (int i = 0; i < 50; i++) { player.Move(Vector2.up, true, .02f); yield return null; }
        Check(player.transform.position.z > -25.75f, "Entrance hall south wall blocks movement");

        bool original = player.flashlight.enabled;
        player.ToggleFlashlight(); Check(player.flashlight.enabled != original, "Flashlight switches off");
        player.ToggleFlashlight(); Check(player.flashlight.enabled == original, "Flashlight switches on");

        player.Teleport(new Vector3(10.05f, .05f, -18.25f), 180);
        Physics.SyncTransforms(); player.RefreshTarget();
        var room111 = player.Target as CampusDoor;
        Check(room111 != null && room111.room == "111", "Room 111 door can be targeted from south corridor");
        if (room111 != null)
        {
            room111.Interact(player);
            yield return new WaitForSeconds(1.2f);
            Check(room111.IsOpen, "Room 111 door opens");
            for (int i = 0; i < 90 && player.transform.position.z > -22.2f; i++)
            { player.Move(Vector2.up, false, .02f); yield return null; }
            Check(player.transform.position.z < -21.8f, "Player enters room 111 through doorway");
        }

        player.Teleport(new Vector3(.65f, .05f, 20.2f), 0);
        Physics.SyncTransforms(); player.RefreshTarget();
        var room115 = player.Target as CampusDoor;
        Check(room115 != null && room115.room == "115", "Room 115 door can be targeted from north gallery");
        if (room115 != null)
        {
            room115.Interact(player);
            yield return new WaitForSeconds(1.2f);
            Check(room115.IsOpen, "Room 115 door opens");
            for (int i = 0; i < 90 && player.transform.position.z < 24.2f; i++)
            { player.Move(Vector2.up, false, .02f); yield return null; }
            Check(player.transform.position.z > 23.8f, "Player enters room 115 through doorway");
        }

        player.Teleport(new Vector3(34, .05f, -19.8f), 180);
        Physics.SyncTransforms(); player.RefreshTarget();
        var exit = player.Target as CampusDoor;
        Check(exit != null && exit.exitDoor, "Exit can be targeted by interaction ray");
        if (exit != null)
        {
            exit.Interact(player);
            Check(!exit.IsOpen, "Exit remains locked without key");
        }

        player.Teleport(new Vector3(1, .05f, 0), 90);
        Physics.SyncTransforms(); player.RefreshTarget();
        var office = player.Target as CampusDoor;
        Check(office != null && office.room == "104", "Room 104 can be targeted from corridor");
        if (office != null)
        {
            for (int i = 0; i < 50; i++) { player.Move(Vector2.up, false, .02f); yield return null; }
            Check(player.transform.position.x < 2.2f, "Closed door blocks player");
            office.Interact(player);
            yield return new WaitForSeconds(1.2f);
            for (int i = 0; i < 45; i++) { player.Move(Vector2.up, false, .02f); yield return null; }
            Check(player.transform.position.x > 2.8f, "Open door permits passage");
            Capture(player.view, "02-office.png");
        }

        player.Teleport(new Vector3(3.25f, .05f, .05f), 90);
        var key = FindAnyObjectByType<CampusKey>();
        Check(key != null, "Exit key exists");
        if (key != null)
        {
            player.view.transform.LookAt(key.transform.position);
            Physics.SyncTransforms(); player.RefreshTarget();
            if (Physics.Raycast(player.view.transform.position, player.view.transform.forward, out RaycastHit keyHit, 2.7f))
                Debug.Log("KEY_RAY: " + keyHit.collider.name + " at " + keyHit.point + " from " + player.view.transform.position);
            else Debug.Log("KEY_RAY: no hit from " + player.view.transform.position + " toward " + key.transform.position);
            Capture(player.view, "03-key.png");
            Check(player.Target == key, "Key can be targeted above desk");
            if (player.Target == key) player.Target.Interact(player);
            Check(session.HasKey && !key.gameObject.activeSelf, "Key pickup updates inventory and removes object");
        }
        if (office != null)
        {
            player.Teleport(new Vector3(1, .05f, 0), 90);
            bool slamHeard = false;
            System.Action<Vector3, float> recordSlam = (point, radius) =>
            {
                if (Vector3.Distance(point, player.transform.position) < .1f && radius >= 7f) slamHeard = true;
            };
            CampusNoise.Emitted += recordSlam;
            office.Interact(player);
            CampusNoise.Emitted -= recordSlam;
            Check(slamHeard, "Closing door emits a loud noise");
            yield return new WaitForSeconds(1.2f);
            Check(!office.IsOpen, "Door closes again");
        }
        player.Teleport(new Vector3(0, .05f, 0), 0);
        for (int i = 0; i < 160 && player.transform.position.z < 12.2f; i++)
        { player.Move(Vector2.up, true, .02f); yield return null; }
        Physics.SyncTransforms(); player.RefreshTarget();
        var northDoor = player.Target as CampusDoor;
        Check(northDoor != null && northDoor.room == "СЕВЕРНЫЙ ПЕРЕХОД",
            "North passage can be targeted from west corridor");
        if (northDoor != null)
        {
            northDoor.Interact(player);
            yield return new WaitForSeconds(1.2f);
            Check(northDoor.IsOpen, "North passage opens before gallery crossing");
        }
        for (int i = 0; i < 280 && player.transform.position.z < 19.8f; i++)
        { player.Move(Vector2.up, true, .02f); yield return null; }
        Check(player.transform.position.z > 19.5f && Mathf.Abs(player.transform.position.x) < 1f,
            "West corridor connects to north gallery");
        player.transform.rotation = Quaternion.Euler(0, 90, 0);
        Capture(player.view, "05-north-gallery.png");
        for (int i = 0; i < 220 && player.transform.position.x < 17f; i++)
        { player.Move(Vector2.up, true, .02f); yield return null; }
        Check(player.transform.position.x > 16.5f && Mathf.Abs(player.transform.position.z - 20f) < 1.2f,
            "North gallery is walkable across courtyard");
        player.transform.rotation = Quaternion.Euler(0, 180, 0);
        Capture(player.view, "06-courtyard.png");
        player.transform.rotation = Quaternion.Euler(0, 90, 0);
        for (int i = 0; i < 220 && player.transform.position.x < 33.8f; i++)
        { player.Move(Vector2.up, true, .02f); yield return null; }
        Check(player.transform.position.x > 33.4f && Mathf.Abs(player.transform.position.z - 20f) < 1.2f,
            "North gallery reaches east corridor");
        player.transform.rotation = Quaternion.Euler(0, 180, 0);
        Capture(player.view, "07-east-corridor.png");
        for (int i = 0; i < 470 && player.transform.position.z > -16.4f; i++)
        { player.Move(Vector2.up, true, .02f); yield return null; }
        Check(player.transform.position.z < -16.1f && Mathf.Abs(player.transform.position.x - 34f) < 1.2f,
            "East corridor reaches southern connector");
        player.transform.rotation = Quaternion.Euler(0, 270, 0);
        Capture(player.view, "08-south-corridor.png");
        for (int i = 0; i < 430 && player.transform.position.x > .3f; i++)
        { player.Move(Vector2.up, true, .02f); yield return null; }
        Check(player.transform.position.x < .8f && Mathf.Abs(player.transform.position.z + 16.4f) < 1.2f,
            "Southern connector leads from east wing to entrance hall");
        player.transform.rotation = Quaternion.Euler(0, 90, 0);
        for (int i = 0; i < 430 && player.transform.position.x < 33.8f; i++)
        { player.Move(Vector2.up, true, .02f); yield return null; }
        Check(player.transform.position.x > 33.4f && Mathf.Abs(player.transform.position.z + 16.4f) < 1.2f,
            "Southern connector returns to east wing");
        player.transform.rotation = Quaternion.Euler(0, 180, 0);
        for (int i = 0; i < 70 && player.transform.position.z > -19.8f; i++)
        { player.Move(Vector2.up, true, .02f); yield return null; }
        Check(player.transform.position.z < -19.4f && Mathf.Abs(player.transform.position.x - 34f) < 1.2f,
            "East exit is reached from full corridor loop without teleporting");
        Physics.SyncTransforms(); player.RefreshTarget();
        Check(exit != null && player.Target == exit, "Exit is reachable by interaction ray after U route");
        if (exit != null)
        {
            exit.Interact(player); yield return new WaitForSeconds(1.2f);
            Check(exit.IsOpen, "Key unlocks exit door");
            for (int i = 0; i < 180 && player.transform.position.z > -33.5f; i++)
            { player.Move(Vector2.up, true, .02f); yield return null; }
            Check(player.transform.position.z < -33f && player.transform.position.y > -.5f &&
                player.transform.position.y < 1.5f && !session.Finished,
                "Player reaches exterior beyond east exit before final goal");
            player.transform.rotation = Quaternion.Euler(0, 180, 0);
            Capture(player.view, "09-exterior.png");
            for (int i = 0; i < 100 && player.transform.position.z > -38.7f; i++)
            { player.Move(Vector2.up, true, .02f); yield return null; }
            Check(session.Finished && !session.Failed && player.transform.position.z < -38.5f,
                "Walking across exterior completes prototype");
        }
        var report = new List<string>(checks);
        foreach (var error in errors) report.Add("RUNTIME ERROR: " + error);
        bool passed = !checks.Exists(x => x.StartsWith("FAIL")) && errors.Count == 0;
        report.Insert(0, passed ? "PASS: Campus runtime checks" : "FAIL: Campus runtime checks");
        File.WriteAllLines(Path.Combine(output, "runtime-checks.txt"), report);
        Debug.Log("CAMPUS_QA_" + (passed ? "PASS" : "FAIL"));
        Application.Quit(passed ? 0 : 1);
    }

    void Check(bool condition, string description) { checks.Add((condition ? "PASS: " : "FAIL: ") + description); }

    void Capture(Camera camera, string filename)
    {
        var target = new RenderTexture(1280, 720, 24);
        var previous = camera.targetTexture;
        var active = RenderTexture.active;
        camera.targetTexture = target; camera.Render(); RenderTexture.active = target;
        var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); image.Apply();
        File.WriteAllBytes(Path.Combine(output, filename), image.EncodeToPNG());
        camera.targetTexture = previous; RenderTexture.active = active;
        target.Release(); Destroy(target); Destroy(image);
    }
}
