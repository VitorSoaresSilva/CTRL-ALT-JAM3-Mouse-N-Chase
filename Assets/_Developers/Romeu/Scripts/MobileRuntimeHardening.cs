using System.Collections.Generic;
using MicahW.PointGrass;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Android/mobile runtime budgets: apply the saved graphics quality, auto-drop to Performant on sustained low FPS,
/// mute on app pause, and trim Point Grass when biomes load.
/// Call <see cref="DropToPerformant"/> from a settings UI if needed.
/// </summary>
public sealed class MobileRuntimeHardening : MonoBehaviour
{
    public const int QualityPerformant = 0;
    public const int QualityBalanced = 1;

    const float LowFpsThreshold = 28f;
    const float LowFpsSustainSeconds = 4f;
    const float GrassLodBalanced = 0.35f;
    const float GrassPointScaleBalanced = 0.45f;

    static MobileRuntimeHardening _instance;
    static readonly HashSet<EntityId> _tunedGrassIds = new HashSet<EntityId>();

    bool _audioWasPaused;
    bool _droppedToPerformant;
    float _lowFpsTimer;
    float _fpsSmooth = 60f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Bootstrap()
    {
        if (!IsMobileRuntime())
            return;

        if (_instance != null)
            return;

        var go = new GameObject(nameof(MobileRuntimeHardening));
        DontDestroyOnLoad(go);
        _instance = go.AddComponent<MobileRuntimeHardening>();
    }

    public static bool IsMobileRuntime()
    {
        // Runtime only (false in Editor Play Mode even if build target is Android).
        return Application.isMobilePlatform
            || Application.platform == RuntimePlatform.Android
            || Application.platform == RuntimePlatform.IPhonePlayer;
    }

    /// <summary>Manual / settings fallback to URP-Performant (index 0).</summary>
    public static void DropToPerformant()
    {
        if (!IsMobileRuntime())
            return;

        QualitySettings.SetQualityLevel(QualityPerformant, true);
        if (_instance != null)
        {
            _instance._droppedToPerformant = true;
            _instance.ApplyPointGrassBudgetForLoadedScenes();
        }
        else
        {
            ApplyPointGrassToScene(disable: true);
        }

        Debug.Log("[MobileRuntimeHardening] Quality set to Performant.");
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        ApplyConfiguredQuality();
        SceneManager.sceneLoaded += OnSceneLoaded;
        ApplyPointGrassBudgetForLoadedScenes();
    }

    void OnDestroy()
    {
        if (_instance == this)
            _instance = null;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            _audioWasPaused = AudioListener.pause;
            AudioListener.pause = true;
        }
        else
        {
            AudioListener.pause = _audioWasPaused;
        }
    }

    void Update()
    {
        if (_droppedToPerformant)
            return;

        float dt = Time.unscaledDeltaTime;
        if (dt <= 0f)
            return;

        float fps = 1f / dt;
        _fpsSmooth = Mathf.Lerp(_fpsSmooth, fps, 0.1f);

        if (_fpsSmooth < LowFpsThreshold)
        {
            _lowFpsTimer += dt;
            if (_lowFpsTimer >= LowFpsSustainSeconds)
                DropToPerformant();
        }
        else
        {
            _lowFpsTimer = 0f;
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyPointGrassBudgetForLoadedScenes();
    }

    public static void NotifyUserQualityChanged()
    {
        if (_instance == null)
            return;

        _instance._droppedToPerformant = QualitySettings.GetQualityLevel() <= QualityPerformant;
        _instance._lowFpsTimer = 0f;
        _instance.ApplyPointGrassBudgetForLoadedScenes();
    }

    void ApplyConfiguredQuality()
    {
        GameGraphicsQuality.Load();
        GameGraphicsQuality.Apply();
        _droppedToPerformant = QualitySettings.GetQualityLevel() <= QualityPerformant;
    }

    void ApplyPointGrassBudgetForLoadedScenes()
    {
#if UNITY_ANDROID
        // Android keeps Point Grass fully off. Do not restore or only thin it.
        ApplyPointGrassToScene(disable: true);
#else
        bool disable = _droppedToPerformant || QualitySettings.GetQualityLevel() <= QualityPerformant;
        ApplyPointGrassToScene(disable);
#endif
    }

    static void ApplyPointGrassToScene(bool disable)
    {
        var renderers = Object.FindObjectsByType<PointGrassRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int changed = 0;
        for (int i = 0; i < renderers.Length; i++)
        {
            PointGrassRenderer grass = renderers[i];
            if (grass == null)
                continue;

            if (disable)
            {
                if (grass.enabled)
                {
                    grass.enabled = false;
                    changed++;
                }
                continue;
            }

            EntityId id = grass.GetEntityId();
            if (_tunedGrassIds.Contains(id))
                continue;

            _tunedGrassIds.Add(id);
            // Balanced mobile: keep grass but cut LOD / density; no grass shadows.
            grass.shadowMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            grass.pointLODFactor = Mathf.Min(grass.pointLODFactor, GrassLodBalanced);
            grass.pointCount *= GrassPointScaleBalanced;
            if (grass.enabled)
                grass.BuildPoints();
            changed++;
        }

        if (changed > 0)
        {
            Debug.Log(disable
                ? $"[MobileRuntimeHardening] Disabled Point Grass on {changed} renderer(s)."
                : $"[MobileRuntimeHardening] Reduced LOD/density on {changed} PointGrassRenderer(s).");
        }
    }
}
