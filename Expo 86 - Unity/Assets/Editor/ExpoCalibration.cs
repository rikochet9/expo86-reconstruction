using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

public static class ExpoCalibration
{
    const string ScenePath = "Assets/Scenes/Calibration.unity";
    [Serializable] class Fixture
    {
        public int version;
        public string frame;
        public double originEast, originNorth;
        public Feature[] features;
    }
    [Serializable] class Feature
    {
        public string id;
        public double east, north;
        public float up, width, height, length;
    }

    [MenuItem("Expo 86/Import calibration fixture")]
    public static void Import()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var fixture = JsonUtility.FromJson<Fixture>(File.ReadAllText("Assets/Data/Calibration.json"));
        if (fixture.version != 1 || fixture.frame != "synthetic-local-metres" ||
            fixture.features.Select(f => f.id).Distinct().Count() != fixture.features.Length)
            throw new InvalidDataException("Invalid calibration fixture");

        bool exists = File.Exists(ScenePath);
        var scene = exists ? EditorSceneManager.OpenScene(ScenePath) :
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var root = scene.GetRootGameObjects().SingleOrDefault(o => o.name == "Calibration features")
                   ?? new GameObject("Calibration features");
        foreach (var f in fixture.features)
        {
            var child = root.transform.Find(f.id);
            if (!child)
            {
                child = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
                child.name = f.id;
                child.SetParent(root.transform, false);
                var defaultMaterial = GraphicsSettings.currentRenderPipeline?.defaultMaterial;
                if (defaultMaterial != null)
                    child.GetComponent<MeshRenderer>().sharedMaterial = defaultMaterial;
            }
            child.localPosition = new Vector3((float)(f.east - fixture.originEast), f.up,
                                              (float)(f.north - fixture.originNorth));
            child.localScale = new Vector3(f.width, f.height, f.length);
        }
        if (!exists)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Explorer.prefab");
            var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            player.transform.position = new Vector3(0, 1.06f, 0);
            PrefabUtility.RecordPrefabInstancePropertyModifications(player.transform);
            var light = new GameObject("Sun", typeof(Light));
            light.GetComponent<Light>().type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(45, -30, 0);
        }
        if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new IOException(ScenePath);
    }

    public static void Initialize()
    {
        Import();
        Import();
        var root = GameObject.Find("Calibration features").transform;
        if (root.childCount != 3 || root.Find("block").position != new Vector3(10,1,10) ||
            root.Find("route").localScale.z != 10) throw new Exception("Calibration import failed");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        Debug.Log("Calibration import verified");
    }
}
