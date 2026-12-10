#if UNITY_EDITOR
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Disables raycastTarget on full-screen fade/blocker images that steal UI clicks.
/// Also sets EventSystem firstSelected to StartGame when present.
/// </summary>
public static class FixMenuRaycastBlockers
{
    static readonly string[] Scenes =
    {
        "Assets/Game/_Scene/MainMenu.unity",
        "Assets/Game/_Scene/PoliceStation.unity",
        "Assets/Game/_Scene/GameOver.unity",
    };

    static readonly string[] BlockerNames =
    {
        "BlackBG",
        "Fade",
        "FadeImage",
        "BlackFade",
        "Blocker",
    };

    public static string Run()
    {
        if (EditorApplication.isPlaying)
            return "error=exit_playmode_first";

        var previous = EditorSceneManager.GetActiveScene().path;
        var sb = new StringBuilder();

        foreach (var scenePath in Scenes)
        {
            if (!File.Exists(scenePath))
                continue;

            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            int fixedImages = 0;

            foreach (var image in Object.FindObjectsByType<Image>(FindObjectsInactive.Include))
            {
                if (!image.raycastTarget)
                    continue;

                bool nameHit = false;
                foreach (var n in BlockerNames)
                {
                    if (image.gameObject.name == n || image.gameObject.name.Contains("Fade"))
                    {
                        nameHit = true;
                        break;
                    }
                }

                // Full-stretch nearly opaque black/dark images that sit above UI.
                var rt = image.rectTransform;
                bool fullStretch = rt != null
                    && Mathf.Approximately(rt.anchorMin.x, 0f)
                    && Mathf.Approximately(rt.anchorMin.y, 0f)
                    && Mathf.Approximately(rt.anchorMax.x, 1f)
                    && Mathf.Approximately(rt.anchorMax.y, 1f);
                bool darkOverlay = image.color.a > 0.01f
                    && image.color.r < 0.15f
                    && image.color.g < 0.15f
                    && image.color.b < 0.15f;

                if (nameHit || (fullStretch && darkOverlay && image.GetComponent<Button>() == null))
                {
                    // Keep Fade Canvas images non-blocking when inactive; always disable raycast on BlackBG/Fade.
                    image.raycastTarget = false;
                    EditorUtility.SetDirty(image);
                    fixedImages++;
                    sb.AppendLine("fixed=" + scenePath + " obj=" + GetPath(image.transform));
                }
            }

            // Prefer keyboard focus on StartGame / first primary button.
            var es = Object.FindFirstObjectByType<EventSystem>();
            if (es != null)
            {
                Button start = null;
                foreach (var b in Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude))
                {
                    if (b.gameObject.name.Contains("Start") && b.interactable && b.gameObject.activeInHierarchy)
                    {
                        start = b;
                        break;
                    }
                }
                if (start != null)
                {
                    es.firstSelectedGameObject = start.gameObject;
                    EditorUtility.SetDirty(es);
                    sb.AppendLine("firstSelected=" + scenePath + " -> " + start.name);
                }
            }

            sb.AppendLine("scene=" + scenePath + " fixedCount=" + fixedImages);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        if (!string.IsNullOrEmpty(previous) && File.Exists(previous))
            EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);

        AssetDatabase.SaveAssets();
        return sb.ToString();
    }

    static string GetPath(Transform t)
    {
        var p = t.name;
        while (t.parent != null)
        {
            t = t.parent;
            p = t.name + "/" + p;
        }
        return p;
    }
}
#endif
