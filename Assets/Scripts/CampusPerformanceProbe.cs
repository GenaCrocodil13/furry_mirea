using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Invoked only by the -campusQAPerformance branch of CampusSmokeCheck.
public sealed class CampusPerformanceProbe : MonoBehaviour
{
    public IEnumerator Run(FirstPersonExplorer player)
    {
        var lines = new List<string>
        {
            "Campus rendering inventory",
            "NOTE: Counts describe scene complexity, not gameplay FPS.",
            "NOTE: The fox is disabled during this inventory."
        };

        var fox = FindAnyObjectByType<CampusFox>();
        if (fox != null) fox.gameObject.SetActive(false);
        player.InputEnabled = false;

        var renderers = FindObjectsByType<Renderer>();
        var lights = FindObjectsByType<Light>();
        int activeRenderers = 0, shadowCasters = 0, activeLights = 0, shadowLights = 0;
        foreach (var renderer in renderers)
            if (renderer.enabled && renderer.gameObject.activeInHierarchy)
            {
                activeRenderers++;
                if (renderer.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off) shadowCasters++;
            }
        foreach (var light in lights)
            if (light.enabled && light.gameObject.activeInHierarchy)
            {
                activeLights++;
                if (light.shadows != LightShadows.None) shadowLights++;
            }
        lines.Add("Resolution: " + Screen.width + "x" + Screen.height +
            "; active renderers: " + activeRenderers + "; shadow casters: " + shadowCasters +
            "; enabled lights: " + activeLights + "; shadowed lights: " + shadowLights);

        string[] names = { "West corridor", "Courtyard", "Second-floor corridor" };
        Vector3[] positions =
        {
            new Vector3(0, .05f, 0),
            new Vector3(20, .05f, 0),
            new Vector3(0, 3.85f, 9)
        };
        float[] yaws = { 0, 0, 0 };

        for (int place = 0; place < names.Length; place++)
        {
            player.Teleport(positions[place], yaws[place]);
            yield return null;

            var planes = GeometryUtility.CalculateFrustumPlanes(player.view);
            int inFrustum = 0;
            foreach (var renderer in renderers)
                if (renderer.enabled && renderer.gameObject.activeInHierarchy &&
                    GeometryUtility.TestPlanesAABB(planes, renderer.bounds)) inFrustum++;

            lines.Add(names[place] + ": in-frustum renderers " + inFrustum);
        }

        string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../..", "QA"));
        Directory.CreateDirectory(output);
        File.WriteAllLines(Path.Combine(output, "performance-checks.txt"), lines);
        Debug.Log("CAMPUS_QA_PERFORMANCE_PASS");
        Application.Quit(0);
    }
}
