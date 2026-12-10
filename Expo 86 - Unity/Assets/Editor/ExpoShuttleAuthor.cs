using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ExpoShuttleAuthor
{
    const string ScenePath = "Assets/Scenes/EasternWaterfront.unity";
    const string PrefabPath = "Assets/Data/ExpoShuttle.prefab";

    public static void Build()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        var rails = GameObject.Find("SkyTrain running rails and reaction plates - inferred").GetComponent<MeshFilter>();
        var platform = GameObject.Find("Stadium station - Expo shuttle platform").GetComponent<Collider>().bounds;
        var vertices = rails.sharedMesh.vertices;
        if (vertices.Length != 54296) throw new System.InvalidOperationException("Review changed SkyTrain rail geometry.");

        // The shuttle reaction plate starts at vertex 52608. Each segment has four quads.
        var track = new SkyTrainService.Track { points = new Vector3[40], metres = new float[40] };
        float nearest = float.PositiveInfinity;
        for (int i = 0; i < track.points.Length; i++)
        {
            int j = 52612 + i * 16;
            var point = rails.transform.TransformPoint((vertices[j] + vertices[j + 1]) * .5f);
            point.y = platform.max.y;
            track.points[i] = point;
            if (i == 0) continue;
            var previous = track.points[i - 1];
            var segment = point - previous;
            track.metres[i] = track.metres[i - 1] + segment.magnitude;
            float t = Mathf.Clamp01(Vector3.Dot(platform.center - previous, segment) / segment.sqrMagnitude);
            float distance = (platform.center - (previous + segment * t)).sqrMagnitude;
            if (distance >= nearest) continue;
            nearest = distance;
            track.stadium = track.metres[i - 1] + segment.magnitude * t;
        }

        var existing = GameObject.Find("Expo Shuttle");
        var root = new GameObject("Expo Shuttle");
        var train = root.AddComponent<SkyTrainService>();
        train.stadiumShuttle = true;
        train.startsEast = false;
        train.west = track;
        train.cruise = 9;
        train.cars = new[] { SkyTrainCars.Build(root.transform) };
        train.Preview();
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);
        if (!existing) PrefabUtility.InstantiatePrefab(prefab, scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new System.InvalidOperationException("Shuttle scene save failed.");
    }
}
