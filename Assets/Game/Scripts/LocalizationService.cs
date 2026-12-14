using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Applies translation tables to UI text. No runtime translation service is used.
/// </summary>
public class LocalizationService : MonoBehaviour
{
    const string PrefKey = "GameLanguage";

    public static LocalizationService Instance { get; private set; }
    public static string CurrentLanguage { get; private set; } = LocalizationCatalog.Portuguese;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Bootstrap()
    {
        LoadPreference();
        if (Instance != null)
            return;

        var go = new GameObject("LocalizationService");
        DontDestroyOnLoad(go);
        go.AddComponent<LocalizationService>();
    }

    public static void LoadPreference()
    {
        string stored = PlayerPrefs.GetString(PrefKey, LocalizationCatalog.Portuguese);
        CurrentLanguage = stored == LocalizationCatalog.English
            ? LocalizationCatalog.English
            : LocalizationCatalog.Portuguese;
    }

    public static void SetLanguage(string language)
    {
        CurrentLanguage = language == LocalizationCatalog.English
            ? LocalizationCatalog.English
            : LocalizationCatalog.Portuguese;
        PlayerPrefs.SetString(PrefKey, CurrentLanguage);
        PlayerPrefs.Save();
        ApplyAll();
    }

    public static string T(string source)
    {
        return LocalizationCatalog.Translate(source, CurrentLanguage);
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        LoadPreference();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void LateUpdate()
    {
        ApplyAll();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyAll();
    }

    public static void ApplyAll()
    {
        var labels = Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include);
        for (int i = 0; i < labels.Length; i++)
            Apply(labels[i]);

        var worldLabels = Object.FindObjectsByType<TextMeshPro>(FindObjectsInactive.Include);
        for (int i = 0; i < worldLabels.Length; i++)
            Apply(worldLabels[i]);

        var legacy = Object.FindObjectsByType<Text>(FindObjectsInactive.Include);
        for (int i = 0; i < legacy.Length; i++)
        {
            if (legacy[i] == null)
                continue;
            string translated = LocalizationCatalog.Translate(legacy[i].text, CurrentLanguage);
            if (translated != legacy[i].text)
                legacy[i].text = translated;
        }
    }

    static void Apply(TMP_Text label)
    {
        if (label == null || string.IsNullOrEmpty(label.text))
            return;

        var state = label.GetComponent<LocalizedTextState>();
        if (state == null)
            state = label.gameObject.AddComponent<LocalizedTextState>();

        if (string.IsNullOrEmpty(state.original) || state.lastApplied != label.text)
            state.original = label.text;

        string current = state.original;
        string translated;
        if (LocalizationCatalog.TryResolve(current, out _))
            translated = LocalizationCatalog.Translate(current, CurrentLanguage);
        else if (current.IndexOf("Programming:", System.StringComparison.Ordinal) >= 0
            || current.IndexOf("Programação:", System.StringComparison.Ordinal) >= 0
            || current.IndexOf("Vehicles:", System.StringComparison.Ordinal) >= 0
            || current.IndexOf("Veículos:", System.StringComparison.Ordinal) >= 0)
            translated = LocalizationCatalog.TranslateEmbedded(current, CurrentLanguage);
        else if (current.IndexOf("Seta Direita", System.StringComparison.Ordinal) >= 0
            || current.IndexOf("Right Arrow", System.StringComparison.Ordinal) >= 0)
            translated = CurrentLanguage == LocalizationCatalog.English
                ? "Right Arrow (RB) / Left Arrow (LB)\n\nStart game / Exit game\n\nClick: Turn Left / Right\n\nDouble click: Dash\n\nTogether: Use Power"
                : "Seta Direita (RB) / Seta Esquerda (LB)\n\nIniciar o jogo / Sair do jogo\n\nClique: Virar para Esquerda / Direita\n\nDuplo clique: Dash\n\nJuntas: Usar Poder";
        else
            return;

        if (translated != label.text)
            label.text = translated;
        state.lastApplied = label.text;
    }
}

public class LocalizedTextState : MonoBehaviour
{
    public string original;
    public string lastApplied;
}
