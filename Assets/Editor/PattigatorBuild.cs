using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Vuforia;

public static class PattigatorBuild
{
    [MenuItem("Pattigator/Build APK Android")]
    public static void Android()
    {
        if (string.IsNullOrWhiteSpace(VuforiaConfiguration.Instance.Vuforia.LicenseKey))
            Debug.LogWarning("App License Key Vuforia kosong. APK dapat dipakai untuk latihan manual. Isi kunci sebelum uji kamera.");

        Directory.CreateDirectory("Builds");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/Pattigator.unity" },
            locationPathName = "Builds/Pattigator.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException("Build Pattigator: " + report.summary.result);
    }
}
