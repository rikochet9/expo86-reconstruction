using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public sealed class ExpoOcclusionBake : IPreprocessBuildWithReport
{
    const string ScenePath = "Assets/Scenes/Expo86.unity";
    const string DataPath = "Assets/Scenes/Expo86/OcclusionCullingData.asset";
    const string Stamp = "ProjectSettings/ExpoOcclusion.txt";
    const string Menu = "Tools/Expo 86/Bake Occlusion";

    static ExpoOcclusionBake()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.ExitingEditMode && SceneManager.GetSceneByPath(ScenePath).isLoaded)
                Check();
        };
    }

    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        if (EditorBuildSettings.scenes.Any(s => s.enabled && s.path == ScenePath))
            Check();
    }

    static string Signature()
    {
        // Unity can omit the baked visibility payload from the scene hash.
        using var file = File.OpenRead(DataPath);
        using var sha = SHA256.Create();
        return AssetDatabase.GetAssetDependencyHash(ScenePath) + " " +
               BitConverter.ToString(sha.ComputeHash(file)).Replace("-", "");
    }

    [MenuItem("Tools/Expo 86/Check Occlusion")]
    public static void Check()
    {
        try
        {
            var scene = SceneManager.GetSceneByPath(ScenePath);
            if ((scene.isLoaded && scene.isDirty) || !File.Exists(Stamp) || !File.Exists(DataPath) ||
                File.ReadAllText(Stamp).Trim() != Signature())
                Debug.LogWarning($"Expo86 occlusion is unverified. Save changes and run {Menu} if static geometry changed.");
            else
                Debug.Log("Expo86 occlusion matches the saved scene and dependencies.");
        }
        catch (Exception e)
        {
            Debug.LogWarning("Could not check Expo86 occlusion. " + e.Message);
        }
    }

    [MenuItem(Menu)]
    public static void Bake()
    {
        var scene = SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null ||
            SceneManager.sceneCount != 1 || scene.path != ScenePath || scene.isDirty || StaticOcclusionCulling.isRunning)
            throw new InvalidOperationException("Open only the saved Expo86 scene in Edit Mode and finish any pending bake.");

        // Preserve hand-authored scene precision when updating an existing link.
        bool linked = AssetDatabase.GetDependencies(ScenePath).Contains(DataPath);
        if (File.Exists(Stamp))
            File.Delete(Stamp);
        if (!StaticOcclusionCulling.Compute())
            throw new InvalidOperationException("Unity did not complete the Expo86 occlusion bake.");
        var data = new FileInfo(DataPath);
        if (!data.Exists || data.Length == 0)
            throw new InvalidOperationException("Missing or empty Expo86 occlusion data.");
        if (!linked && !EditorSceneManager.SaveScene(scene))
            throw new InvalidOperationException("Could not save the Expo86 scene after baking.");

        AssetDatabase.ImportAsset(DataPath, ImportAssetOptions.ForceSynchronousImport);
        if (!AssetDatabase.GetDependencies(ScenePath).Contains(DataPath))
            throw new InvalidOperationException("Saved Expo86 scene does not reference its occlusion data.");
        File.WriteAllText(Stamp, Signature() + "\n");
        Debug.Log($"Baked Expo86 occlusion ({data.Length} bytes).");
    }
}
