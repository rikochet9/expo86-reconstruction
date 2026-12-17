using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

internal sealed class ExpoMovingShadowCasters
{
    readonly HashSet<Renderer> renderers = new();
    readonly Dictionary<Renderer, ShadowCastingMode> originalModes = new();
    readonly Scene scene;
    bool suppressed;

    internal ExpoMovingShadowCasters(Scene scene)
    {
        this.scene = scene;

        // Use motion targets, since service roots can also own fixed guideways and platforms.
        foreach (var train in InScene<MonorailCar>())
        {
            foreach (var coach in train.coaches)
                Add(coach.body);
            foreach (var connection in train.connections)
            {
                Add(connection.passage);
                Add(connection.leftWall);
                Add(connection.rightWall);
            }
        }
        foreach (var train in InScene<SkyTrainService>())
            Add(train.cars);
        foreach (var line in InScene<SkyrideLine>())
            Add(line.cabins);
        foreach (var shuttle in InScene<HSSTShuttle>())
            Add(shuttle.MovingShadowRoot);
        foreach (var fleet in InScene<ExpoFerryFleet>())
            Add(fleet.MovingShadowRoots);
        foreach (var coaster in InScene<ScreamMachineDemo>())
            Add(coaster.MovingShadowRoots);
        foreach (var tower in InScene<SpaceTowerMotion>())
            Add(tower.MovingShadowRoots);
        foreach (var starship in InScene<StarshipMotion>())
            Add(starship.MovingShadowRoot);
        foreach (var log in InScene<CaribooLogChuteMotion>())
            Add(log.transform);
        foreach (var cube in InScene<CNCubeRamp>())
            Add(cube.MovingShadowRoot);
        foreach (var watch in InScene<PavilionWatch>())
        {
            Add(watch.hour);
            Add(watch.minute);
            Add(watch.second);
        }
        foreach (var flag in InScene<PlazaFlagWind>())
            renderers.Add(flag.GetComponent<MeshRenderer>());
    }

    IEnumerable<T> InScene<T>() where T : Component
    {
        foreach (var source in Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (source.gameObject.scene == scene)
                yield return source;
    }

    void Add(IEnumerable<Transform> roots)
    {
        if (roots == null) return;
        foreach (var root in roots)
            Add(root);
    }

    void Add(Transform root)
    {
        if (!root || root.gameObject.scene != scene) return;
        foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
            renderers.Add(renderer);
    }

    internal void SetSuppressed(bool value)
    {
        if (suppressed == value) return;
        suppressed = value;
        if (value)
        {
            foreach (var renderer in renderers)
            {
                if (!renderer || renderer.shadowCastingMode == ShadowCastingMode.Off) continue;
                originalModes.Add(renderer, renderer.shadowCastingMode);
                renderer.shadowCastingMode = ShadowCastingMode.Off;
            }
            return;
        }

        foreach (var original in originalModes)
            if (original.Key)
                original.Key.shadowCastingMode = original.Value;
        originalModes.Clear();
    }
}
