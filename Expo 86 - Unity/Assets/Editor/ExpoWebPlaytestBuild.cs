using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ExpoWebPlaytestBuild
{
    private const string ScenePath = "Assets/Scenes/Expo86.unity";

    public static void Build()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            throw new BuildFailedException($"Missing playtest scene: {ScenePath}");

        var output = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "build", "WebGL"));
        Directory.CreateDirectory(output);

        // Pages serves static files without Unity-specific compression headers.
        var previousFallback = PlayerSettings.WebGL.decompressionFallback;
        try
        {
            PlayerSettings.WebGL.decompressionFallback = true;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = output,
                target = BuildTarget.WebGL,
                options = BuildOptions.StrictMode
            });

            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Expo 86 WebGL build ended with {report.summary.result}.");
        }
        finally
        {
            PlayerSettings.WebGL.decompressionFallback = previousFallback;
        }
    }
}
