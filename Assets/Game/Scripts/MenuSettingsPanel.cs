using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Main menu difficulty and language controls. Builds an Options journal button
/// and a dialog that matches Controls/Credits styling (paper + hand highlight).
/// </summary>
public class MenuSettingsPanel : MonoBehaviour
{
    const string OtherGamesUrl = "https://linktr.ee/codeitstudio";
    static readonly Color SlipInk = new Color(0f, 0f, 0f, 0.75f);
    static readonly Color PaperTint = new Color(0.925f, 0.925f, 0.925f, 1f);
    static readonly Vector3 DefaultPointerRot = new Vector3(0f, 180f, -90f);

    static MenuSettingsPanel instance;

    MenuDialog dialog;
    Button optionsButton;
    TextMeshProUGUI easyLabel;
    TextMeshProUGUI mediumLabel;
    TextMeshProUGUI hardLabel;
    TextMeshProUGUI chaosLabel;
    TextMeshProUGUI ptLabel;
    TextMeshProUGUI enLabel;
    UIPointer handPointer;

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
        hostRect.SetAsLastSibling();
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

    static UIPointer FindHandPointer()
    {
        var pointers = Object.FindObjectsByType<UIPointer>(FindObjectsInactive.Include);
        for (int i = 0; i < pointers.Length; i++)
        {
            if (pointers[i] != null && pointers[i].name == "HandPointer")
                return pointers[i];
        }
        return pointers.Length > 0 ? pointers[0] : null;
    }

    void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    void Build(Canvas canvas)
    {
        TMP_FontAsset font = FindFont();
        handPointer = FindHandPointer();
        RestyleSidePanel(canvas.transform, font);
        optionsButton = EnsureOptionsJournalButton(canvas.transform, font);
        BuildSettingsDialog(canvas.transform, font);
        FitJournalForFiveButtons(canvas.transform);
        WireJournalNavigation(canvas.transform);
        transform.SetAsLastSibling();
        if (handPointer != null)
            handPointer.transform.SetAsLastSibling();
    }

    void RestyleSidePanel(Transform canvas, TMP_FontAsset font)
    {
        Transform side = canvas.Find("Controls");
        if (side == null)
            return;

        // Shrink + crop the empty header so the slip hugs the content.
        var sideRect = side as RectTransform;
        if (sideRect != null)
        {
            sideRect.sizeDelta = new Vector2(400f, 360f);
            sideRect.anchoredPosition = new Vector2(sideRect.anchoredPosition.x, 20f);
        }
        CropSidePaperHeader(side);

        Transform left = side.Find("Left");
        if (left != null)
            left.gameObject.SetActive(false);

        var logo = side.Find("MnC Logo") as RectTransform;
        if (logo != null)
        {
            logo.anchorMin = new Vector2(0.5f, 0f);
            logo.anchorMax = new Vector2(0.5f, 0f);
            logo.pivot = new Vector2(0.5f, 0.5f);
            logo.anchoredPosition = new Vector2(0f, 100f);
            logo.sizeDelta = new Vector2(180f, 180f);
        }

        Transform right = side.Find("Right");
        if (right == null)
            return;

        var rightRect = right as RectTransform;
        if (rightRect != null)
        {
            rightRect.anchorMin = new Vector2(0.5f, 1f);
            rightRect.anchorMax = new Vector2(0.5f, 1f);
            rightRect.pivot = new Vector2(0.5f, 1f);
            // Just under the cropped header, above the logo.
            rightRect.anchoredPosition = new Vector2(0f, -55f);
            rightRect.sizeDelta = new Vector2(340f, 100f);
            rightRect.localRotation = Quaternion.identity;
            rightRect.localScale = Vector3.one;
        }

        Transform hand = right.Find("Image");
        if (hand != null)
            hand.gameObject.SetActive(false);

        Transform inactiveHand = right.Find("Image_2");
        if (inactiveHand != null)
            inactiveHand.gameObject.SetActive(false);

        var text = right.Find("Text")?.GetComponent<TextMeshProUGUI>();
        if (text != null)
        {
            text.text = LocalizationService.T("Conheça\noutros jogos");
            text.color = SlipInk;
            text.enableAutoSizing = false;
            text.fontSize = 30f;
            text.alignment = TextAlignmentOptions.Center;
            text.horizontalAlignment = HorizontalAlignmentOptions.Center;
            text.verticalAlignment = VerticalAlignmentOptions.Middle;
            text.textWrappingMode = TextWrappingModes.Normal;
            if (font != null)
                text.font = font;

            var textRect = text.rectTransform;
            textRect.localRotation = Quaternion.identity;
            textRect.localScale = Vector3.one;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.pivot = new Vector2(0.5f, 0.5f);
            textRect.offsetMin = new Vector2(12f, 8f);
            textRect.offsetMax = new Vector2(-12f, -8f);
            textRect.anchoredPosition = Vector2.zero;
            textRect.sizeDelta = Vector2.zero;
        }

        var image = right.GetComponent<Image>();
        if (image != null)
        {
            image.sprite = null;
            image.type = Image.Type.Simple;
            image.raycastTarget = true;
            image.color = Color.black;
        }

        var button = right.GetComponent<Button>();
        if (button == null)
            button = right.gameObject.AddComponent<Button>();

        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = JournalColorBlock();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OpenOtherGames);
        button.interactable = true;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
    }

    Button EnsureOptionsJournalButton(Transform canvas, TMP_FontAsset font)
    {
        Transform journal = canvas.Find("Journal");
        if (journal == null)
            return null;

        Transform existing = journal.Find("Options");
        if (existing != null)
        {
            var existingBtn = existing.GetComponent<Button>();
            WireOptionsOpen(existingBtn);
            return existingBtn;
        }

        Transform template = journal.Find("Credits") ?? journal.Find("Controls") ?? journal.Find("ExitGame");
        if (template == null)
            return null;

        GameObject clone = Object.Instantiate(template.gameObject, journal, false);
        clone.name = "Options";
        clone.transform.SetSiblingIndex(Mathf.Max(0, journal.Find("ExitGame") != null
            ? journal.Find("ExitGame").GetSiblingIndex()
            : journal.childCount - 1));

        var title = clone.transform.Find("Title")?.GetComponent<TextMeshProUGUI>();
        if (title != null)
        {
            title.text = LocalizationService.T("Opções");
            if (font != null)
                title.font = font;
        }

        var button = clone.GetComponent<Button>();
        if (button != null)
            WireOptionsOpen(button);

        var uiButton = clone.GetComponent<UIButton>();
        if (uiButton != null && handPointer != null)
        {
            // Placeholder; refreshed after layout + when selected via computed anchor.
            uiButton.SetPointerAnchor(handPointer, new Vector3(-150f, -80f, 0f), DefaultPointerRot);
        }

        return button;
    }

    void WireOptionsOpen(Button button)
    {
        if (button == null)
            return;
        // Replace persistent inspector calls from the cloned Credits/Controls button.
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(() =>
        {
            if (dialog != null)
                dialog.Toggle();
        });
    }

    void FitJournalForFiveButtons(Transform canvas)
    {
        Transform journal = canvas.Find("Journal");
        if (journal == null)
            return;

        var vlg = journal.GetComponent<VerticalLayoutGroup>();
        if (vlg != null)
        {
            vlg.spacing = 8f;
            var pad = vlg.padding;
            // TitleJournal bakes the masthead + rule into the top ~280px of the sprite.
            pad.top = 300;
            pad.bottom = 6;
            vlg.padding = pad;
        }

        for (int i = 0; i < journal.childCount; i++)
        {
            var child = journal.GetChild(i) as RectTransform;
            if (child == null)
                continue;
            if (child.GetComponent<Button>() == null)
                continue;
            child.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 110f);
            var le = child.GetComponent<LayoutElement>();
            if (le == null)
                le = child.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 110f;
            le.minHeight = 110f;
        }

        RefreshJournalPointerAnchors(journal);
    }

    void RefreshJournalPointerAnchors(Transform journal)
    {
        if (handPointer == null)
            return;

        // Approximate hand positions for five evenly spaced journal rows.
        float[] y = { 250f, 100f, -50f, -200f, -350f };
        int index = 0;
        for (int i = 0; i < journal.childCount; i++)
        {
            var child = journal.GetChild(i);
            var ui = child.GetComponent<UIButton>();
            if (ui == null)
                continue;
            float py = index < y.Length ? y[index] : -350f - (index - 4) * 150f;
            ui.SetPointerAnchor(handPointer, new Vector3(-150f, py, 0f), new Vector3(0f, 180f, -88.25f));
            index++;
        }
    }

    void WireJournalNavigation(Transform canvas)
    {
        Transform journal = canvas.Find("Journal");
        if (journal == null)
            return;

        Button start = journal.Find("StartGame")?.GetComponent<Button>();
        Button controls = journal.Find("Controls")?.GetComponent<Button>();
        Button credits = journal.Find("Credits")?.GetComponent<Button>();
        Button options = journal.Find("Options")?.GetComponent<Button>();
        Button exit = journal.Find("ExitGame")?.GetComponent<Button>();

        SetVerticalNav(start, null, controls);
        SetVerticalNav(controls, start, credits);
        SetVerticalNav(credits, controls, options);
        SetVerticalNav(options, credits, exit);
        SetVerticalNav(exit, options, null);
    }

    static void SetVerticalNav(Button button, Selectable up, Selectable down)
    {
        if (button == null)
            return;
        button.navigation = new Navigation
        {
            mode = Navigation.Mode.Explicit,
            selectOnUp = up,
            selectOnDown = down,
            selectOnLeft = null,
            selectOnRight = null
        };
    }

    void BuildSettingsDialog(Transform canvas, TMP_FontAsset font)
    {
        Transform existing = canvas.Find("SettingsDialog");
        if (existing != null)
            Destroy(existing.gameObject);

        Sprite paper = FindPaperSprite(canvas);
        var dialogGo = new GameObject("SettingsDialog", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Shadow));
        dialogGo.transform.SetParent(canvas, false);
        var dialogRect = dialogGo.GetComponent<RectTransform>();
        dialogRect.anchorMin = new Vector2(0.5f, 0.5f);
        dialogRect.anchorMax = new Vector2(0.5f, 0.5f);
        dialogRect.pivot = new Vector2(0.5f, 0.5f);
        dialogRect.sizeDelta = new Vector2(725f, 940f);
        dialogRect.anchoredPosition = new Vector2(0f, 9.48f);

        var dialogImage = dialogGo.GetComponent<Image>();
        dialogImage.sprite = paper;
        dialogImage.type = Image.Type.Simple;
        dialogImage.color = PaperTint;
        dialogImage.raycastTarget = true;

        var shadow = dialogGo.GetComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.7f);
        shadow.effectDistance = new Vector2(4f, -4f);

        CreateSectionLabel(dialogGo.transform, "DifficultyTitle", LocalizationService.T("Dificuldade"), font, new Vector2(0f, 320f), 36f);

        easyLabel = CreateDialogChoice(dialogGo.transform, "EasyButton", LocalizationService.T("Fácil"), font, new Vector2(-155f, 220f), new Vector2(300f, 80f));
        mediumLabel = CreateDialogChoice(dialogGo.transform, "MediumButton", LocalizationService.T("Média"), font, new Vector2(155f, 220f), new Vector2(300f, 80f));
        hardLabel = CreateDialogChoice(dialogGo.transform, "HardButton", LocalizationService.T("Difícil"), font, new Vector2(-155f, 120f), new Vector2(300f, 80f));
        chaosLabel = CreateDialogChoice(dialogGo.transform, "ChaosButton", LocalizationService.T("Caos"), font, new Vector2(155f, 120f), new Vector2(300f, 80f));

        WireChoice(easyLabel, () => SelectDifficulty(DifficultyMode.Easy));
        WireChoice(mediumLabel, () => SelectDifficulty(DifficultyMode.Medium));
        WireChoice(hardLabel, () => SelectDifficulty(DifficultyMode.Hard));
        WireChoice(chaosLabel, () => SelectDifficulty(DifficultyMode.Chaos));

        CreateSectionLabel(dialogGo.transform, "LanguageTitle", LocalizationService.T("Idioma"), font, new Vector2(0f, 20f), 36f);

        ptLabel = CreateDialogChoice(dialogGo.transform, "PortugueseButton", LocalizationService.T("Português (Brasil)"), font, new Vector2(0f, -70f), new Vector2(620f, 80f));
        enLabel = CreateDialogChoice(dialogGo.transform, "EnglishButton", LocalizationService.T("Inglês"), font, new Vector2(0f, -165f), new Vector2(620f, 80f));
        WireChoice(ptLabel, () => SelectLanguage(LocalizationCatalog.Portuguese));
        WireChoice(enLabel, () => SelectLanguage(LocalizationCatalog.English));

        Button close = CreateDialogClose(dialogGo.transform, LocalizationService.T("Fechar"), font, new Vector2(0f, -320f), new Vector2(620f, 90f));
        close.onClick.AddListener(() => dialog.Close());

        // Keep the options paper above the journal/side slips while open.
        var overlayCanvas = dialogGo.AddComponent<Canvas>();
        overlayCanvas.overrideSorting = true;
        overlayCanvas.sortingOrder = 50;
        dialogGo.AddComponent<GraphicRaycaster>();

        dialog = dialogGo.AddComponent<MenuDialog>();
        dialog.Setup(optionsButton, close, allowInternalNav: true);

        WireDialogNavigation(
            easyLabel.transform.parent.GetComponent<Button>(),
            mediumLabel.transform.parent.GetComponent<Button>(),
            hardLabel.transform.parent.GetComponent<Button>(),
            chaosLabel.transform.parent.GetComponent<Button>(),
            ptLabel.transform.parent.GetComponent<Button>(),
            enLabel.transform.parent.GetComponent<Button>(),
            close);

        dialogGo.SetActive(false);
        RefreshSelection();
    }

    void WireDialogNavigation(Button easy, Button medium, Button hard, Button chaos, Button pt, Button en, Button close)
    {
        SetNav(easy, left: null, right: medium, up: null, down: hard);
        SetNav(medium, left: easy, right: null, up: null, down: chaos);
        SetNav(hard, left: null, right: chaos, up: easy, down: pt);
        SetNav(chaos, left: hard, right: null, up: medium, down: en);
        SetNav(pt, left: null, right: null, up: hard, down: en);
        SetNav(en, left: null, right: null, up: pt, down: close);
        SetNav(close, left: null, right: null, up: en, down: null);
    }

    static void SetNav(Button button, Selectable left, Selectable right, Selectable up, Selectable down)
    {
        if (button == null)
            return;
        button.navigation = new Navigation
        {
            mode = Navigation.Mode.Explicit,
            selectOnLeft = left,
            selectOnRight = right,
            selectOnUp = up,
            selectOnDown = down
        };
    }

    TextMeshProUGUI CreateDialogChoice(Transform parent, string name, string text, TMP_FontAsset font, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(UIButton));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        var image = go.GetComponent<Image>();
        image.color = Color.black;
        image.raycastTarget = true;

        var button = go.GetComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = JournalColorBlock();

        var labelGo = new GameObject("Label", typeof(RectTransform));
        labelGo.transform.SetParent(go.transform, false);
        var labelRect = labelGo.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        var label = labelGo.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = 30f;
        label.fontStyle = FontStyles.Bold | FontStyles.Italic;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.black;
        label.raycastTarget = false;
        if (font != null)
            label.font = font;

        var ui = go.GetComponent<UIButton>();
        if (handPointer != null)
        {
            // Hand points left, so it sits to the right of the option.
            Vector3 pointerPos = new Vector3(position.x + size.x * 0.5f + 55f, position.y - 10f, 0f);
            ui.SetPointerAnchor(handPointer, pointerPos, DefaultPointerRot);
        }

        return label;
    }

    Button CreateDialogClose(Transform parent, string text, TMP_FontAsset font, Vector2 position, Vector2 size)
    {
        var go = new GameObject("Close", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(UIButton));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        var image = go.GetComponent<Image>();
        image.color = Color.black;
        image.raycastTarget = true;

        var button = go.GetComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = JournalColorBlock();

        var labelGo = new GameObject("Text", typeof(RectTransform));
        labelGo.transform.SetParent(go.transform, false);
        var labelRect = labelGo.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        var label = labelGo.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = 32f;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.black;
        label.raycastTarget = false;
        if (font != null)
            label.font = font;

        var ui = go.GetComponent<UIButton>();
        if (handPointer != null)
            ui.SetPointerAnchor(handPointer, new Vector3(position.x + size.x * 0.5f + 55f, position.y - 10f, 0f), DefaultPointerRot);

        return button;
    }

    static void CreateSectionLabel(Transform parent, string name, string text, TMP_FontAsset font, Vector2 position, float size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(560f, 50f);
        rect.anchoredPosition = position;
        var label = go.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.fontStyle = FontStyles.Bold | FontStyles.Italic;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.black;
        label.raycastTarget = false;
        if (font != null)
            label.font = font;
    }

    static void WireChoice(TextMeshProUGUI label, UnityEngine.Events.UnityAction onClick)
    {
        if (label == null)
            return;
        var button = label.transform.parent.GetComponent<Button>();
        if (button == null)
            return;
        button.onClick.AddListener(onClick);
    }

    static ColorBlock JournalColorBlock()
    {
        return new ColorBlock
        {
            normalColor = new Color(0f, 0f, 0f, 0.15f),
            highlightedColor = new Color(0f, 0f, 0f, 0.22f),
            pressedColor = new Color(0f, 0f, 0f, 0.30f),
            selectedColor = new Color(0f, 0f, 0f, 0.28f),
            disabledColor = new Color(0f, 0f, 0f, 0f),
            colorMultiplier = 1f,
            fadeDuration = 0.1f
        };
    }

    static Sprite FindPaperSprite(Transform canvas)
    {
        Transform credits = canvas.Find("CreditsDialog");
        if (credits != null)
        {
            var img = credits.GetComponent<Image>();
            if (img != null && img.sprite != null)
                return img.sprite;
        }

        Transform journal = canvas.Find("Journal");
        if (journal != null)
        {
            var img = journal.GetComponent<Image>();
            if (img != null && img.sprite != null)
                return img.sprite;
        }

        return null;
    }

    void CropSidePaperHeader(Transform side)
    {
        Transform oldCover = side.Find("SideTitleCover");
        if (oldCover != null)
            Destroy(oldCover.gameObject);

        var hostImage = side.GetComponent<Image>();
        if (hostImage == null)
            return;

        if (side.GetComponent<RectMask2D>() == null)
            side.gameObject.AddComponent<RectMask2D>();

        Transform existing = side.Find("PaperBg");
        if (existing != null)
            Destroy(existing.gameObject);

        // Move the paper graphic up so the empty Controls header is clipped by the mask.
        var bg = new GameObject("PaperBg", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        bg.transform.SetParent(side, false);
        bg.transform.SetAsFirstSibling();
        var bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = new Vector2(0f, -30f);
        bgRect.offsetMax = new Vector2(0f, 160f);
        var bgImage = bg.GetComponent<Image>();
        bgImage.sprite = hostImage.sprite;
        bgImage.color = hostImage.color;
        bgImage.type = hostImage.type;
        bgImage.raycastTarget = false;

        hostImage.enabled = false;
        hostImage.raycastTarget = false;
    }

    static void OpenOtherGames()
    {
        Application.OpenURL(OtherGamesUrl);
    }

    void SelectDifficulty(DifficultyMode mode)
    {
        GameDifficulty.Set(mode);
        RefreshSelection();
    }

    void SelectLanguage(string language)
    {
        LocalizationService.SetLanguage(language);
        RefreshLocalizedLabels();
        RefreshSelection();
    }

    void RefreshLocalizedLabels()
    {
        if (easyLabel != null) easyLabel.text = LocalizationService.T("Fácil");
        if (mediumLabel != null) mediumLabel.text = LocalizationService.T("Média");
        if (hardLabel != null) hardLabel.text = LocalizationService.T("Difícil");
        if (chaosLabel != null) chaosLabel.text = LocalizationService.T("Caos");
        if (ptLabel != null) ptLabel.text = LocalizationService.T("Português (Brasil)");
        if (enLabel != null) enLabel.text = LocalizationService.T("Inglês");

        if (dialog != null)
        {
            var diff = dialog.transform.Find("DifficultyTitle")?.GetComponent<TextMeshProUGUI>();
            if (diff != null) diff.text = LocalizationService.T("Dificuldade");
            var lang = dialog.transform.Find("LanguageTitle")?.GetComponent<TextMeshProUGUI>();
            if (lang != null) lang.text = LocalizationService.T("Idioma");
            var close = dialog.transform.Find("Close/Text")?.GetComponent<TextMeshProUGUI>();
            if (close != null) close.text = LocalizationService.T("Fechar");
        }

        if (optionsButton != null)
        {
            var title = optionsButton.transform.Find("Title")?.GetComponent<TextMeshProUGUI>();
            if (title != null)
                title.text = LocalizationService.T("Opções");
        }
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
        label.color = selected ? new Color(0.55f, 0.22f, 0.08f, 1f) : Color.black;
        label.fontStyle = selected ? FontStyles.Bold | FontStyles.Underline : FontStyles.Bold;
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
}
