#if UNITY_EDITOR
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;

public static class VerifyAndroidUx
{
    public static string Main()
    {
        var sb = new StringBuilder();
        var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Game/Settings/Input/InputAction.inputactions");
        sb.AppendLine("Actions:");
        foreach (var map in asset.actionMaps)
        {
            sb.AppendLine(" map " + map.name);
            foreach (var a in map.actions)
                sb.AppendLine("  " + a.name + " (" + a.bindings.Count + ")");
        }

        var submit = asset.FindAction("UI/Submit");
        sb.AppendLine("Submit bindings:");
        foreach (var b in submit.bindings)
            sb.AppendLine("  " + b.effectivePath);

        var leftArrowSubmit = false;
        foreach (var b in submit.bindings)
            if (b.effectivePath != null && b.effectivePath.Contains("leftArrow"))
                leftArrowSubmit = true;
        sb.AppendLine("SubmitHasLeftArrow=" + leftArrowSubmit);

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Developers/Romeu/GameplayManagerCanvas.prefab");
        var pause = prefab.GetComponentInChildren<GameplayPauseController>(true);
        sb.AppendLine("PauseController=" + (pause != null));
        var steers = prefab.GetComponentsInChildren<OnScreenButton>(true);
        sb.AppendLine("OnScreenButtons=" + steers.Length);
        foreach (var s in steers)
            sb.AppendLine("  path=" + s.controlPath);

        var safe = prefab.GetComponentInChildren<SafeAreaPadding>(true);
        sb.AppendLine("SafeArea=" + (safe != null));
        var mobile = prefab.GetComponentInChildren<MobileOnlyVisibility>(true);
        sb.AppendLine("MobileOnly=" + (mobile != null));

        // Scene EventSystem sample
        var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Game/_Scene/Gameplay.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
        var module = Object.FindFirstObjectByType<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        if (module == null)
            sb.AppendLine("Gameplay module MISSING");
        else
        {
            var so = new SerializedObject(module);
            sb.AppendLine("Gameplay Point asset=" + (so.FindProperty("m_PointAction").FindPropertyRelative("m_Asset").objectReferenceValue != null));
            sb.AppendLine("Gameplay Point id=" + so.FindProperty("m_PointAction").FindPropertyRelative("m_ActionId").stringValue);
            sb.AppendLine("Gameplay Click id=" + so.FindProperty("m_LeftClickAction").FindPropertyRelative("m_ActionId").stringValue);
            sb.AppendLine("Gameplay Cancel id=" + so.FindProperty("m_CancelAction").FindPropertyRelative("m_ActionId").stringValue);
        }

        return sb.ToString();
    }
}
#endif
