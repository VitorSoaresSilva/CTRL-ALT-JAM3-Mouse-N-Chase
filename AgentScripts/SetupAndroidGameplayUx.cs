#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Builds mobile steer/pause HUD on GameplayManagerCanvas and wires UI InputActions on EventSystems.
/// Entry: SetupAndroidGameplayUx.Main
/// </summary>
public static class SetupAndroidGameplayUx
{
    const string CanvasPrefab = "Assets/_Developers/Romeu/GameplayManagerCanvas.prefab";
    const string InputActionsPath = "Assets/Game/Settings/Input/InputAction.inputactions";

    static readonly string[] EventSystemScenes =
    {
        "Assets/Game/_Scene/MainMenu.unity",
        "Assets/Game/_Scene/PoliceStation.unity",
        "Assets/Game/_Scene/GameOver.unity",
        "Assets/Game/_Scene/Gameplay.unity",
    };

    public static void Main()
    {
        AssetDatabase.ImportAsset(InputActionsPath, ImportAssetOptions.ForceUpdate);
        AssetDatabase.Refresh();

        SetupCanvasPrefab();
        WireEventSystemsInScenes();
        AssetDatabase.SaveAssets();
        Debug.Log("[SetupAndroidGameplayUx] Done.");
    }

    static void SetupCanvasPrefab()
    {
        var root = PrefabUtility.LoadPrefabContents(CanvasPrefab);
        try
        {
            // Remove prior agent-built nodes for idempotent reruns
            DestroyChild(root.transform, "SafeArea");
            DestroyChild(root.transform, "MobileControls");
            DestroyChild(root.transform, "PauseUI");
            DestroyChild(root.transform, "PausePanel");

            var safe = CreateUiObject("SafeArea", root.transform);
            StretchFull(safe.GetComponent<RectTransform>());
            safe.AddComponent<SafeAreaPadding>();

            BuildMobileSteer(safe.transform);
            BuildPauseUi(safe.transform);

            PrefabUtility.SaveAsPrefabAsset(root, CanvasPrefab);
            Debug.Log("[SetupAndroidGameplayUx] GameplayManagerCanvas updated.");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void BuildMobileSteer(Transform parent)
    {
        var mobile = CreateUiObject("MobileControls", parent);
        StretchFull(mobile.GetComponent<RectTransform>());
        mobile.AddComponent<MobileOnlyVisibility>();
        // No Image on root — avoid blocking HUD raycasts outside buttons
        var rootImg = mobile.GetComponent<Image>();
        if (rootImg != null)
            Object.DestroyImmediate(rootImg);

        CreateSteerButton(mobile.transform, "SteerLeft", true);
        CreateSteerButton(mobile.transform, "SteerRight", false);
    }

    static void CreateSteerButton(Transform parent, string name, bool left)
    {
        var go = CreateUiObject(name, parent);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = left ? new Vector2(0f, 0f) : new Vector2(1f, 0f);
        rt.anchorMax = left ? new Vector2(0f, 0f) : new Vector2(1f, 0f);
        rt.pivot = left ? new Vector2(0f, 0f) : new Vector2(1f, 0f);
        rt.anchoredPosition = left ? new Vector2(40f, 40f) : new Vector2(-40f, 40f);
        rt.sizeDelta = new Vector2(280f, 220f);

        var img = go.GetComponent<Image>();
        img.color = new Color(0f, 0f, 0f, 0.35f);
        img.raycastTarget = true;

        var onScreen = go.AddComponent<OnScreenButton>();
        onScreen.controlPath = left ? "<Keyboard>/leftArrow" : "<Keyboard>/rightArrow";

        var labelGo = CreateUiObject("Label", go.transform);
        StretchFull(labelGo.GetComponent<RectTransform>());
        Object.DestroyImmediate(labelGo.GetComponent<Image>());
        var tmp = labelGo.AddComponent<TextMeshProUGUI>();
        tmp.text = left ? "<" : ">";
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontSize = 96;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
    }

    static void BuildPauseUi(Transform parent)
    {
        var pauseUi = CreateUiObject("PauseUI", parent);
        StretchFull(pauseUi.GetComponent<RectTransform>());
        Object.DestroyImmediate(pauseUi.GetComponent<Image>());

        var pauseBtnGo = CreateUiObject("PauseButton", pauseUi.transform);
        var pauseRt = pauseBtnGo.GetComponent<RectTransform>();
        pauseRt.anchorMin = new Vector2(1f, 1f);
        pauseRt.anchorMax = new Vector2(1f, 1f);
        pauseRt.pivot = new Vector2(1f, 1f);
        pauseRt.anchoredPosition = new Vector2(-24f, -24f);
        pauseRt.sizeDelta = new Vector2(120f, 120f);
        var pauseImg = pauseBtnGo.GetComponent<Image>();
        var pauseBtn = pauseBtnGo.AddComponent<Button>();
        pauseBtn.targetGraphic = pauseImg;
        pauseBtn.navigation = new Navigation { mode = Navigation.Mode.None };
        StyleJournalButton(pauseImg, pauseBtn);
        AddCenteredLabel(pauseBtnGo.transform, "II", 48, InkColor, FontStyles.Bold);

        var panelGo = CreateUiObject("PausePanel", pauseUi.transform);
        StretchFull(panelGo.GetComponent<RectTransform>());
        // Dimmer sits on the canvas root so safe-area insets don't leave side gaps.
        var canvasRoot = parent;
        while (canvasRoot.parent != null)
            canvasRoot = canvasRoot.parent;
        panelGo.transform.SetParent(canvasRoot, false);
        panelGo.transform.SetAsLastSibling();
        var panelImg = panelGo.GetComponent<Image>();
        panelImg.color = new Color(0f, 0f, 0f, 0.65f);
        panelImg.raycastTarget = true;
        panelGo.SetActive(false);

        var resumeGo = CreateMenuButton(panelGo.transform, "ResumeButton", "Resume", new Vector2(0f, 40f));
        var quitGo = CreateMenuButton(panelGo.transform, "QuitButton", "Exit", new Vector2(0f, -80f));

        var controller = pauseUi.AddComponent<GameplayPauseController>();
        var so = new SerializedObject(controller);
        so.FindProperty("pausePanel").objectReferenceValue = panelGo;
        so.FindProperty("pauseButton").objectReferenceValue = pauseBtn;
        so.FindProperty("resumeButton").objectReferenceValue = resumeGo.GetComponent<Button>();
        so.FindProperty("quitToHubButton").objectReferenceValue = quitGo.GetComponent<Button>();
        so.FindProperty("hubScene").stringValue = "PoliceStation";
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static GameObject CreateMenuButton(Transform parent, string name, string label, Vector2 anchoredPos)
    {
        var go = CreateUiObject(name, parent);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = new Vector2(420f, 96f);
        var img = go.GetComponent<Image>();
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.navigation = new Navigation { mode = Navigation.Mode.None };
        StyleJournalButton(img, btn);
        AddCenteredLabel(go.transform, label, 42, InkColor, FontStyles.Bold);
        return go;
    }

    static readonly Color PaperColor = new Color(0.7294118f, 0.70980394f, 0.6627451f, 1f);
    static readonly Color InkColor = new Color(0f, 0f, 0f, 0.7490196f);

    static void StyleJournalButton(Image img, Button btn)
    {
        img.color = PaperColor;
        img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        img.type = Image.Type.Sliced;
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.85f, 0.83f, 0.78f, 1f);
        colors.pressedColor = new Color(0.65f, 0.63f, 0.58f, 1f);
        colors.selectedColor = new Color(0.9f, 0.88f, 0.82f, 1f);
        colors.disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.5f);
        colors.fadeDuration = 0.2f;
        btn.colors = colors;
    }

    static void AddCenteredLabel(Transform parent, string text, float size)
    {
        AddCenteredLabel(parent, text, size, Color.white, FontStyles.Normal);
    }

    static void AddCenteredLabel(Transform parent, string text, float size, Color color, FontStyles style)
    {
        var labelGo = CreateUiObject("Label", parent);
        StretchFull(labelGo.GetComponent<RectTransform>());
        Object.DestroyImmediate(labelGo.GetComponent<Image>());
        var tmp = labelGo.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        tmp.raycastTarget = false;
    }

    static void WireEventSystemsInScenes()
    {
        var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
        if (asset == null)
            throw new System.Exception("InputAction asset missing: " + InputActionsPath);

        InputActionReference Ref(string mapAction)
        {
            var action = asset.FindAction(mapAction, true);
            if (action == null)
                throw new System.Exception("Missing action: " + mapAction);
            return InputActionReference.Create(action);
        }

        var point = Ref("UI/Point");
        var click = Ref("UI/Click");
        var cancel = Ref("UI/Cancel");
        var submit = Ref("UI/Submit");
        var move = Ref("UI/NavigateUI");
        var scroll = Ref("UI/ScrollWheel");
        var middle = Ref("UI/MiddleClick");
        var right = Ref("UI/RightClick");

        string previous = EditorSceneManager.GetActiveScene().path;

        foreach (var scenePath in EventSystemScenes)
        {
            if (!File.Exists(scenePath))
            {
                Debug.LogWarning("[SetupAndroidGameplayUx] Missing scene: " + scenePath);
                continue;
            }

            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var systems = Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (systems.Length == 0)
            {
                var go = new GameObject("EventSystem");
                go.AddComponent<EventSystem>();
                go.AddComponent<InputSystemUIInputModule>();
                systems = Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                Debug.Log("[SetupAndroidGameplayUx] Created EventSystem in " + scenePath);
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
                AssignAction(so, "m_PointAction", point);
                AssignAction(so, "m_MoveAction", move);
                AssignAction(so, "m_SubmitAction", submit);
                AssignAction(so, "m_CancelAction", cancel);
                AssignAction(so, "m_LeftClickAction", click);
                AssignAction(so, "m_MiddleClickAction", middle);
                AssignAction(so, "m_RightClickAction", right);
                AssignAction(so, "m_ScrollWheelAction", scroll);
                so.FindProperty("m_DeselectOnBackgroundClick").boolValue = false;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(module);
            }

            // Hub canvases: optional SafeArea on root canvas if named Hub/Main
            MaybeAddSafeAreaToHub(scene);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        if (!string.IsNullOrEmpty(previous) && File.Exists(previous))
            EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
    }

    static void AssignAction(SerializedObject so, string prop, InputActionReference reference)
    {
        var p = so.FindProperty(prop);
        if (p == null)
            return;
        p.objectReferenceValue = reference;
    }

    static void MaybeAddSafeAreaToHub(UnityEngine.SceneManagement.Scene scene)
    {
        // Practical: wrap PoliceStation / MainMenu canvas content if a SafeArea child is missing
            // Hub canvas safe-area wrap skipped — GameplayManagerCanvas owns SafeArea.
            _ = scene;
    }

    static GameObject CreateUiObject(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = 5; // UI
        go.transform.SetParent(parent, false);
        return go;
    }

    static void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.localScale = Vector3.one;
    }

    static void DestroyChild(Transform parent, string childName)
    {
        var t = parent.Find(childName);
        if (t != null)
            Object.DestroyImmediate(t.gameObject);
    }
}
#endif
