using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Builds a signed release AAB using the external signing.env (outside git).
/// </summary>
public static class BuildReleaseAab
{
    const string DefaultSigningEnv =
        @"D:\Eduardo\Documents\MouseNChase-AndroidSigning\signing.env";

    public static string Build()
    {
        if (!TryLoadSigningEnv(DefaultSigningEnv, out var keystorePath, out var storePass, out var alias, out var keyPass, out var loadError))
            return loadError;

        return BuildInternal(keystorePath, storePass, alias, keyPass);
    }

    static bool TryLoadSigningEnv(
        string envPath,
        out string keystorePath,
        out string storePass,
        out string alias,
        out string keyPass,
        out string error)
    {
        keystorePath = storePass = alias = keyPass = null;
        error = null;

        if (!File.Exists(envPath))
        {
            error = "error=signing_env_missing path=" + envPath;
            return false;
        }

        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var raw in File.ReadAllLines(envPath))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal))
                continue;
            var eq = line.IndexOf('=');
            if (eq <= 0)
                continue;
            map[line.Substring(0, eq).Trim()] = line.Substring(eq + 1);
        }

        map.TryGetValue("ANDROID_KEYSTORE_PATH", out keystorePath);
        map.TryGetValue("ANDROID_KEYSTORE_PASS", out storePass);
        map.TryGetValue("ANDROID_KEY_ALIAS", out alias);
        map.TryGetValue("ANDROID_KEY_PASS", out keyPass);
        if (string.IsNullOrEmpty(keyPass))
            keyPass = storePass;

        if (string.IsNullOrEmpty(keystorePath) || !File.Exists(keystorePath))
        {
            error = "error=missing_keystore";
            return false;
        }
        if (string.IsNullOrEmpty(storePass) || string.IsNullOrEmpty(alias) || string.IsNullOrEmpty(keyPass))
        {
            error = "error=missing_signing_passwords";
            return false;
        }

        return true;
    }

    static string BuildInternal(string keystorePath, string storePass, string alias, string keyPass)
    {
        var sb = new StringBuilder();
        var projectRoot = Directory.GetParent(Application.dataPath)!.FullName;
        var outputPath = Path.Combine(projectRoot, "Builds", "Android", "MouseNChase-release.aab");
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            return "error=scripts_still_compiling_or_updating";

        var switched = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        sb.AppendLine("switchOk=" + switched);
        sb.AppendLine("activeTarget=" + EditorUserBuildSettings.activeBuildTarget);
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            return sb.AppendLine("error=failed_to_switch_to_android").ToString();

        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = keystorePath.Replace('\\', '/');
        PlayerSettings.Android.keystorePass = storePass;
        PlayerSettings.Android.keyaliasName = alias;
        PlayerSettings.Android.keyaliasPass = keyPass;

        if (PlayerSettings.Android.bundleVersionCode < 2)
            PlayerSettings.Android.bundleVersionCode = 2;

        EditorUserBuildSettings.buildAppBundle = true;
        EditorUserBuildSettings.androidBuildType = AndroidBuildType.Release;

        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        sb.AppendLine("sceneCount=" + scenes.Length);
        sb.AppendLine("package=" + PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android));
        sb.AppendLine("versionCode=" + PlayerSettings.Android.bundleVersionCode);
        sb.AppendLine("vulkanPreTransform=" + PlayerSettings.vulkanEnablePreTransform);
        sb.AppendLine("orientation=" + PlayerSettings.defaultInterfaceOrientation);
        sb.AppendLine("landscapeRight=" + PlayerSettings.allowedAutorotateToLandscapeRight);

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
}
