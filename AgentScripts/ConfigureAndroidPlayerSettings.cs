using System;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

public static class ConfigureAndroidPlayerSettings
{
    public static string Apply()
    {
        var sb = new StringBuilder();
        var android = NamedBuildTarget.Android;

        PlayerSettings.companyName = "Code IT Game Studio";
        PlayerSettings.productName = "Mouse 'n Chase";
        PlayerSettings.bundleVersion = "0.4.0";

        PlayerSettings.SetApplicationIdentifier(android, "com.codeitgamestudio.mousenchase");
        PlayerSettings.Android.bundleVersionCode = Math.Max(1, PlayerSettings.Android.bundleVersionCode);

        PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        // Landscape both sides; portrait locked. AutoRotation so the phone can flip.
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;

        // Avoid Vulkan pre-transform half-black on landscape (UUM-48569).
        PlayerSettings.vulkanEnablePreTransform = false;

        PlayerSettings.Android.targetSdkVersion = ResolveTargetSdk();
        if ((int)PlayerSettings.Android.minSdkVersion < 26)
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;

        AssetDatabase.SaveAssets();

        sb.AppendLine("package=" + PlayerSettings.GetApplicationIdentifier(android));
        sb.AppendLine("company=" + PlayerSettings.companyName);
        sb.AppendLine("product=" + PlayerSettings.productName);
        sb.AppendLine("bundleVersion=" + PlayerSettings.bundleVersion);
        sb.AppendLine("bundleVersionCode=" + PlayerSettings.Android.bundleVersionCode);
        sb.AppendLine("scriptingBackend=" + PlayerSettings.GetScriptingBackend(android));
        sb.AppendLine("architectures=" + PlayerSettings.Android.targetArchitectures);
        sb.AppendLine("orientation=" + PlayerSettings.defaultInterfaceOrientation);
        sb.AppendLine("autorotatePortrait=" + PlayerSettings.allowedAutorotateToPortrait);
        sb.AppendLine("autorotatePortraitUpsideDown=" + PlayerSettings.allowedAutorotateToPortraitUpsideDown);
        sb.AppendLine("autorotateLandscapeRight=" + PlayerSettings.allowedAutorotateToLandscapeRight);
        sb.AppendLine("autorotateLandscapeLeft=" + PlayerSettings.allowedAutorotateToLandscapeLeft);
        sb.AppendLine("minSdk=" + PlayerSettings.Android.minSdkVersion);
        sb.AppendLine("targetSdk=" + PlayerSettings.Android.targetSdkVersion);

        var defaultIcons = PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Application);
        sb.AppendLine("defaultAppIconCount=" + defaultIcons.Length);
        sb.AppendLine("defaultAppIconAssigned=" + defaultIcons.Any(t => t != null));
        sb.AppendLine("androidPlatformIconSlots=present_but_empty_textures");
        sb.AppendLine("androidSplash=no_branded_android_splash_assigned");

        return sb.ToString();
    }

    static AndroidSdkVersions ResolveTargetSdk()
    {
        foreach (var name in new[] { "AndroidApiLevel36", "AndroidApiLevel35", "AndroidApiLevel34" })
        {
            if (Enum.TryParse(typeof(AndroidSdkVersions), name, out var value))
                return (AndroidSdkVersions)value;
        }
        return (AndroidSdkVersions)34;
    }
}
