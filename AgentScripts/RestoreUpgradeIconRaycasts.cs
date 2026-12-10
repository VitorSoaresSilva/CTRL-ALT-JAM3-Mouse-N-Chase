#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class RestoreUpgradeIconRaycasts
{
    public static string Run()
    {
        if (EditorApplication.isPlaying)
            return "error=exit_playmode_first";

        var scene = EditorSceneManager.OpenScene("Assets/Game/_Scene/PoliceStation.unity", OpenSceneMode.Single);
        int n = 0;
        foreach (var image in Object.FindObjectsByType<Image>(FindObjectsInactive.Include))
        {
            var path = image.transform.name;
            var p = image.transform.parent;
            string parentName = p != null ? p.name : "";
            if ((path.Contains("LockedIcon") || path.Contains("UnlockedIcon"))
                && (parentName.Contains("Upgrade") || parentName.Contains("SecretCar") || parentName.Contains("Shield") || parentName.Contains("Bumper")))
            {
                if (!image.raycastTarget)
                {
                    image.raycastTarget = true;
                    EditorUtility.SetDirty(image);
                    n++;
                }
            }
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        return "restored=" + n;
    }
}
#endif
