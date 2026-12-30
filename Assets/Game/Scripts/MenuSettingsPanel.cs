using TMPro;
using UnityEngine;

/// <summary>
/// Difficulty, language and graphics quality for the authored MainMenu SettingsDialog.
/// Hierarchy lives in the scene; this component only wires selection/refresh.
/// </summary>
public class MenuSettingsPanel : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI easyLabel;
    [SerializeField] TextMeshProUGUI mediumLabel;
    [SerializeField] TextMeshProUGUI hardLabel;
    [SerializeField] TextMeshProUGUI chaosLabel;
    [SerializeField] TextMeshProUGUI ptLabel;
    [SerializeField] TextMeshProUGUI enLabel;
    [SerializeField] TextMeshProUGUI qualityLowLabel;
    [SerializeField] TextMeshProUGUI qualityMediumLabel;
    [SerializeField] TextMeshProUGUI qualityHighLabel;

    [SerializeField] TextMeshProUGUI difficultyTitle;
    [SerializeField] TextMeshProUGUI languageTitle;
    [SerializeField] TextMeshProUGUI qualityTitle;
    [SerializeField] TextMeshProUGUI closeLabel;
    [SerializeField] TextMeshProUGUI optionsTitle;

    PrivacyMenuUi privacyUi;

    void OnEnable()
    {
        EnsurePrivacyUi();
        RefreshSelection();
        RefreshLocalizedLabels();
    }

    public void SelectDifficultyInt(int mode)
    {
        SelectDifficulty((DifficultyMode)mode);
    }

    public void SelectDifficulty(DifficultyMode mode)
    {
        GameDifficulty.Set(mode);
        RefreshSelection();
    }

    public void SelectLanguage(string language)
    {
        LocalizationService.SetLanguage(language);
        RefreshLocalizedLabels();
        RefreshSelection();
    }

    public void SelectQualityInt(int level)
    {
        GameGraphicsQuality.Set(level);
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
        if (qualityLowLabel != null) qualityLowLabel.text = LocalizationService.T("Baixo");
        if (qualityMediumLabel != null) qualityMediumLabel.text = LocalizationService.T("Médio");
        if (qualityHighLabel != null) qualityHighLabel.text = LocalizationService.T("Alto");
        if (difficultyTitle != null) difficultyTitle.text = LocalizationService.T("Dificuldade");
        if (languageTitle != null) languageTitle.text = LocalizationService.T("Idioma");
        if (qualityTitle != null) qualityTitle.text = LocalizationService.T("Qualidade");
        if (closeLabel != null) closeLabel.text = LocalizationService.T("Fechar");
        if (optionsTitle != null) optionsTitle.text = LocalizationService.T("Opções");
        if (privacyUi != null) privacyUi.RefreshLabels();
    }

    void EnsurePrivacyUi()
    {
        privacyUi = GetComponent<PrivacyMenuUi>();
        if (privacyUi == null)
            privacyUi = gameObject.AddComponent<PrivacyMenuUi>();

        RectTransform closeRect = closeLabel != null ? closeLabel.rectTransform.parent as RectTransform : null;
        RectTransform dialog = closeRect != null ? closeRect.parent as RectTransform : transform as RectTransform;
        privacyUi.Configure(optionsTitle != null ? optionsTitle : closeLabel, dialog, closeRect);
    }

    void RefreshSelection()
    {
        GameDifficulty.Load();
        LocalizationService.LoadPreference();
        GameGraphicsQuality.Load();
        SetSelected(easyLabel, GameDifficulty.Current == DifficultyMode.Easy);
        SetSelected(mediumLabel, GameDifficulty.Current == DifficultyMode.Medium);
        SetSelected(hardLabel, GameDifficulty.Current == DifficultyMode.Hard);
        SetSelected(chaosLabel, GameDifficulty.Current == DifficultyMode.Chaos);
        SetSelected(ptLabel, LocalizationService.CurrentLanguage == LocalizationCatalog.Portuguese);
        SetSelected(enLabel, LocalizationService.CurrentLanguage == LocalizationCatalog.English);
        SetSelected(qualityLowLabel, GameGraphicsQuality.Current == GameGraphicsQuality.Low);
        SetSelected(qualityMediumLabel, GameGraphicsQuality.Current == GameGraphicsQuality.Medium);
        SetSelected(qualityHighLabel, GameGraphicsQuality.Current == GameGraphicsQuality.High);
    }

    static void SetSelected(TextMeshProUGUI label, bool selected)
    {
        if (label == null)
            return;
        label.color = selected ? new Color(0.55f, 0.22f, 0.08f, 1f) : Color.black;
        label.fontStyle = selected
            ? FontStyles.Bold | FontStyles.Underline
            : FontStyles.Bold | FontStyles.Italic;
    }
}
