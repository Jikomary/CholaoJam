using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Builds the Android App Bundle for Play Store submission.
/// Keystore/key passwords are read from CHOLAO_KEYSTORE_PASS / CHOLAO_KEYALIAS_PASS
/// environment variables so they never need to be typed into the Editor UI or stored on disk.
/// </summary>
public static class BuildAppBundle
{
    const string OutputPath = "Cholao.aab";

    [MenuItem("Tools/Build/AppBundle")]
    public static void Build()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

        EditorUserBuildSettings.buildAppBundle = true;

        string storePass = Environment.GetEnvironmentVariable("CHOLAO_KEYSTORE_PASS");
        string keyPass = Environment.GetEnvironmentVariable("CHOLAO_KEYALIAS_PASS");
        if (!string.IsNullOrEmpty(storePass)) PlayerSettings.Android.keystorePass = storePass;
        if (!string.IsNullOrEmpty(keyPass)) PlayerSettings.Android.keyaliasPass = keyPass;

        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = OutputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        });

        Debug.Log($"[BuildAppBundle] Result: {report.summary.result}, errors: {report.summary.totalErrors}, output: {report.summary.outputPath}");

        if (Application.isBatchMode)
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}
