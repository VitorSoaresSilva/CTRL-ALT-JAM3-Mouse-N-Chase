using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Main menu difficulty and language controls. Created on the menu canvas so the
/// existing scene buttons stay intact.
/// </summary>
public class MenuSettingsPanel : MonoBehaviour
{
    static MenuSettingsPanel instance;

    GameObject panel;
    TextMeshProUGUI easyLabel;
    TextMeshProUGUI hardLabel;
    TextMeshProUGUI chaosLabel;
    TextMeshProUGUI ptLabel;
    TextMeshProUGUI enLabel;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Hook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        TryCreate();
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        TryCreate();
    }

    static void TryCreate()
    {
        if (SceneManager.GetActiveScene().name != "MainMenu")
            return;
        if (instance != null)
            return;

        Canvas canvas = FindMenuCanvas();
        if (canvas == null)
            return;

        var host = new GameObject("MenuSettingsPanel", typeof(RectTransform));
        host.transform.SetParent(canvas.transform, false);
        var hostRect = host.GetComponent<RectTransform>();
        hostRect.anchorMin = Vector2.zero;
        hostRect.anchorMax = Vector2.one;
        hostRect.offsetMin = Vector2.zero;
        hostRect.offsetMax = Vector2.zero;
        instance = host.AddComponent<MenuSettingsPanel>();
        instance.Build(canvas);
    }

    static Canvas FindMenuCanvas()
    {
        var canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include);
        for (int i = 0; i < canvases.Length; i++)
        {
            if (canvases[i] != null && canvases[i].name == "Canvas")
                return canvases[i];
        }

        return canvases.Length > 0 ? canvases[0] : null;
    }

    void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    void Build(Canvas canvas)
    {
        TMP_FontAsset font = FindFont();

        Button open = CreateButton(transform, "SettingsButton", "Configurações", font, new Vector2(1f, 1f), new Vector2(-170f, -36f), new Vector2(260f, 52f));
        open.onClick.AddListener(TogglePanel);

        panel = new GameObject("SettingsPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(transform, false);
        var panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(560f, 430f);
        panelRect.anchoredPosition = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.08f, 0.08f, 0.1f, 0.94f);

        CreateLabel(panel.transform, "DifficultyTitle", "Dificuldade", font, new Vector2(0f, 150f), 32f);
        easyLabel = CreateButton(panel.transform, "EasyButton", "Fácil", font, new Vector2(0.5f, 0.5f), new Vector2(-170f, 90f), new Vector2(150f, 52f)).GetComponentInChildren<TextMeshProUGUI>();
        hardLabel = CreateButton(panel.transform, "HardButton", "Difícil", font, new Vector2(0.5f, 0.5f), new Vector2(0f, 90f), new Vector2(150f, 52f)).GetComponentInChildren<TextMeshProUGUI>();
        chaosLabel = CreateButton(panel.transform, "ChaosButton", "Caos", font, new Vector2(0.5f, 0.5f), new Vector2(170f, 90f), new Vector2(150f, 52f)).GetComponentInChildren<TextMeshProUGUI>();
        easyLabel.transform.parent.GetComponent<Button>().onClick.AddListener(() => SelectDifficulty(DifficultyMode.Easy));
        hardLabel.transform.parent.GetComponent<Button>().onClick.AddListener(() => SelectDifficulty(DifficultyMode.Hard));
        chaosLabel.transform.parent.GetComponent<Button>().onClick.AddListener(() => SelectDifficulty(DifficultyMode.Chaos));

        CreateLabel(panel.transform, "LanguageTitle", "Idioma", font, new Vector2(0f, 10f), 32f);
        ptLabel = CreateButton(panel.transform, "PortugueseButton", "Português (Brasil)", font, new Vector2(0.5f, 0.5f), new Vector2(0f, -50f), new Vector2(320f, 52f)).GetComponentInChildren<TextMeshProUGUI>();
        enLabel = CreateButton(panel.transform, "EnglishButton", "English", font, new Vector2(0.5f, 0.5f), new Vector2(0f, -115f), new Vector2(320f, 52f)).GetComponentInChildren<TextMeshProUGUI>();
        ptLabel.transform.parent.GetComponent<Button>().onClick.AddListener(() => SelectLanguage(LocalizationCatalog.Portuguese));
        enLabel.transform.parent.GetComponent<Button>().onClick.AddListener(() => SelectLanguage(LocalizationCatalog.English));

        Button close = CreateButton(panel.transform, "CloseSettingsButton", "Fechar", font, new Vector2(0.5f, 0.5f), new Vector2(0f, -175f), new Vector2(180f, 48f));
        close.onClick.AddListener(() => panel.SetActive(false));

        panel.SetActive(false);
        RefreshSelection();
        transform.SetAsLastSibling();
    }

    void TogglePanel()
    {
        if (panel == null)
            return;
        panel.SetActive(!panel.activeSelf);
        RefreshSelection();
        transform.SetAsLastSibling();
    }

    void SelectDifficulty(DifficultyMode mode)
    {
        GameDifficulty.Set(mode);
        RefreshSelection();
    }

    void SelectLanguage(string language)
    {
        LocalizationService.SetLanguage(language);
        RefreshSelection();
    }

    void RefreshSelection()
    {
        GameDifficulty.Load();
        LocalizationService.LoadPreference();
        SetSelected(easyLabel, GameDifficulty.Current == DifficultyMode.Easy);
        SetSelected(hardLabel, GameDifficulty.Current == DifficultyMode.Hard);
        SetSelected(chaosLabel, GameDifficulty.Current == DifficultyMode.Chaos);
        SetSelected(ptLabel, LocalizationService.CurrentLanguage == LocalizationCatalog.Portuguese);
        SetSelected(enLabel, LocalizationService.CurrentLanguage == LocalizationCatalog.English);
    }

    static void SetSelected(TextMeshProUGUI label, bool selected)
    {
        if (label == null)
            return;
        label.color = selected ? new Color(1f, 0.86f, 0.25f, 1f) : Color.white;
    }

    static TMP_FontAsset FindFont()
    {
        var labels = Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include);
        for (int i = 0; i < labels.Length; i++)
        {
            if (labels[i] != null && labels[i].font != null)
                return labels[i].font;
        }
        return null;
    }

    static TextMeshProUGUI CreateLabel(Transform parent, string name, string text, TMP_FontAsset font, Vector2 position, float size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(420f, 44f);
        rect.anchoredPosition = position;
        var label = go.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        if (font != null)
            label.font = font;
        return label;
    }

    static Button CreateButton(Transform parent, string name, string text, TMP_FontAsset font, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        go.GetComponent<Image>().color = new Color(0.18f, 0.2f, 0.26f, 0.96f);

        var labelGo = new GameObject("Label", typeof(RectTransform));
        labelGo.transform.SetParent(go.transform, false);
        var labelRect = labelGo.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        var label = labelGo.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = 26f;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        if (font != null)
            label.font = font;
        return go.GetComponent<Button>();
    }
}
