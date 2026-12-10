using UnityEditor;
using UnityEditor.Build;

public static class ConfirmSettings
{
    public static string Run()
    {
        var so = new SerializedObject(Unsupported.GetSerializedAssetInterfaceSingleton("PlayerSettings"));
        so.Update();
        var p = so.FindProperty("activeInputHandler");
        return "activeInputHandler=" + p.intValue
            + "; package=" + PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android)
            + "; arch=" + PlayerSettings.Android.targetArchitectures
            + "; targetSdk=" + PlayerSettings.Android.targetSdkVersion
            + "; orientation=" + PlayerSettings.defaultInterfaceOrientation
            + "; backend=" + PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android)
            + "; activeTarget=" + EditorUserBuildSettings.activeBuildTarget;
    }
}
