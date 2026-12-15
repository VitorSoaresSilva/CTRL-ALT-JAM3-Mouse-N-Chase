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
    const string OtherGamesUrl = "https://linktr.ee/codeitstudio";
    static readonly Color PaperCover = new Color(0.90f, 0.87f, 0.82f, 1f);
    static readonly Color SlipInk = new Color(0f, 0f, 0f, 0.75f);

    static MenuSettingsPanel instance;

    GameObject panel;
    TextMeshProUGUI easyLabel;
    TextMeshProUGUI mediumLabel;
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

    bool settingsBannerHidden;

    void OnDestroy()
    {
        SetSettingsOpen(false);
        if (instance == this)
            instance = null;
    }

    void Build(Canvas canvas)
    {
        TMP_FontAsset font = FindFont();
        RestyleSidePanel(canvas.transform, font);

        panel = new GameObject("SettingsPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(transform, false);
        var panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(560f, 430f);
        panelRect.anchoredPosition = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.08f, 0.08f, 0.1f, 0.94f);

        CreateLabel(panel.transform, "DifficultyTitle", "Dificuldade", font, new Vector2(0f, 150f), 32f);
        easyLabel = CreateButton(panel.transform, "EasyButton", "Fácil", font, new Vector2(0.5f, 0.5f), new Vector2(-195f, 90f), new Vector2(120f, 52f)).GetComponentInChildren<TextMeshProUGUI>();
        mediumLabel = CreateButton(panel.transform, "MediumButton", "Média", font, new Vector2(0.5f, 0.5f), new Vector2(-65f, 90f), new Vector2(120f, 52f)).GetComponentInChildren<TextMeshProUGUI>();
        hardLabel = CreateButton(panel.transform, "HardButton", "Difícil", font, new Vector2(0.5f, 0.5f), new Vector2(65f, 90f), new Vector2(120f, 52f)).GetComponentInChildren<TextMeshProUGUI>();
        chaosLabel = CreateButton(panel.transform, "ChaosButton", "Caos", font, new Vector2(0.5f, 0.5f), new Vector2(195f, 90f), new Vector2(120f, 52f)).GetComponentInChildren<TextMeshProUGUI>();
        easyLabel.transform.parent.GetComponent<Button>().onClick.AddListener(() => SelectDifficulty(DifficultyMode.Easy));
        mediumLabel.transform.parent.GetComponent<Button>().onClick.AddListener(() => SelectDifficulty(DifficultyMode.Medium));
        hardLabel.transform.parent.GetComponent<Button>().onClick.AddListener(() => SelectDifficulty(DifficultyMode.Hard));
        chaosLabel.transform.parent.GetComponent<Button>().onClick.AddListener(() => SelectDifficulty(DifficultyMode.Chaos));

        CreateLabel(panel.transform, "LanguageTitle", "Idioma", font, new Vector2(0f, 10f), 32f);
        ptLabel = CreateButton(panel.transform, "PortugueseButton", "Português (Brasil)", font, new Vector2(0.5f, 0.5f), new Vector2(0f, -50f), new Vector2(320f, 52f)).GetComponentInChildren<TextMeshProUGUI>();
        enLabel = CreateButton(panel.transform, "EnglishButton", "English", font, new Vector2(0.5f, 0.5f), new Vector2(0f, -115f), new Vector2(320f, 52f)).GetComponentInChildren<TextMeshProUGUI>();
        ptLabel.transform.parent.GetComponent<Button>().onClick.AddListener(() => SelectLanguage(LocalizationCatalog.Portuguese));
        enLabel.transform.parent.GetComponent<Button>().onClick.AddListener(() => SelectLanguage(LocalizationCatalog.English));

        Button close = CreateButton(panel.transform, "CloseSettingsButton", "Fechar", font, new Vector2(0.5f, 0.5f), new Vector2(0f, -175f), new Vector2(180f, 48f));
        close.onClick.AddListener(() => SetSettingsOpen(false));

        panel.SetActive(false);
        RefreshSelection();
        transform.SetAsLastSibling();
    }

    void RestyleSidePanel(Transform canvas, TMP_FontAsset font)
    {
        Transform side = canvas.Find("Controls");
        if (side == null)
            return;

        ReplaceTitle(side, font);
        WireSideRow(side.Find("Left"), "Configurações", font, TogglePanel);
        WireSideRow(side.Find("Right"), "Conheça\noutros jogos", font, OpenOtherGames);
    }

    void ReplaceTitle(Transform side, TMP_FontAsset font)
    {
        Transform existing = side.Find("SideTitleCover");
        if (existing != null)
            Destroy(existing.gameObject);

        var cover = new GameObject("SideTitleCover", typeof(RectTransform), typeof(Image));
        cover.transform.SetParent(side, false);
        cover.transform.SetAsLastSibling();
        var coverRect = cover.GetComponent<RectTransform>();
        coverRect.anchorMin = new Vector2(0.5f, 1f);
        coverRect.anchorMax = new Vector2(0.5f, 1f);
        coverRect.pivot = new Vector2(0.5f, 1f);
        coverRect.anchoredPosition = new Vector2(0f, -12f);
        coverRect.sizeDelta = new Vector2(360f, 78f);
        cover.GetComponent<Image>().color = PaperCover;
        cover.GetComponent<Image>().raycastTarget = false;

        var titleGo = new GameObject("Title", typeof(RectTransform));
        titleGo.transform.SetParent(cover.transform, false);
        var titleRect = titleGo.GetComponent<RectTransform>();
        titleRect.anchorMin = Vector2.zero;
        titleRect.anchorMax = Vector2.one;
        titleRect.offsetMin = Vector2.zero;
        titleRect.offsetMax = Vector2.zero;
        var title = titleGo.AddComponent<TextMeshProUGUI>();
        title.text = "Opções";
        title.fontSize = 40f;
        title.fontStyle = FontStyles.Bold | FontStyles.Italic;
        title.alignment = TextAlignmentOptions.Center;
        title.color = Color.black;
        title.raycastTarget = false;
        if (font != null)
            title.font = font;
    }

    void WireSideRow(Transform row, string label, TMP_FontAsset font, UnityEngine.Events.UnityAction onClick)
    {
        if (row == null)
            return;

        Transform hand = row.Find("Image");
        if (hand != null)
            hand.gameObject.SetActive(false);

        Transform inactiveHand = row.Find("Image_2");
        if (inactiveHand != null)
            inactiveHand.gameObject.SetActive(false);

        var text = row.Find("Text")?.GetComponent<TextMeshProUGUI>();
        if (text != null)
        {
            text.text = label;
            text.color = SlipInk;
            text.enableAutoSizing = false;
            text.fontSize = label.IndexOf('\n') >= 0 ? 30f : 34f;
            if (font != null)
                text.font = font;
        }

        var image = row.GetComponent<Image>();
        if (image != null)
            image.raycastTarget = true;

        var button = row.GetComponent<Button>();
        if (button == null)
            button = row.gameObject.AddComponent<Button>();

        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = new ColorBlock
        {
            normalColor = new Color(0f, 0f, 0f, 0.16f),
            highlightedColor = new Color(0f, 0f, 0f, 0.24f),
            pressedColor = new Color(0f, 0f, 0f, 0.32f),
            selectedColor = new Color(0f, 0f, 0f, 0.24f),
            disabledColor = new Color(0f, 0f, 0f, 0f),
            colorMultiplier = 1f,
            fadeDuration = 0.1f
        };
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(onClick);
        button.interactable = true;
    }

    static void OpenOtherGames()
    {
        Application.OpenURL(OtherGamesUrl);
    }

    void TogglePanel()
    {
        if (panel == null)
            return;
        SetSettingsOpen(!panel.activeSelf);
        RefreshSelection();
        transform.SetAsLastSibling();
    }

    void SetSettingsOpen(bool open)
    {
        if (panel != null)
            panel.SetActive(open);

        if (open == settingsBannerHidden)
            return;

        settingsBannerHidden = open;
        if (open)
            AdManager.PushMenuOverlay();
        else
            AdManager.PopMenuOverlay();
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
        SetSelected(mediumLabel, GameDifficulty.Current == DifficultyMode.Medium);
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
