using UnityEditor;
using UnityEditor.Build;

var android = NamedBuildTarget.Android;
PlayerSettings.SetApplicationIdentifier(android, "com.CodeITGameStudio.MouseNChase");
AssetDatabase.SaveAssets();
return "package=" + PlayerSettings.GetApplicationIdentifier(android);
