using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

var android = NamedBuildTarget.Android;
return "package=" + PlayerSettings.GetApplicationIdentifier(android)
    + " override=" + PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android)
    + " company=" + PlayerSettings.companyName
    + " product=" + PlayerSettings.productName
    + " versionCode=" + PlayerSettings.Android.bundleVersionCode;
