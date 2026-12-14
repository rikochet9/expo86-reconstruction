using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ExpoShuttleAuthor
{
    const string PrefabPath = "Assets/Data/ExpoShuttle.prefab";

    public static void Build() => TransportPrefabAuthor.InTemporaryScene(BuildPrefab);

    static void BuildPrefab(Scene temporary)
    {
        SkyTrainService.Track track;
        var source = EditorSceneManager.OpenPreviewScene(TransportPrefabAuthor.TrackScenePath);
        try
        {
            track = ReadTrack(source);
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(source);
        }

        var root = TransportPrefabAuthor.CreateObject(temporary, "Expo Shuttle");
        var train = root.AddComponent<SkyTrainService>();
        train.stadiumShuttle = true;
        train.startsEast = false;
        train.west = track;
        train.cruise = 9;
        train.cars = new[] { SkyTrainCars.Build(root.transform) };
        train.Preview();
        TransportPrefabAuthor.Save(root, PrefabPath);
    }

    static SkyTrainService.Track ReadTrack(Scene source)
    {
        var rails = TransportPrefabAuthor.FindTrackObject<MeshFilter>(source,
            "SkyTrain running rails and reaction plates - inferred");
        var platform = TransportPrefabAuthor.FindTrackObject<BoxCollider>(source,
            "Stadium station - Expo shuttle platform");
        // Read the authored box without relying on collider bounds in a preview scene.
        var frame = platform.transform;
        var center = frame.TransformPoint(platform.center);
        float top = center.y + .5f * (
            Mathf.Abs(frame.TransformVector(Vector3.right * platform.size.x).y) +
            Mathf.Abs(frame.TransformVector(Vector3.up * platform.size.y).y) +
            Mathf.Abs(frame.TransformVector(Vector3.forward * platform.size.z).y));
        var vertices = rails.sharedMesh.vertices;
        if (vertices.Length != 54296) throw new System.InvalidOperationException("Review changed SkyTrain rail geometry.");

        // The shuttle reaction plate starts at vertex 52608. Each segment has four quads.
        // Samples 55 onward cover the aerial-registered boarding area while retaining the prior sample count.
        var track = new SkyTrainService.Track { points = new Vector3[40], metres = new float[40] };
        float nearest = float.PositiveInfinity;
        for (int i = 0; i < track.points.Length; i++)
        {
            int j = 52612 + (55 + i) * 16;
            var point = rails.transform.TransformPoint((vertices[j] + vertices[j + 1]) * .5f);
            point.y = top;
            track.points[i] = point;
            if (i == 0) continue;
            var previous = track.points[i - 1];
            var segment = point - previous;
            track.metres[i] = track.metres[i - 1] + segment.magnitude;
            float t = Mathf.Clamp01(Vector3.Dot(center - previous, segment) / segment.sqrMagnitude);
            float distance = (center - (previous + segment * t)).sqrMagnitude;
            if (distance >= nearest) continue;
            nearest = distance;
            track.stadium = track.metres[i - 1] + segment.magnitude * t;
        }

        return track;
    }
}
