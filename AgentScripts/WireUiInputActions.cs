#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

/// <summary>
/// Persistently wires InputSystemUIInputModule actions using m_Asset + m_ActionId
/// (InputActionReference.Create does not survive scene save).
/// </summary>
public static class WireUiInputActions
{
    const string InputActionsPath = "Assets/Game/Settings/Input/InputAction.inputactions";

    static readonly string[] Scenes =
    {
        "Assets/Game/_Scene/MainMenu.unity",
        "Assets/Game/_Scene/PoliceStation.unity",
        "Assets/Game/_Scene/GameOver.unity",
        "Assets/Game/_Scene/Gameplay.unity",
    };

    public static void Main()
    {
        AssetDatabase.ImportAsset(InputActionsPath, ImportAssetOptions.ForceUpdate);
        var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
        if (asset == null)
            throw new System.Exception("Missing " + InputActionsPath);

        string previous = EditorSceneManager.GetActiveScene().path;
        var report = new System.Text.StringBuilder();

        foreach (var scenePath in Scenes)
        {
            if (!File.Exists(scenePath))
                continue;

            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var systems = Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include);
            if (systems.Length == 0)
            {
                var go = new GameObject("EventSystem");
                go.AddComponent<EventSystem>();
                go.AddComponent<InputSystemUIInputModule>();
                systems = Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include);
            }

            foreach (var es in systems)
            {
                var module = es.GetComponent<InputSystemUIInputModule>();
                if (module == null)
                {
                    var legacy = es.GetComponent<StandaloneInputModule>();
                    if (legacy != null)
                        Object.DestroyImmediate(legacy);
                    module = es.gameObject.AddComponent<InputSystemUIInputModule>();
                }

                var so = new SerializedObject(module);
                so.FindProperty("m_ActionsAsset").objectReferenceValue = asset;
                Bind(so, "m_PointAction", asset, "UI/Point");
                Bind(so, "m_MoveAction", asset, "UI/NavigateUI");
                Bind(so, "m_SubmitAction", asset, "UI/Submit");
                Bind(so, "m_CancelAction", asset, "UI/Cancel");
                Bind(so, "m_LeftClickAction", asset, "UI/Click");
                Bind(so, "m_MiddleClickAction", asset, "UI/MiddleClick");
                Bind(so, "m_RightClickAction", asset, "UI/RightClick");
                Bind(so, "m_ScrollWheelAction", asset, "UI/ScrollWheel");
                so.FindProperty("m_DeselectOnBackgroundClick").boolValue = false;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(module);
                report.AppendLine(scenePath + " -> " + es.name + " wired");
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        if (!string.IsNullOrEmpty(previous) && File.Exists(previous))
            EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);

        AssetDatabase.SaveAssets();
        Debug.Log("[WireUiInputActions]\n" + report);
    }

    static void Bind(SerializedObject so, string propName, InputActionAsset asset, string actionPath)
    {
        var action = asset.FindAction(actionPath, throwIfNotFound: true);
        var prop = so.FindProperty(propName);
        if (prop == null)
            throw new System.Exception("Missing property " + propName);

        // InputActionReference inline serialization
        var assetProp = prop.FindPropertyRelative("m_Asset");
        var idProp = prop.FindPropertyRelative("m_ActionId");
        if (assetProp == null || idProp == null)
        {
            // Some Unity versions store the reference as objectReferenceValue to a sub-asset.
            // Fall back: assign via temporary reference then copy ids.
            var temp = InputActionReference.Create(action);
            prop.objectReferenceValue = temp;
            return;
        }

        assetProp.objectReferenceValue = asset;
        idProp.stringValue = action.id.ToString();
    }
}
#endif
