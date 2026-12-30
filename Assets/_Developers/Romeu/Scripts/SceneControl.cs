using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public enum MissionType { FastResponse, Pursuit, Rescue, Boss }

public class SceneControl : Singleton<SceneControl>
{
    [SerializeField] private Canvas loadingCanvas;
    [SerializeField] private string gameplayScene = "Gameplay"; // carrega junto ao bioma
    [SerializeField] private string[] biomeScenes = new string[] { "BiomeCorrupted", "BiomeDesert", "BiomeFlorest", "BiomeMix", "BiomePlain", "BiomeOcean"  };

    [field:SerializeField] public MissionType currentMission { get; private set; }

    // English radio VO (legacy serialized names stay as the English set).
    [field: SerializeField] public AudioClip[] FastResponseClips { get; private set; }
    [field: SerializeField] public AudioClip[] PursuitClips { get; private set; }
    [field: SerializeField] public AudioClip[] RescueClips { get; private set; }
    [field: SerializeField] public AudioClip[] BossClips { get; private set; }
    [field: SerializeField] public AudioClip[] PlayerResponseClips { get; private set; }

    [field: SerializeField] public AudioClip[] FastResponseClipsPtBr { get; private set; }
    [field: SerializeField] public AudioClip[] PursuitClipsPtBr { get; private set; }
    [field: SerializeField] public AudioClip[] RescueClipsPtBr { get; private set; }
    [field: SerializeField] public AudioClip[] BossClipsPtBr { get; private set; }
    [field: SerializeField] public AudioClip[] PlayerResponseClipsPtBr { get; private set; }

    public AudioClip[] GetLocalizedRadioClips()
    {
        switch (currentMission)
        {
            case MissionType.FastResponse:
                return LocalizedVoiceClips.PickArray(FastResponseClipsPtBr, FastResponseClips);
            case MissionType.Pursuit:
                return LocalizedVoiceClips.PickArray(PursuitClipsPtBr, PursuitClips);
            case MissionType.Rescue:
                return LocalizedVoiceClips.PickArray(RescueClipsPtBr, RescueClips);
            case MissionType.Boss:
                return LocalizedVoiceClips.PickArray(BossClipsPtBr, BossClips);
            default:
                return FastResponseClips;
        }
    }

    public GameplayManager gameplayManager { get; private set; }

    public void OnEnable()
    {
        if (loadingCanvas == null)
            loadingCanvas = transform.GetComponentInChildren<Canvas>();
    }

    public Coroutine ChangeScene(string sceneName)
    {
        //if(loadingCanvas != null) loadingCanvas.gameObject.SetActive(true);
        return StartCoroutine(SceneChanging(sceneName));
    }

    IEnumerator SceneChanging(string sceneName, bool additive = false)
    {
        AsyncOperation loadOp = SceneManager.LoadSceneAsync(sceneName, (additive) ? LoadSceneMode.Additive : LoadSceneMode.Single);
        
        loadOp.allowSceneActivation = false;

        while (!loadOp.isDone)
        {
            if(loadOp.progress >= 0.9f)
            {
                loadOp.allowSceneActivation = true;
            }
            yield return null;
        }
        
        //if(loadingCanvas != null) loadingCanvas.gameObject.SetActive(false);
    }

    public Coroutine LoadBiomeScene(MissionType missionType)
    {
        currentMission = missionType;
        //if (loadingCanvas != null) loadingCanvas.gameObject.SetActive(true);
        return StartCoroutine(LoadBiomes());
    }

    IEnumerator LoadBiomes()
    {
        yield return null;
        string rndBiome = biomeScenes[Random.Range(0, biomeScenes.Length)];

        yield return StartCoroutine(SceneChanging(rndBiome));

        yield return StartCoroutine(SceneChanging(gameplayScene, true));

        //if (loadingCanvas != null) loadingCanvas.gameObject.SetActive(false);

        var ads = FindAnyObjectByType<AdManager>();
        if (ads != null && ads.IsGameplayEntryAdOpen)
        {
            while (ads != null && ads.IsGameplayEntryAdOpen)
                yield return null;
        }

        if (gameplayManager != null)
        {
            SceneControl.instance.ToggleLoading(false);
            gameplayManager.StartGameplay();
        }
    }

    public void ToggleLoading(bool visible)
    {
        if (loadingCanvas == null)
            loadingCanvas = transform.GetComponentInChildren<Canvas>(true);

        if (loadingCanvas == null)
            return;

        var root = loadingCanvas.transform as RectTransform;
        if (root != null && root.localScale == Vector3.zero)
            root.localScale = Vector3.one;

        // Never show menu hand/cursor over the loading artwork.
        HideLoadingCursors(visible);

        loadingCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        loadingCanvas.overrideSorting = true;
        loadingCanvas.sortingOrder = Mathf.Max(loadingCanvas.sortingOrder, 100);
        loadingCanvas.enabled = true;
        loadingCanvas.gameObject.SetActive(visible);
    }

    static void HideLoadingCursors(bool loadingVisible)
    {
        var pointers = Object.FindObjectsByType<UIPointer>(FindObjectsInactive.Include);
        for (int i = 0; i < pointers.Length; i++)
        {
            if (pointers[i] != null)
                pointers[i].gameObject.SetActive(!loadingVisible);
        }

        // Extra pointing-hand deco under loading (if present) must stay hidden.
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include))
        {
            if (t != null && t.name == "LoadingHighlight")
                t.gameObject.SetActive(false);
        }
    }

    public void AddGameplayManager(GameplayManager manager)
    {
        gameplayManager = manager;
    }
}
