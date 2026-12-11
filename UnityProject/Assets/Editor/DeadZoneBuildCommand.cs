#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class DeadZoneBuildCommand
{
    [MenuItem("DEAD ZONE/Build Android APK")]
    public static void BuildAndroid()
    {
        Debug.Log("DEAD ZONE: generating prototype scenes for the Android build.");
        PrototypeSceneBuilder.BuildPrototypeScenes();

        string[] scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();

        if (scenes.Length == 0)
            throw new Exception("No enabled scenes were generated for the build.");

        PlayerSettings.productName = "DEAD ZONE OUTBREAK";
        PlayerSettings.companyName = "DEAD ZONE";
        PlayerSettings.bundleVersion = "0.1.0";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.deadzone.outbreak");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        EditorUserBuildSettings.buildAppBundle = false;

        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string outputDirectory = Path.Combine(projectRoot, "Build", "Android");
        Directory.CreateDirectory(outputDirectory);
        string apkPath = Path.Combine(outputDirectory, "DEAD_ZONE_OUTBREAK.apk");

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = apkPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        Debug.Log("DEAD ZONE: starting Android APK build at " + apkPath);
        BuildReport report = BuildPipeline.BuildPlayer(options);

        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new Exception(
                "Android APK build failed. Result: " + report.summary.result +
                ", errors: " + report.summary.totalErrors);
        }

        Debug.Log(
            "DEAD ZONE: Android APK build succeeded. Size: " +
            report.summary.totalSize + " bytes. Path: " + apkPath);
    }
}
#endif
