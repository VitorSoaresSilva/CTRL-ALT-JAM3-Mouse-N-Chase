using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Keeps the Android application id exactly as registered on Google Play.
/// Play treats the package name as case-sensitive.
/// </summary>
[InitializeOnLoad]
public sealed class AndroidPlayPackageName : IPreprocessBuildWithReport
{
    public const string PackageName = "com.CodeITGameStudio.MouseNChase";

    static AndroidPlayPackageName()
    {
        EditorApplication.delayCall += Apply;
    }

    public int callbackOrder => -1000;

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform == BuildTarget.Android)
            Apply();
    }

    public static void Apply()
    {
        var android = NamedBuildTarget.Android;
        if (PlayerSettings.GetApplicationIdentifier(android) == PackageName)
            return;

        PlayerSettings.SetApplicationIdentifier(android, PackageName);
        AssetDatabase.SaveAssets();
        Debug.Log("Android package name set to " + PackageName);
    }
}
