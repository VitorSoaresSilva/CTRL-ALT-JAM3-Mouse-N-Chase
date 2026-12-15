using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Builds a non-debuggable release AAB signed with the project custom keystore.
/// </summary>
public static class BuildPlayReleaseAab
{
    public static string Build()
    {
        var sb = new StringBuilder();
        var projectRoot = Directory.GetParent(Application.dataPath)!.FullName;
        var outputDir = @"D:\Projetos\Builds\Mouse n Chase Android";
        Directory.CreateDirectory(outputDir);
        var outputPath = Path.Combine(outputDir, "mousenchase-play-release.aab");

        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            return "error=scripts_still_compiling_or_updating";

        var android = NamedBuildTarget.Android;
        PlayerSettings.SetApplicationIdentifier(android, "com.CodeITGameStudio.MouseNChase");
        PlayerSettings.Android.bundleVersionCode = Math.Max(3, PlayerSettings.Android.bundleVersionCode);
        PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        if (!TryReadKeystoreSecrets(projectRoot, out var storePass, out var keyPass, out var secretError))
            return secretError;

        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = Path.Combine(projectRoot, "user.keystore").Replace('\\', '/');
        PlayerSettings.Android.keystorePass = storePass;
        PlayerSettings.Android.keyaliasName = "sign";
        PlayerSettings.Android.keyaliasPass = keyPass;

        EditorUserBuildSettings.buildAppBundle = true;
        EditorUserBuildSettings.androidBuildType = AndroidBuildType.Release;
        EditorUserBuildSettings.development = false;
        EditorUserBuildSettings.allowDebugging = false;
        EditorUserBuildSettings.connectProfiler = false;
        EditorUserBuildSettings.buildScriptsOnly = false;

        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        sb.AppendLine("package=" + PlayerSettings.GetApplicationIdentifier(android));
        sb.AppendLine("versionCode=" + PlayerSettings.Android.bundleVersionCode);
        sb.AppendLine("development=" + EditorUserBuildSettings.development);
        sb.AppendLine("buildAppBundle=" + EditorUserBuildSettings.buildAppBundle);
        sb.AppendLine("keystore=" + PlayerSettings.Android.keystoreName);
        sb.AppendLine("alias=" + PlayerSettings.Android.keyaliasName);

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None,
        };

        var report = BuildPipeline.BuildPlayer(options);
        sb.AppendLine("result=" + report.summary.result);
        sb.AppendLine("totalErrors=" + report.summary.totalErrors);
        sb.AppendLine("totalWarnings=" + report.summary.totalWarnings);
        sb.AppendLine("outputPath=" + report.summary.outputPath);
        sb.AppendLine("fileExists=" + File.Exists(outputPath));
        if (File.Exists(outputPath))
            sb.AppendLine("fileBytes=" + new FileInfo(outputPath).Length);

        foreach (var step in report.steps)
        {
            foreach (var msg in step.messages)
            {
                if (msg.type == LogType.Error || msg.type == LogType.Exception)
                    sb.AppendLine("buildError=" + msg.content);
            }
        }

        PlayerSettings.Android.keystorePass = string.Empty;
        PlayerSettings.Android.keyaliasPass = string.Empty;
        return sb.ToString();
    }

    static bool TryReadKeystoreSecrets(string projectRoot, out string storePass, out string keyPass, out string error)
    {
        storePass = keyPass = null;
        error = null;

        var gradle = Path.Combine(projectRoot, "Library", "Bee", "Android", "Prj", "IL2CPP", "Gradle", "launcher", "build.gradle");
        if (!File.Exists(gradle))
        {
            error = "error=missing_previous_signing_config";
            return false;
        }

        var text = File.ReadAllText(gradle);
        var storeMatch = Regex.Match(text, @"storePassword\s+'([^']*)'");
        var keyMatch = Regex.Match(text, @"keyPassword\s+'([^']*)'");
        if (!storeMatch.Success || !keyMatch.Success)
        {
            error = "error=missing_signing_passwords";
            return false;
        }

        storePass = storeMatch.Groups[1].Value;
        keyPass = keyMatch.Groups[1].Value;
        if (string.IsNullOrEmpty(storePass) || string.IsNullOrEmpty(keyPass))
        {
            error = "error=empty_signing_passwords";
            return false;
        }

        return true;
    }
}
