using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Adds a privacy policy button to the authored Settings dialog and a readable in-app policy panel.
/// </summary>
public class PrivacyMenuUi : MonoBehaviour
{
    const string ButtonName = "PrivacyButton";
    const string DialogName = "PrivacyDialog";

    [SerializeField] TextMeshProUGUI styleSource;
    [SerializeField] RectTransform settingsDialog;
    [SerializeField] RectTransform closeButton;

    GameObject privacyDialog;
    TextMeshProUGUI titleLabel;
    TextMeshProUGUI bodyLabel;
    TextMeshProUGUI openHostedLabel;
    TextMeshProUGUI closeLabel;
    Button openHostedButton;
    GameObject settingsRoot;

    public void Configure(TextMeshProUGUI source, RectTransform dialog, RectTransform close)
    {
        styleSource = source;
        settingsDialog = dialog;
        closeButton = close;
        EnsureUi();
        RefreshLabels();
    }

    void OnEnable()
    {
        if (settingsDialog == null)
            return;

        EnsureUi();
        RefreshLabels();
    }

    public void OpenPrivacy()
    {
        EnsureUi();
        RefreshLabels();
        if (privacyDialog == null)
            return;

        if (settingsDialog != null)
        {
            settingsRoot = settingsDialog.gameObject;
            settingsRoot.SetActive(false);
        }

        privacyDialog.SetActive(true);
        privacyDialog.transform.SetAsLastSibling();

        var pointer = FindFirstObjectByType<UIPointer>();
        if (pointer != null)
            pointer.BringToFront();
    }

    public void ClosePrivacy()
    {
        if (privacyDialog != null)
            privacyDialog.SetActive(false);

        if (settingsRoot != null)
        {
            settingsRoot.SetActive(true);
            settingsRoot.transform.SetAsLastSibling();
        }

        var pointer = FindFirstObjectByType<UIPointer>();
        if (pointer != null)
            pointer.BringToFront();
    }

    public void OpenHostedPolicy()
    {
        if (!string.IsNullOrEmpty(PrivacyPolicyContent.HostedUrl))
            Application.OpenURL(PrivacyPolicyContent.HostedUrl);
    }

    public void RefreshLabels()
    {
        var buttonLabel = FindPrivacyButtonLabel();
        if (buttonLabel != null)
            buttonLabel.text = LocalizationService.T("Privacidade");
        if (titleLabel != null)
            titleLabel.text = PrivacyPolicyContent.Title;
        if (bodyLabel != null)
            bodyLabel.text = PrivacyPolicyContent.Body;
        if (openHostedLabel != null)
            openHostedLabel.text = LocalizationService.T("Abrir política online");
        if (closeLabel != null)
            closeLabel.text = LocalizationService.T("Fechar");
        if (openHostedButton != null)
            openHostedButton.gameObject.SetActive(!string.IsNullOrEmpty(PrivacyPolicyContent.HostedUrl));
    }

    void EnsureUi()
    {
        if (settingsDialog == null)
            return;

        if (styleSource == null)
            styleSource = settingsDialog.GetComponentInChildren<TextMeshProUGUI>(true);

        EnsurePrivacyButton();
        EnsurePrivacyDialog();
    }

    void EnsurePrivacyButton()
    {
        Transform existing = settingsDialog.Find(ButtonName);
        if (existing != null)
        {
            var existingButton = existing.GetComponent<Button>();
            if (existingButton != null)
            {
                existingButton.onClick.RemoveListener(OpenPrivacy);
                existingButton.onClick.AddListener(OpenPrivacy);
            }
            return;
        }

        if (settingsDialog.sizeDelta.y < 1040f)
            settingsDialog.sizeDelta = new Vector2(settingsDialog.sizeDelta.x, 1040f);

        if (closeButton != null)
            closeButton.anchoredPosition = new Vector2(closeButton.anchoredPosition.x, -440f);

        var buttonGo = CreateUiObject(ButtonName, settingsDialog);
        var rect = buttonGo.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, -320f);
        rect.sizeDelta = new Vector2(620f, 70f);

        var image = buttonGo.AddComponent<Image>();
        image.color = new Color(0f, 0f, 0f, 0.15686275f);
        image.raycastTarget = true;

        var button = buttonGo.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(OpenPrivacy);

        var uiButton = buttonGo.AddComponent<UIButton>();
        uiButton.SetPointerAnchor(null, new Vector3(365f, -310f, 0f), new Vector3(0f, 180f, -90f));

        var label = CreateLabel("PrivacyLabel", buttonGo.transform, 32f, FontStyles.Bold | FontStyles.Italic);
        Stretch(label.rectTransform);
        label.alignment = TextAlignmentOptions.Center;
        label.text = LocalizationService.T("Privacidade");
        label.color = Color.black;
    }

    void EnsurePrivacyDialog()
    {
        Transform canvas = settingsDialog.parent;
        if (canvas == null)
            return;

        Transform existing = canvas.Find(DialogName);
        if (existing != null)
        {
            privacyDialog = existing.gameObject;
            CacheDialogLabels();
            return;
        }

        privacyDialog = CreateUiObject(DialogName, canvas);
        var rect = privacyDialog.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, 9.48f);
        rect.sizeDelta = new Vector2(725f, 940f);

        var canvasComp = privacyDialog.AddComponent<Canvas>();
        canvasComp.overrideSorting = true;
        canvasComp.sortingOrder = 60;
        privacyDialog.AddComponent<GraphicRaycaster>();

        var image = privacyDialog.AddComponent<Image>();
        var settingsImage = settingsDialog.GetComponent<Image>();
        if (settingsImage != null)
        {
            image.sprite = settingsImage.sprite;
            image.color = settingsImage.color;
            image.type = settingsImage.type;
        }
        else
        {
            image.color = new Color(0.925f, 0.925f, 0.925f, 1f);
        }

        titleLabel = CreateLabel("PrivacyTitle", privacyDialog.transform, 36f, FontStyles.Bold);
        var titleRect = titleLabel.rectTransform;
        titleRect.anchorMin = new Vector2(0.5f, 1f);
        titleRect.anchorMax = new Vector2(0.5f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0f, -28f);
        titleRect.sizeDelta = new Vector2(640f, 56f);
        titleLabel.alignment = TextAlignmentOptions.Center;
        titleLabel.color = Color.black;

        var scrollGo = CreateUiObject("PrivacyScroll", privacyDialog.transform);
        var scrollRectTransform = scrollGo.GetComponent<RectTransform>();
        scrollRectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        scrollRectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        scrollRectTransform.pivot = new Vector2(0.5f, 0.5f);
        scrollRectTransform.anchoredPosition = new Vector2(0f, 40f);
        scrollRectTransform.sizeDelta = new Vector2(640f, 620f);
        var scroll = scrollGo.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;

        var viewport = CreateUiObject("Viewport", scrollGo.transform);
        Stretch(viewport.GetComponent<RectTransform>());
        viewport.AddComponent<RectMask2D>();
        var viewportImage = viewport.AddComponent<Image>();
        viewportImage.color = new Color(1f, 1f, 1f, 0.02f);

        var content = CreateUiObject("Content", viewport.transform);
        var contentRect = content.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.anchoredPosition = Vector2.zero;
        contentRect.sizeDelta = new Vector2(0f, 900f);

        bodyLabel = CreateLabel("PrivacyBody", content.transform, 24f, FontStyles.Normal);
        var bodyRect = bodyLabel.rectTransform;
        bodyRect.anchorMin = new Vector2(0f, 1f);
        bodyRect.anchorMax = new Vector2(1f, 1f);
        bodyRect.pivot = new Vector2(0.5f, 1f);
        bodyRect.anchoredPosition = Vector2.zero;
        bodyRect.sizeDelta = new Vector2(-24f, 900f);
        bodyLabel.alignment = TextAlignmentOptions.TopLeft;
        bodyLabel.color = Color.black;
        bodyLabel.textWrappingMode = TextWrappingModes.Normal;
        bodyLabel.overflowMode = TextOverflowModes.Overflow;

        scroll.viewport = viewport.GetComponent<RectTransform>();
        scroll.content = contentRect;

        openHostedButton = CreateDialogButton("OpenHostedPolicy", privacyDialog.transform, new Vector2(0f, -330f), OpenHostedPolicy);
        openHostedLabel = openHostedButton.GetComponentInChildren<TextMeshProUGUI>();

        var close = CreateDialogButton("PrivacyClose", privacyDialog.transform, new Vector2(0f, -410f), ClosePrivacy);
        closeLabel = close.GetComponentInChildren<TextMeshProUGUI>();

        var dialog = privacyDialog.AddComponent<MenuDialog>();
        dialog.Setup(null, close, true);

        privacyDialog.SetActive(false);
    }

    Button CreateDialogButton(string name, Transform parent, Vector2 position, UnityEngine.Events.UnityAction onClick)
    {
        var go = CreateUiObject(name, parent);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(620f, 70f);

        var image = go.AddComponent<Image>();
        image.color = new Color(0f, 0f, 0f, 0.15686275f);
        var button = go.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(onClick);
        go.AddComponent<UIButton>().SetPointerAnchor(null, new Vector3(365f, position.y - 10f, 0f), new Vector3(0f, 180f, -90f));

        var label = CreateLabel(name + "Label", go.transform, 30f, FontStyles.Bold | FontStyles.Italic);
        Stretch(label.rectTransform);
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.black;
        return button;
    }

    TextMeshProUGUI CreateLabel(string name, Transform parent, float size, FontStyles style)
    {
        var go = CreateUiObject(name, parent);
        var label = go.AddComponent<TextMeshProUGUI>();
        if (styleSource != null)
        {
            label.font = styleSource.font;
            label.fontSharedMaterial = styleSource.fontSharedMaterial;
        }
        label.fontSize = size;
        label.fontStyle = style;
        label.raycastTarget = false;
        return label;
    }

    TextMeshProUGUI FindPrivacyButtonLabel()
    {
        if (settingsDialog == null)
            return null;
        Transform button = settingsDialog.Find(ButtonName);
        return button != null ? button.GetComponentInChildren<TextMeshProUGUI>(true) : null;
    }

    void CacheDialogLabels()
    {
        if (privacyDialog == null)
            return;
        titleLabel = FindLabel(privacyDialog.transform, "PrivacyTitle");
        bodyLabel = FindLabel(privacyDialog.transform, "PrivacyBody");
        openHostedLabel = FindLabel(privacyDialog.transform, "OpenHostedPolicyLabel");
        closeLabel = FindLabel(privacyDialog.transform, "PrivacyCloseLabel");
        Transform hosted = privacyDialog.transform.Find("OpenHostedPolicy");
        openHostedButton = hosted != null ? hosted.GetComponent<Button>() : null;
    }

    static TextMeshProUGUI FindLabel(Transform root, string name)
    {
        Transform child = root.Find(name);
        if (child != null)
            return child.GetComponent<TextMeshProUGUI>();

        var labels = root.GetComponentsInChildren<TextMeshProUGUI>(true);
        for (int i = 0; i < labels.Length; i++)
        {
            if (labels[i] != null && labels[i].name == name)
                return labels[i];
        }
        return null;
    }

    static GameObject CreateUiObject(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        return go;
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
