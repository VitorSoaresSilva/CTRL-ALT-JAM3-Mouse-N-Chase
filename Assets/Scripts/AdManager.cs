using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.Services.LevelPlay;

public class AdManager : MonoBehaviour
{
    [Header("Ad unit IDs")]
    [SerializeField] string bannerAdUnitId;
    [SerializeField] string interstitialAdUnitId;

    [Header("Where ads appear")]
    [SerializeField] string[] menuScenes = { "MainMenu", "PoliceStation" };
    [SerializeField] string[] gameplayScenes =
    {
        "Gameplay",
        "BiomeCorrupted",
        "BiomeDesert",
        "BiomeFlorest",
        "BiomeMix",
        "BiomePlain",
        "BiomeOcean"
    };

    [Header("Interstitial")]
    [SerializeField] float minSecondsBetweenInterstitials = 180f;

    LevelPlayBannerAd bannerAd;
    LevelPlayInterstitialAd interstitialAd;

    bool bannerLoaded;
    bool bannerVisible;
    bool bannerWanted;
    int menuOverlayCount;
    bool comingFromGameplay;
    bool sdkReady;
    bool listeningForScenes;
    bool pausedListenerForEntryAd;
    bool interstitialVisible;
    float lastInterstitialTime = -9999f;
    float timeScaleBeforeEntryAd = 1f;
    Coroutine entryAdTimeout;
    Coroutine interstitialCloseWatch;
    GameObject interstitialDismissOverlay;

    public bool IsGameplayEntryAdOpen { get; private set; }

    void Awake()
    {
        ListenForScenes();
    }

    void OnDestroy()
    {
        if (listeningForScenes)
            SceneManager.sceneLoaded -= OnSceneLoaded;

        ReleaseGameplayEntryHold();
        HideInterstitialDismissOverlay();
        if (interstitialDismissOverlay != null)
            Destroy(interstitialDismissOverlay);
        DestroyBanner();
        DestroyInterstitial();
    }

    public void HandleSdkInitialized()
    {
        if (sdkReady)
            return;

        sdkReady = true;
        ListenForScenes();
        Debug.Log("AdManager creating banner and interstitial.");
        LevelPlay.SetPauseGame(true);
        CreateBanner();
        CreateInterstitial();

        if (IsMenuScene(SceneManager.GetActiveScene().name))
            ShowBanner();
    }

    void ListenForScenes()
    {
        if (listeningForScenes)
            return;

        SceneManager.sceneLoaded += OnSceneLoaded;
        listeningForScenes = true;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        menuOverlayCount = 0;

        if (IsGameplayScene(scene.name))
        {
            comingFromGameplay = true;
            HideBanner();
            return;
        }

        if (!IsMenuScene(scene.name))
            return;

        if (!comingFromGameplay)
        {
            ShowBanner();
            return;
        }

        comingFromGameplay = false;
        HideBanner();
        if (!TryShowInterstitial())
            ShowBanner();
    }

    #region Banner

    void CreateBanner()
    {
        if (bannerAd != null)
            return;

        if (string.IsNullOrEmpty(bannerAdUnitId))
        {
            Debug.LogError("Banner ad unit ID is empty. Set it on AdManager.");
            return;
        }

        var config = new LevelPlayBannerAd.Config.Builder()
            .SetPosition(LevelPlayBannerPosition.BottomCenter)
            .SetDisplayOnLoad(false)
            .SetRespectSafeArea(true)
            .Build();

        bannerAd = new LevelPlayBannerAd(bannerAdUnitId, config);
        bannerAd.OnAdLoaded += OnBannerLoaded;
        bannerAd.OnAdLoadFailed += OnBannerLoadFailed;
        bannerAd.OnAdDisplayed += OnBannerDisplayed;
        bannerAd.OnAdDisplayFailed += OnBannerDisplayFailed;
        bannerAd.OnAdClicked += OnBannerClicked;
        bannerAd.OnAdExpanded += OnBannerExpanded;
        bannerAd.OnAdCollapsed += OnBannerCollapsed;
        bannerAd.OnAdLeftApplication += OnBannerLeftApplication;

        Debug.Log("Loading banner ad...");
        bannerAd.LoadAd();
    }

    public void ShowBanner()
    {
        bannerWanted = true;

        if (menuOverlayCount > 0)
        {
            bannerVisible = false;
            return;
        }

        if (interstitialVisible)
        {
            bannerVisible = false;
            return;
        }

        bannerVisible = true;

        if (bannerAd == null || !bannerLoaded)
            return;

        Debug.Log("Showing banner ad");
        bannerAd.ShowAd();
        bannerAd.ResumeAutoRefresh();
    }

    public void HideBanner()
    {
        bannerWanted = false;
        bannerVisible = false;

        if (bannerAd == null)
            return;

        Debug.Log("Hiding banner ad");
        bannerAd.HideAd();
        bannerAd.PauseAutoRefresh();
    }

    public static void PushMenuOverlay()
    {
        var ads = FindFirstObjectByType<AdManager>();
        if (ads != null)
            ads.PushOverlay();
    }

    public static void PopMenuOverlay()
    {
        var ads = FindFirstObjectByType<AdManager>();
        if (ads != null)
            ads.PopOverlay();
    }

    void PushOverlay()
    {
        menuOverlayCount++;
        if (menuOverlayCount != 1)
            return;

        bannerVisible = false;
        if (bannerAd == null)
            return;

        Debug.Log("Hiding banner ad");
        bannerAd.HideAd();
        bannerAd.PauseAutoRefresh();
    }

    void PopOverlay()
    {
        if (menuOverlayCount <= 0)
            return;

        menuOverlayCount--;
        if (menuOverlayCount > 0 || !bannerWanted)
            return;

        if (!IsMenuScene(SceneManager.GetActiveScene().name))
            return;

        ShowBanner();
    }

    void DestroyBanner()
    {
        if (bannerAd == null)
            return;

        bannerAd.OnAdLoaded -= OnBannerLoaded;
        bannerAd.OnAdLoadFailed -= OnBannerLoadFailed;
        bannerAd.OnAdDisplayed -= OnBannerDisplayed;
        bannerAd.OnAdDisplayFailed -= OnBannerDisplayFailed;
        bannerAd.OnAdClicked -= OnBannerClicked;
        bannerAd.OnAdExpanded -= OnBannerExpanded;
        bannerAd.OnAdCollapsed -= OnBannerCollapsed;
        bannerAd.OnAdLeftApplication -= OnBannerLeftApplication;
        bannerAd.DestroyAd();
        bannerAd = null;
        bannerLoaded = false;
    }

    void OnBannerLoaded(LevelPlayAdInfo adInfo)
    {
        bannerLoaded = true;
        Debug.Log($"Banner ad loaded - network: {adInfo.AdNetwork}, revenue: ${adInfo.Revenue}");

        if (bannerVisible)
            ShowBanner();
    }

    void OnBannerLoadFailed(LevelPlayAdError error)
    {
        Debug.LogWarning($"Banner ad load failed: {error.ErrorMessage}");
        Invoke(nameof(ReloadBanner), 60f);
    }

    void ReloadBanner()
    {
        if (bannerAd == null)
            return;

        Debug.Log("Loading banner ad...");
        bannerAd.LoadAd();
    }

    void OnBannerDisplayed(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"Banner ad displayed - network: {adInfo.AdNetwork}, placement: {adInfo.PlacementName}");
    }

    void OnBannerDisplayFailed(LevelPlayAdInfo adInfo, LevelPlayAdError error)
    {
        Debug.LogError($"Banner ad display failed: {error.ErrorMessage}");
        Invoke(nameof(ReloadBanner), 60f);
    }

    void OnBannerClicked(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"Banner ad clicked - network: {adInfo.AdNetwork}");
    }

    void OnBannerExpanded(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"Banner ad expanded - network: {adInfo.AdNetwork}");
    }

    void OnBannerCollapsed(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"Banner ad collapsed - network: {adInfo.AdNetwork}");
    }

    void OnBannerLeftApplication(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"Banner ad left application - network: {adInfo.AdNetwork}");
    }

    #endregion

    #region Interstitial

    void CreateInterstitial()
    {
        if (interstitialAd != null)
            return;

        if (string.IsNullOrEmpty(interstitialAdUnitId))
        {
            Debug.LogError("Interstitial ad unit ID is empty. Set it on AdManager.");
            return;
        }

        interstitialAd = new LevelPlayInterstitialAd(interstitialAdUnitId);
        interstitialAd.OnAdLoaded += OnInterstitialLoaded;
        interstitialAd.OnAdLoadFailed += OnInterstitialLoadFailed;
        interstitialAd.OnAdDisplayed += OnInterstitialDisplayed;
        interstitialAd.OnAdDisplayFailed += OnInterstitialDisplayFailed;
        interstitialAd.OnAdClicked += OnInterstitialClicked;
        interstitialAd.OnAdClosed += OnInterstitialClosed;
        interstitialAd.OnAdInfoChanged += OnInterstitialInfoChanged;

        LoadInterstitial();
        AttachJournalCloseButton();
    }

    public void LoadInterstitial()
    {
        if (interstitialAd == null)
            return;

        Debug.Log("Loading interstitial ad...");
        interstitialAd.LoadAd();
    }

    public bool TryShowInterstitial()
    {
        if (!CanShowInterstitial())
            return false;

        Debug.Log("Showing interstitial ad");
        lastInterstitialTime = Time.unscaledTime;
        interstitialVisible = true;
        HideBanner();
        interstitialAd.ShowAd();
        StartInterstitialCloseWatch();
        return true;
    }

    bool CanShowInterstitial()
    {
        if (interstitialAd == null)
            return false;

        float elapsed = Time.unscaledTime - lastInterstitialTime;
        if (elapsed < minSecondsBetweenInterstitials)
        {
            Debug.Log($"Frequency cap: {minSecondsBetweenInterstitials - elapsed:F0}s until next interstitial");
            return false;
        }

        if (!interstitialAd.IsAdReady())
        {
            Debug.LogWarning("Interstitial ad is not ready yet");
            return false;
        }

        return true;
    }

    void StartInterstitialCloseWatch()
    {
        if (interstitialCloseWatch != null)
            StopCoroutine(interstitialCloseWatch);
        interstitialCloseWatch = StartCoroutine(WatchInterstitialClose());
    }

    IEnumerator WatchInterstitialClose()
    {
        const float closeAfterSeconds = 5f;
        float elapsed = 0f;
        while (interstitialVisible && elapsed < closeAfterSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        interstitialCloseWatch = null;
        if (!interstitialVisible)
            yield break;

        ShowInterstitialDismissOverlay();
    }

    void ShowInterstitialDismissOverlay()
    {
        if (interstitialDismissOverlay != null)
        {
            interstitialDismissOverlay.SetActive(true);
            return;
        }

        interstitialDismissOverlay = new GameObject("FamiliesAdDismiss");
        DontDestroyOnLoad(interstitialDismissOverlay);

        var canvas = interstitialDismissOverlay.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5000;
        interstitialDismissOverlay.AddComponent<CanvasScaler>();
        interstitialDismissOverlay.AddComponent<GraphicRaycaster>();

        var buttonGo = new GameObject("Dismiss", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonGo.transform.SetParent(interstitialDismissOverlay.transform, false);
        var rect = buttonGo.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(-24f, -24f);
        rect.sizeDelta = new Vector2(220f, 72f);
        buttonGo.GetComponent<Image>().color = new Color(0.73f, 0.71f, 0.66f, 0.95f);
        buttonGo.GetComponent<Button>().onClick.AddListener(DismissInterstitialAfterFamiliesWindow);

        var labelGo = new GameObject("Label", typeof(RectTransform));
        labelGo.transform.SetParent(buttonGo.transform, false);
        var labelRect = labelGo.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        var label = labelGo.AddComponent<Text>();
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.black;
        label.fontSize = 28;
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.text = LocalizationService.T("Fechar");
    }

    void DismissInterstitialAfterFamiliesWindow()
    {
        interstitialVisible = false;
        HideInterstitialDismissOverlay();
        DestroyInterstitial();
        CreateInterstitial();
        ReleaseGameplayEntryHold();
        if (IsMenuScene(SceneManager.GetActiveScene().name))
            ShowBanner();
    }

    void HideInterstitialDismissOverlay()
    {
        if (interstitialDismissOverlay != null)
            interstitialDismissOverlay.SetActive(false);
    }

    void HoldGameplayForEntryAd()
    {
        IsGameplayEntryAdOpen = true;
        timeScaleBeforeEntryAd = Time.timeScale > 0f ? Time.timeScale : 1f;
        Time.timeScale = 0f;
        if (!AudioListener.pause)
        {
            AudioListener.pause = true;
            pausedListenerForEntryAd = true;
        }

        if (entryAdTimeout != null)
            StopCoroutine(entryAdTimeout);
        entryAdTimeout = StartCoroutine(ReleaseEntryAdAfterTimeout());
    }

    IEnumerator ReleaseEntryAdAfterTimeout()
    {
        float elapsed = 0f;
        const float timeoutSeconds = 30f;
        while (IsGameplayEntryAdOpen && elapsed < timeoutSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        if (IsGameplayEntryAdOpen)
        {
            Debug.LogWarning("Gameplay entry ad hold timed out; resuming gameplay.");
            ReleaseGameplayEntryHold();
        }

        entryAdTimeout = null;
    }

    void ReleaseGameplayEntryHold()
    {
        if (!IsGameplayEntryAdOpen && !pausedListenerForEntryAd)
            return;

        IsGameplayEntryAdOpen = false;
        if (entryAdTimeout != null)
        {
            StopCoroutine(entryAdTimeout);
            entryAdTimeout = null;
        }
        Time.timeScale = timeScaleBeforeEntryAd > 0f ? timeScaleBeforeEntryAd : 1f;
        if (pausedListenerForEntryAd)
        {
            AudioListener.pause = false;
            pausedListenerForEntryAd = false;
        }
    }

    void DestroyInterstitial()
    {
        if (interstitialAd == null)
            return;

        interstitialAd.OnAdLoaded -= OnInterstitialLoaded;
        interstitialAd.OnAdLoadFailed -= OnInterstitialLoadFailed;
        interstitialAd.OnAdDisplayed -= OnInterstitialDisplayed;
        interstitialAd.OnAdDisplayFailed -= OnInterstitialDisplayFailed;
        interstitialAd.OnAdClicked -= OnInterstitialClicked;
        interstitialAd.OnAdClosed -= OnInterstitialClosed;
        interstitialAd.OnAdInfoChanged -= OnInterstitialInfoChanged;
        interstitialAd.DestroyAd();
        interstitialAd = null;
    }

    void OnInterstitialLoaded(LevelPlayAdInfo adInfo)
    {
        Debug.Log("Interstitial ad loaded successfully");
    }

    void OnInterstitialLoadFailed(LevelPlayAdError error)
    {
        Debug.LogWarning($"Interstitial ad failed to load: {error.ErrorMessage}");
        Invoke(nameof(LoadInterstitial), 30f);
    }

    void OnInterstitialDisplayed(LevelPlayAdInfo adInfo)
    {
        Debug.Log("Interstitial ad displayed");
        interstitialVisible = true;
        AttachJournalCloseButton();
    }

    void AttachJournalCloseButton()
    {
#if UNITY_EDITOR
        var behaviours = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < behaviours.Length; i++)
        {
            var behaviour = behaviours[i];
            if (behaviour == null || behaviour.GetType().Name != "InterstitialPrefab")
                continue;
            if (behaviour.GetComponent<JournalAdCloseButton>() == null)
                behaviour.gameObject.AddComponent<JournalAdCloseButton>();
        }
#endif
    }

    void OnInterstitialDisplayFailed(LevelPlayAdInfo adInfo, LevelPlayAdError error)
    {
        Debug.LogError($"Interstitial ad failed to display: {error.ErrorMessage}");
        interstitialVisible = false;
        HideInterstitialDismissOverlay();
        ReleaseGameplayEntryHold();
        LoadInterstitial();
        if (IsMenuScene(SceneManager.GetActiveScene().name))
            ShowBanner();
    }

    void OnInterstitialClicked(LevelPlayAdInfo adInfo)
    {
        Debug.Log("Interstitial ad clicked");
    }

    void OnInterstitialClosed(LevelPlayAdInfo adInfo)
    {
        Debug.Log("Interstitial ad closed");
        interstitialVisible = false;
        HideInterstitialDismissOverlay();
        if (interstitialCloseWatch != null)
        {
            StopCoroutine(interstitialCloseWatch);
            interstitialCloseWatch = null;
        }
        ReleaseGameplayEntryHold();
        LoadInterstitial();
        if (IsMenuScene(SceneManager.GetActiveScene().name))
            ShowBanner();
    }

    void OnInterstitialInfoChanged(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"Interstitial ad info changed - network: {adInfo.AdNetwork}, revenue: ${adInfo.Revenue}");
    }

    #endregion

    bool IsMenuScene(string sceneName)
    {
        for (int i = 0; i < menuScenes.Length; i++)
        {
            if (menuScenes[i] == sceneName)
                return true;
        }

        return false;
    }

    bool IsGameplayScene(string sceneName)
    {
        for (int i = 0; i < gameplayScenes.Length; i++)
        {
            if (gameplayScenes[i] == sceneName)
                return true;
        }

        return false;
    }
}
