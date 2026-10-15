using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

// Opt-in comparison of the same cameras and synchronized offscreen rendering costs.
public sealed class CampusSurfaceCheck : MonoBehaviour
{
    readonly List<string> errors = new List<string>();
    void OnEnable() { Application.logMessageReceived += Record; }
    void OnDisable() { Application.logMessageReceived -= Record; }
    void Record(string message, string trace, LogType type)
    { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) errors.Add(message); }

    public IEnumerator Run(FirstPersonExplorer player)
    {
        bool before = Array.Exists(Environment.GetCommandLineArgs(), x => x == "-campusQASurfacesBefore");
        string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../../..", "QA", "Surfaces", before ? "Before" : "After"));
        Directory.CreateDirectory(folder);
        var fox = FindAnyObjectByType<CampusFox>();
        var wolf = FindAnyObjectByType<CampusWolf>();
        if (fox != null) fox.enabled = false;
        if (wolf != null) wolf.enabled = false;
        player.InputEnabled = false;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        player.flashlight.enabled = true;

        string[] names = { "spawn", "split-stairs", "corridor", "floor-close", "vestibule" };
        Vector3[] points = { new Vector3(-3.45f,.05f,-20), new Vector3(-15.7f,1.95f,-20),
            new Vector3(0,.05f,-9), new Vector3(0,.05f,-11), new Vector3(-4.5f,.05f,-24) };
        float[] yaws = { 270, 90, 0, 0, 30 };
        float[] pitches = { 0, 0, 7, 48, 0 };
        var report = new List<string> { "Surface comparison: " + (before ? "Before" : "After"),
            "Screen: " + Screen.width + "x" + Screen.height + "; offscreen render: 1920x1080; VSync off; uncapped",
            "NOTE: Explicit camera rendering with a 1-pixel GPU readback fence. Includes synchronization overhead; not gameplay FPS." };
        var csv = new List<string> { "camera,median_ms,p95_ms,p99_ms,render_rate" };
        var benchmark = new RenderTexture(1920,1080,24);
        var fencePixel = new Texture2D(1,1,TextureFormat.RGB24,false);
        var oldTarget = player.view.targetTexture;
        bool oldEnabled = player.view.enabled;
        // Avoid automatic rendering in addition to the explicit timed camera.Render call.
        player.view.enabled = false;
        player.view.targetTexture = benchmark;
        for (int place = 0; place < names.Length; place++)
        {
            player.Teleport(points[place], yaws[place]);
            player.view.transform.localRotation = Quaternion.Euler(pitches[place], 0, 0);
            double warmUntil = Time.realtimeSinceStartupAsDouble + 2;
            while (Time.realtimeSinceStartupAsDouble < warmUntil)
            { RenderAndSynchronize(player.view, benchmark, fencePixel); yield return null; }
            var samples = new List<float>();
            double until = Time.realtimeSinceStartupAsDouble + 3;
            while (Time.realtimeSinceStartupAsDouble < until)
            {
                long start = System.Diagnostics.Stopwatch.GetTimestamp();
                RenderAndSynchronize(player.view, benchmark, fencePixel);
                samples.Add((float)((System.Diagnostics.Stopwatch.GetTimestamp()-start)*1000.0/System.Diagnostics.Stopwatch.Frequency));
                yield return null;
            }
            samples.Sort();
            float median = Percentile(samples, .5f), p95 = Percentile(samples, .95f), p99 = Percentile(samples, .99f);
            string row = names[place] + "," + F(median) + "," + F(p95) + "," + F(p99) + "," + F(1000/median);
            csv.Add(row); report.Add("TIMING: " + row);
            Capture(player.view, Path.Combine(folder, names[place]+".png"));
        }
        player.view.targetTexture = oldTarget;
        player.view.enabled = oldEnabled;
        benchmark.Release(); Destroy(benchmark); Destroy(fencePixel);
        bool passed = errors.Count == 0;
        if (!before)
        {
            var floor = GameObject.Find("Corridor floor").GetComponent<Renderer>();
            bool maps = floor.sharedMaterial.mainTexture != null && floor.sharedMaterial.mainTexture.width >= 2048 &&
                floor.sharedMaterial.GetTexture("_BumpMap") != null && floor.sharedMaterial.GetTexture("_MetallicGlossMap") != null;
            report.Add((maps ? "PASS: " : "FAIL: ") + "Corridor has 2K albedo, normal and smoothness maps");
            bool lighting = LightmapSettings.lightmaps.Length > 0 ||
                (floor.lightProbeUsage == UnityEngine.Rendering.LightProbeUsage.Off && player.proximityLight != null &&
                    player.proximityLight.enabled && player.proximityLight.range < 3 && RenderSettings.ambientLight.maxColorComponent < .005f);
            report.Add((lighting ? "PASS: " : "FAIL: ") + "Entrance has baked lighting or local night visibility");
            report.Add("INFO: Metre-scale floor UVs are verified in the editor before static batching; see the upgrade log.");
            passed &= maps && lighting;
        }
        foreach (string error in errors) report.Add("RUNTIME ERROR: " + error);
        report.Insert(0, passed ? "PASS: Surface checks" : "FAIL: Surface checks");
        File.WriteAllLines(Path.Combine(folder,"checks.txt"), report);
        File.WriteAllLines(Path.Combine(folder,"timings.csv"), csv);
        Debug.Log("CAMPUS_QA_SURFACES_"+(passed ? "PASS" : "FAIL"));
        Application.Quit(passed ? 0 : 1);
    }

    static float Percentile(List<float> samples, float fraction) => samples[Mathf.Min(samples.Count-1, Mathf.FloorToInt(samples.Count*fraction))];
    static string F(float value) => value.ToString("F3", CultureInfo.InvariantCulture);
    static void RenderAndSynchronize(Camera camera, RenderTexture target, Texture2D pixel)
    {
        camera.Render();
        var active = RenderTexture.active; RenderTexture.active = target;
        pixel.ReadPixels(new Rect(0,0,1,1),0,0,false);
        RenderTexture.active = active;
    }
    static void Capture(Camera camera, string path)
    {
        var target = new RenderTexture(1920,1080,24);
        var previous = camera.targetTexture; var active = RenderTexture.active;
        camera.targetTexture = target; camera.Render(); RenderTexture.active = target;
        var texture = new Texture2D(1920,1080,TextureFormat.RGB24,false);
        texture.ReadPixels(new Rect(0,0,1920,1080),0,0); texture.Apply();
        File.WriteAllBytes(path,texture.EncodeToPNG());
        camera.targetTexture = previous; RenderTexture.active = active;
        target.Release(); Destroy(target); Destroy(texture);
    }
}
