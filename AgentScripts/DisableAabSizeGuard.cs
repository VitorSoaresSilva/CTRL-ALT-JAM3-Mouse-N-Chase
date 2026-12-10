using System.Text;
using UnityEditor;
using UnityEngine;

public static class DisableAabSizeGuard
{
    public static string Apply()
    {
        // Avoid "App Bundle size" modal cancelling headless/Pipeline builds.
        PlayerSettings.Android.androidCreateSymbols = AndroidCreateSymbols.Disabled;
        // Serialized field AndroidValidateAppBundleSize
        var so = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        var validate = so.FindProperty("AndroidValidateAppBundleSize");
        var limit = so.FindProperty("AndroidAppBundleSizeToValidate");
        var sb = new StringBuilder();
        if (validate != null)
        {
            sb.AppendLine("validateBefore=" + validate.boolValue);
            validate.boolValue = false;
            sb.AppendLine("validateAfter=" + validate.boolValue);
        }
        else
            sb.AppendLine("validateProp=missing");
        if (limit != null)
            sb.AppendLine("sizeLimitMb=" + limit.intValue);
        so.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        return sb.ToString();
    }
}
