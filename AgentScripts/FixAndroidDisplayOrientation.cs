using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Fixes Android half-black screen (Vulkan pre-transform) and landscape-only rotation.
/// </summary>
public static class FixAndroidDisplayOrientation
{
    public static string Apply()
    {
        var sb = new StringBuilder();

        // AutoRotation between both landscape sides; keep portrait locked for this game.
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;

        // Unity UUM-48569: Vulkan pre-transform + landscape can paint half the screen black.
        PlayerSettings.vulkanEnablePreTransform = false;

        AssetDatabase.SaveAssets();

        sb.AppendLine("defaultOrientation=" + PlayerSettings.defaultInterfaceOrientation);
        sb.AppendLine("landscapeLeft=" + PlayerSettings.allowedAutorotateToLandscapeLeft);
        sb.AppendLine("landscapeRight=" + PlayerSettings.allowedAutorotateToLandscapeRight);
        sb.AppendLine("portrait=" + PlayerSettings.allowedAutorotateToPortrait);
        sb.AppendLine("vulkanEnablePreTransform=" + PlayerSettings.vulkanEnablePreTransform);
        return sb.ToString();
    }
}
