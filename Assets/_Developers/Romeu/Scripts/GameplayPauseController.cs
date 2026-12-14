using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Pause HUD + Cancel/Back: close dialog → pause → return to PoliceStation hub.
/// Blocks steer while paused via <see cref="IsPaused"/>.
/// </summary>
public class GameplayPauseController : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [SerializeField] GameObject pausePanel;
    [SerializeField] Button pauseButton;
    [SerializeField] Button resumeButton;
    [SerializeField] Button quitToHubButton;
    [SerializeField] string hubScene = "PoliceStation";

    InputAction _cancel;
    float _timeScaleBeforePause = 1f;
    bool _gameplayEnded;
    GameplayManager _gameplayManager;

    void Awake()
    {
        EnsureUIEventSystem.Ensure();

        if (pauseButton != null)
            pauseButton.onClick.AddListener(Pause);
        if (resumeButton != null)
            resumeButton.onClick.AddListener(Resume);
        if (quitToHubButton != null)
            quitToHubButton.onClick.AddListener(QuitToHub);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        _cancel = new InputAction("GameplayCancel", InputActionType.Button);
        _cancel.AddBinding("<Keyboard>/escape");
        _cancel.AddBinding("<Gamepad>/buttonEast");
        _cancel.Enable();
    }

    void OnEnable()
    {
        IsPaused = false;
        _gameplayEnded = false;
    }

    void OnDisable()
    {
        if (IsPaused)
            ForceUnpauseTime();
        IsPaused = false;
    }

    void OnDestroy()
    {
        _cancel?.Disable();
        _cancel?.Dispose();
        if (IsPaused)
            ForceUnpauseTime();
        IsPaused = false;
    }

    void Update()
    {
        if (_gameplayEnded)
            return;

        if (_gameplayManager == null)
            _gameplayManager = Object.FindFirstObjectByType<GameplayManager>();
        var gm = _gameplayManager;
        if (gm != null && gm.HasGameplayEnded)
        {
            _gameplayEnded = true;
            if (IsPaused)
                Resume();
            return;
        }

        if (_cancel != null && _cancel.WasPressedThisFrame())
            HandleBack();
    }

    public void HandleBack()
    {
        if (_gameplayEnded)
            return;

        // Close any open MenuDialog first
        var dialogs = Object.FindObjectsByType<MenuDialog>(FindObjectsInactive.Include);
        foreach (var d in dialogs)
        {
            if (d != null && d.gameObject.activeInHierarchy)
            {
                d.Close();
                return;
            }
        }

        if (!IsPaused)
            Pause();
        else
            QuitToHub();
    }

    public void Pause()
    {
        if (IsPaused || _gameplayEnded)
            return;

        IsPaused = true;
        _timeScaleBeforePause = Time.timeScale > 0f ? Time.timeScale : 1f;
        Time.timeScale = 0f;
        // timeScale does not stop AudioSources (siren, engine, radio).
        AudioListener.pause = true;

        if (pausePanel != null)
            pausePanel.SetActive(true);
        if (pauseButton != null)
            pauseButton.gameObject.SetActive(false);
    }

    public void Resume()
    {
        if (!IsPaused)
            return;

        IsPaused = false;
        Time.timeScale = _timeScaleBeforePause > 0f ? _timeScaleBeforePause : 1f;
        RestoreGameplayAudio();

        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (pauseButton != null)
            pauseButton.gameObject.SetActive(true);
    }

    public void QuitToHub()
    {
        ForceUnpauseTime();
        IsPaused = false;
        if (CareerPoints.instance != null)
            CareerPoints.instance.Save();
        if (SceneControl.instance != null)
            SceneControl.instance.ChangeScene(hubScene);
        else
            SceneManager.LoadScene(hubScene);
    }

    void ForceUnpauseTime()
    {
        Time.timeScale = 1f;
        RestoreGameplayAudio();
    }

    static void RestoreGameplayAudio()
    {
        // Entry ads mute the listener themselves and clear it when the ad closes.
        var ad = Object.FindFirstObjectByType<AdManager>();
        if (ad != null && ad.IsGameplayEntryAdOpen)
            return;

        AudioListener.pause = false;
    }
}
