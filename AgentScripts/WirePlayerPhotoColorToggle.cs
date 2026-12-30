using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class WirePlayerPhotoColorToggle
{
    const string ScenePath = "Assets/Game/_Scene/PoliceStation.unity";

    public static string All()
    {
        var previouslyActive = SceneManager.GetActiveScene();
        bool openedAdditive = false;
        Scene police = default;
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            var s = SceneManager.GetSceneAt(i);
            if (s.path == ScenePath)
            {
                police = s;
                break;
            }
        }

        if (!police.IsValid() || !police.isLoaded)
        {
            police = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            openedAdditive = true;
        }

        GameObject photoGo = null;
        foreach (var root in police.GetRootGameObjects())
        {
            photoGo = FindNamed(root.transform, "PlayerPhoto");
            if (photoGo != null)
                break;
        }

        if (photoGo == null)
        {
            if (openedAdditive)
                EditorSceneManager.CloseScene(police, true);
            return "ERROR: PlayerPhoto not found";
        }

        var image = photoGo.GetComponent<Image>();
        if (image == null)
        {
            if (openedAdditive)
                EditorSceneManager.CloseScene(police, true);
            return "ERROR: PlayerPhoto has no Image";
        }

        var grayscale = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game/UI/Sprites/mickeyFace.png");
        Sprite color = null;
        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath("Assets/Game/UI/Sprites/MouseNChaseIconAndroid.png"))
        {
            if (asset is Sprite sprite)
            {
                color = sprite;
                break;
            }
        }

        if (grayscale == null || color == null)
        {
            if (openedAdditive)
                EditorSceneManager.CloseScene(police, true);
            return "ERROR: missing sprite grayscale=" + (grayscale != null) + " color=" + (color != null);
        }

        var toggle = photoGo.GetComponent<PlayerPhotoColorToggle>();
        if (toggle == null)
            toggle = Undo.AddComponent<PlayerPhotoColorToggle>(photoGo);

        var so = new SerializedObject(toggle);
        so.FindProperty("photo").objectReferenceValue = image;
        so.FindProperty("grayscalePhoto").objectReferenceValue = grayscale;
        so.FindProperty("colorPhoto").objectReferenceValue = color;
        so.ApplyModifiedProperties();

        image.raycastTarget = true;
        EditorUtility.SetDirty(toggle);
        EditorUtility.SetDirty(image);
        EditorSceneManager.MarkSceneDirty(police);
        EditorSceneManager.SaveScene(police);

        string result = "OK grayscale=" + grayscale.name + " color=" + color.name
            + " photoSprite=" + (image.sprite != null ? image.sprite.name : "null");

        if (openedAdditive)
            EditorSceneManager.CloseScene(police, true);

        if (previouslyActive.IsValid() && previouslyActive.isLoaded)
            SceneManager.SetActiveScene(previouslyActive);

        return result;
    }

    static GameObject FindNamed(Transform t, string name)
    {
        if (t.name == name)
            return t.gameObject;
        for (int i = 0; i < t.childCount; i++)
        {
            var found = FindNamed(t.GetChild(i), name);
            if (found != null)
                return found;
        }
        return null;
    }
}
