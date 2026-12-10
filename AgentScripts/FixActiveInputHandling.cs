using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class FixActiveInputHandling
{
    public static string Apply()
    {
        var sb = new StringBuilder();

        // Prefer SerializedObject property (Unity 6 PlayerSettings YAML: activeInputHandler)
        var playerSettings = Unsupported.GetSerializedAssetInterfaceSingleton("PlayerSettings");
        var so = new SerializedObject(playerSettings);
        var prop = so.FindProperty("activeInputHandler");
        if (prop == null)
            return "error=activeInputHandler_property_not_found";

        sb.AppendLine("before=" + prop.intValue);

        // 0=Input Manager, 1=Input System Package Only, 2=Both
        prop.intValue = 1;
        so.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();

        // Re-read to confirm
        so.Update();
        prop = so.FindProperty("activeInputHandler");
        sb.AppendLine("after=" + prop.intValue);
        sb.AppendLine("ok=" + (prop.intValue == 1));

        // Also try EditorPlayerSettingHelpers / reflection setter if present
        try
        {
            var t = typeof(PlayerSettings);
            var mi = t.GetMethod("SetActiveInputHandler", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            sb.AppendLine("SetActiveInputHandlerMethod=" + (mi != null));
        }
        catch { /* ignore */ }

        return sb.ToString();
    }
}
