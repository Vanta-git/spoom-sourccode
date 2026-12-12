using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildPC
{
    [MenuItem("SPOOM/Build Windows")]
    public static void BuildWindows()
    {
        PlayerSettings.productName = "SPOOM";
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.defaultIsNativeResolution = false;
        PlayerSettings.resizableWindow = false;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;

        string directory = Path.Combine(Directory.GetCurrentDirectory(), "Builds", "Windows");
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "SPOOM.exe");

        BuildReport report = BuildPipeline.BuildPlayer(
            new[] { "Assets/Scenes/Main.unity" },
            path,
            BuildTarget.StandaloneWindows64,
            BuildOptions.None);

        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("SPOOM Windows build failed: " + report.summary.result);
            return;
        }

        Debug.Log("SPOOM Windows build succeeded: " + path);
        EditorUtility.RevealInFinder(path);
    }
}
