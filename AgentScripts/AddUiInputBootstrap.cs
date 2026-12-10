#if UNITY_EDITOR
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

/// <summary>
/// Adds UiInputModuleBootstrap to EventSystems in hub/gameplay scenes and assigns the InputAction asset.
/// </summary>
public static class AddUiInputBootstrap
{
    const string InputActionsPath = "Assets/Game/Settings/Input/InputAction.inputactions";
    const string BootstrapScriptPath = "Assets/_Developers/Romeu/Scripts/UiInputModuleBootstrap.cs";

    static readonly string[] Scenes =
    {
        "Assets/Game/_Scene/MainMenu.unity",
        "Assets/Game/_Scene/PoliceStation.unity",
        "Assets/Game/_Scene/GameOver.unity",
        "Assets/Game/_Scene/Gameplay.unity",
    };

    public static string Run()
    {
        AssetDatabase.ImportAsset(BootstrapScriptPath, ImportAssetOptions.ForceUpdate);
        AssetDatabase.ImportAsset(InputActionsPath, ImportAssetOptions.ForceUpdate);

        var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
        if (asset == null)
            return "error=missing_input_actions";

        // Ensure script is compiled into type
        var bootstrapType = typeof(UiInputModuleBootstrap);

        var previous = EditorSceneManager.GetActiveScene().path;
        var sb = new StringBuilder();

        foreach (var scenePath in Scenes)
        {
            if (!File.Exists(scenePath))
            {
                sb.AppendLine("skip=" + scenePath);
                continue;
            }

            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var systems = Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include);
            if (systems.Length == 0)
            {
                var go = new GameObject("EventSystem");
                go.AddComponent<EventSystem>();
                go.AddComponent<InputSystemUIInputModule>();
                systems = Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include);
                sb.AppendLine("createdEventSystem=" + scenePath);
            }

            foreach (var es in systems)
            {
                if (es.GetComponent<InputSystemUIInputModule>() == null)
                {
                    var legacy = es.GetComponent<StandaloneInputModule>();
                    if (legacy != null)
                        Object.DestroyImmediate(legacy);
                    es.gameObject.AddComponent<InputSystemUIInputModule>();
                }

                var boot = es.GetComponent<UiInputModuleBootstrap>();
                if (boot == null)
                    boot = es.gameObject.AddComponent<UiInputModuleBootstrap>();

                var so = new SerializedObject(boot);
                so.FindProperty("actionsAsset").objectReferenceValue = asset;
                so.FindProperty("actionMapName").stringValue = "UI";
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(boot);
                EditorUtility.SetDirty(es.gameObject);
                sb.AppendLine("ok=" + scenePath + " es=" + es.name);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        if (!string.IsNullOrEmpty(previous) && File.Exists(previous))
            EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);

        AssetDatabase.SaveAssets();
        return sb.ToString();
    }
}
#endif
