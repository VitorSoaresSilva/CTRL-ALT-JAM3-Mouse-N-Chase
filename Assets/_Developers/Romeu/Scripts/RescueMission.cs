using _Developers.Vitor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using PathCreation;

public class RescueMission : MonoBehaviour
{
    public GameplayManager gameplayManager;
    public bool allowChaoticTraffic = false;
    public EnemyCarFollowPath[] enemies;
    public EnemySpawner enemySpawner;

    [Header("Hostage / follow")]
    [SerializeField] private float maxFollowDistance = 58f;
    [SerializeField] private float riskFollowDistance = 34f;
    [SerializeField] private float closeFollowDistance = 16f;
    [SerializeField] private float closeWorldDistance = 14f;
    [SerializeField] private float distanceGraceSeconds = 4f;
    [SerializeField] private float farFailDelay = 2.25f;
    [SerializeField] private float tunnelWinRadius = 40f;
    [SerializeField] private float tunnelWinPathDistance = 45f;

    [Header("Roadblock")]
    [SerializeField] private int lapsToRoadblock = 2;

    [Header("Timer")]
    [SerializeField] private float missionTimeLimit = 120f;
    [SerializeField] private float trafficHitTimePenalty = 5f;
    private float missionStartTime;
    private float timePenaltySeconds;
    private float timeRemaining;
    private bool missionEnded;
    private const float TimeWarningThreshold = 30f;

    [Header("Situation VO")]
    [SerializeField] private AudioClip alertStopClip;
    [SerializeField] private AudioClip alertStopClipPtBr;
    [SerializeField] private AudioClip timeOverClip;
    [SerializeField] private AudioClip timeOverClipPtBr;
    private AudioSource audioSource;
    private bool alertStopPlayed;
    private bool timeOverPlayed;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private TextMeshProUGUI statusLabelText;
    [SerializeField] private TextMeshProUGUI progressPercentageText;
    [SerializeField] private GameObject[] missionHudVisuals;
    private Color timerDefaultColor = Color.white;
    private Color statusDefaultColor = Color.white;
    private bool hudDefaultColorsCached;

    [Header("Rescue NPC powerups")]
    [SerializeField] private GameObject rescueNpcBoostPrefab;
    [SerializeField] private GameObject rescueNpcSlowPrefab;
    [SerializeField] private int minPowerUpPairs = 3;
    [SerializeField] private int maxPowerUpPairs = 5;
    [SerializeField] private float sideOffset = 3.5f;
    [SerializeField] private float heightOffset = 1f;

    private readonly List<GameObject> spawnedPowerUps = new();
    private Transform powerUpHolder;
    private PathCreator subscribedPathCreator;

    private readonly List<EnemyCarFollowPath> enemyInstances = new();
    private EnemyCarFollowPath hostageCarrier;
    private readonly List<EnemyCarFollowPath> escorts = new();
    private int capturedEscorts;
    private bool roadblockActive;
    private bool tunnelSpawned;
    private float pathRegenGraceUntil;
    private float currentPathGap;
    private PlayerCar playerCar;
    private bool timerStarted;
    private bool rescueSpawnFinished;

    private enum FollowZone { Far, Risk, Near, Lost }
    private FollowZone followZone = FollowZone.Far;
    private float farZoneEnterTime = -1f;
    // Closest allowed path gap — large enough that cars never stack visually.
    private const float MinLead = 10f;
    private const float ZoneHysteresis = 4f;
    private const float SpawnLead = 42f;
    private const float PathRegenLead = 36f;
    private const float AlertGraceSeconds = 8f;
    private bool chasePlaced;
    private float chaseStartedAt = -1f;

    public bool IsMissionEnded => missionEnded;
    public bool IsChaseActive => timerStarted && rescueSpawnFinished && !missionEnded;
    public static EnemyCarFollowPath ActiveHostageCarrier { get; private set; }

    void OnEnable()
    {
        if (SceneControl.instance != null
            && SceneControl.instance.currentMission != MissionType.Rescue)
        {
            Destroy(gameObject);
        }
    }

    void OnDisable()
    {
        UnsubscribePath();
        CleanupSpawnedPowerUps();
        if (ActiveHostageCarrier == hostageCarrier)
            ActiveHostageCarrier = null;
        UnhookPlayerDamage();
        ClearPlayerChaseLimit();
    }

    void Start()
    {
        if (SceneControl.instance != null && SceneControl.instance.currentMission != MissionType.Rescue)
            return;

        enemyInstances.Clear();
        rescueSpawnFinished = false;
        escorts.Clear();
        capturedEscorts = 0;
        roadblockActive = false;
        tunnelSpawned = false;
        pathRegenGraceUntil = 0f;
        followZone = FollowZone.Far;
        chasePlaced = false;
        currentPathGap = 0f;
        timePenaltySeconds = 0f;
        farZoneEnterTime = -1f;

        if (gameplayManager == null)
            gameplayManager = FindObjectOfType<GameplayManager>();
        if (enemySpawner == null)
            enemySpawner = FindObjectOfType<EnemySpawner>();
        PlayerCar activeCar = PlayerCar.FindActiveCar();
        if (activeCar != null)
            playerCar = activeCar;
        else if (playerCar == null)
            playerCar = FindObjectOfType<PlayerCar>();

        lapsToRoadblock = Random.Range(2, 4); // 2 or 3
        missionTimeLimit = GameDifficulty.ScaleMissionTime(Random.Range(90f, 120f));
        missionStartTime = Time.time;
        timeRemaining = missionTimeLimit;
        timerStarted = false;
        StartCoroutine(BeginTimerAfterIntro());
        alertStopPlayed = false;
        timeOverPlayed = false;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        // Sorteia 1 carro da lista (NPCCar2 ou NPCCar3) — nunca os dois
        StartCoroutine(SpawnRescueEnemiesWhenAllowed());
        HookPlayerDamage();

        CacheHudDefaultColors();

        if (statusLabelText != null)
            statusLabelText.text = "Status:";

        UpdateStatusDisplay();
        UpdateProgressDisplay();
        ActivateMissionHuds(true);
        ReduceTrafficForRescue();
        StartCoroutine(EnsureRescuePowerUpSpawning());

        Debug.Log($"[Rescue] Started — timer {missionTimeLimit:F0}s, lapsToRoadblock={lapsToRoadblock}, hostage={(hostageCarrier != null ? hostageCarrier.name : "none")}, escorts={escorts.Count}");
    }

    private IEnumerator SpawnRescueEnemiesWhenAllowed()
    {
        // Wait for the full intro (audio + camera) so the hostage appears ahead of the live player.
        if (gameplayManager != null)
        {
            while (!gameplayManager.isIntroPlaying && !gameplayManager.HasGameplayEnded)
                yield return null;
            while (gameplayManager.isIntroPlaying && !gameplayManager.HasGameplayEnded)
                yield return null;
        }
        else
        {
            yield return GameplayManager.WaitUntilVehicleSpawnAllowed();
        }

        if (missionEnded || (gameplayManager != null && gameplayManager.HasGameplayEnded))
            yield break;

        EnemyCarFollowPath[] toSpawn = PickSingleHostagePrefab();
        if (enemySpawner != null)
            enemyInstances.AddRange(enemySpawner.SpawnEnemies(toSpawn));
        SetupSpawnedEnemies();
        PlaceHostageForChase();
        rescueSpawnFinished = true;
        chasePlaced = true;
        chaseStartedAt = Time.time;
    }

    private IEnumerator BeginTimerAfterIntro()
    {
        if (gameplayManager != null)
        {
            while (!gameplayManager.isIntroPlaying && !gameplayManager.HasGameplayEnded)
                yield return null;
            while (gameplayManager.isIntroPlaying)
                yield return null;
        }

        missionStartTime = Time.time;
        timerStarted = true;
    }

    void Update()
    {
        if (missionEnded)
            return;

        if (!timerStarted)
        {
            UpdateTimerDisplay();
            return;
        }

        timeRemaining = missionTimeLimit - (Time.time - missionStartTime) - timePenaltySeconds;
        UpdateTimerDisplay();
        TryPlayTimeOverWarning();

        if (timeRemaining <= 0f)
        {
            FailMission("Time limit exceeded");
            return;
        }

        if (!rescueSpawnFinished)
            return;

        if (hostageCarrier == null || !hostageCarrier.gameObject.activeInHierarchy)
        {
            FailMission("Hostage carrier lost");
            return;
        }

        float elapsed = Time.time - missionStartTime;
        bool inPathGrace = Time.time < pathRegenGraceUntil;
        if (elapsed >= distanceGraceSeconds && !inPathGrace)
            CheckFollowDistance();

        KeepPlayerFromPassingHostage();

        if (!tunnelSpawned)
            TryActivateRoadblock();
        else if (roadblockActive)
            CheckRoadblockWin();

        UpdateProgressDisplay();
        UpdateStatusDisplay();
    }

    /// <summary>
    /// Puts the hostage clearly ahead in a side lane and snaps its transform.
    /// </summary>
    private void PlaceHostageForChase(float lead = -1f)
    {
        if (hostageCarrier == null)
            return;

        float targetLead = lead > 0f ? lead : SpawnLead;
        hostageCarrier.PlaceAheadOfPlayer(targetLead);
        chasePlaced = true;
        followZone = FollowZone.Far;
        farZoneEnterTime = -1f;
        currentPathGap = targetLead;
        Debug.Log($"[Rescue] Hostage placed ahead by {targetLead:F0}");
    }

    /// <summary>
    /// Caps the player so the hostage stays ahead with a natural gap (no car stacking).
    /// </summary>
    private void KeepPlayerFromPassingHostage()
    {
        if (hostageCarrier == null || hostageCarrier.player == null)
            return;

        var follow = hostageCarrier.player;
        float lead = hostageCarrier.distanceTravelled - follow.distanceTravelled;

        if (!chasePlaced || lead < MinLead * 0.5f)
        {
            PlaceHostageForChase(SpawnLead);
            lead = hostageCarrier.distanceTravelled - follow.distanceTravelled;
        }
        else if (lead < MinLead)
        {
            hostageCarrier.distanceTravelled = follow.distanceTravelled + MinLead;
            hostageCarrier.SnapToPath();
            lead = MinLead;
        }

        // Soft cap so pacing/panic never drifts into an instant LOST fail after intro.
        float maxLead = Mathf.Max(MinLead + 4f, maxFollowDistance - 6f);
        if (lead > maxLead)
        {
            hostageCarrier.distanceTravelled = follow.distanceTravelled + maxLead;
            hostageCarrier.SnapToPath();
            lead = maxLead;
        }

        follow.maxDistanceTravelled = hostageCarrier.distanceTravelled - MinLead;
        if (follow.distanceTravelled > follow.maxDistanceTravelled)
            follow.distanceTravelled = follow.maxDistanceTravelled;
    }

    private void ClearPlayerChaseLimit()
    {
        if (playerCar != null && playerCar.Follow != null)
        {
            playerCar.Follow.ClearMaxDistanceTravelled();
            playerCar.Follow.ClearPowerupSpeed();
        }

        if (RescueNpcBoostPowerUp.ActiveCoroutine != null && playerCar != null)
        {
            playerCar.StopCoroutine(RescueNpcBoostPowerUp.ActiveCoroutine);
            RescueNpcBoostPowerUp.ActiveCoroutine = null;
        }

        if (RescueNpcSlowPowerUp.ActiveCoroutine != null && playerCar != null)
        {
            playerCar.StopCoroutine(RescueNpcSlowPowerUp.ActiveCoroutine);
            RescueNpcSlowPowerUp.ActiveCoroutine = null;
        }
    }

    /// <summary>
    /// Speed pickups never fail the mission — they only apply while the chase is live.
    /// </summary>
    public bool TryAcceptSpeedPowerUp()
    {
        if (missionEnded)
            return false;

        // Intro still running: ignore pickups so a spawn under the car does not consume them early.
        if (!timerStarted || !rescueSpawnFinished)
            return false;

        return true;
    }

    /// <summary>
    /// Escolhe exatamente 1 prefab da lista de enemies para ser o sequestrador.
    /// </summary>
    private EnemyCarFollowPath[] PickSingleHostagePrefab()
    {
        if (enemies == null || enemies.Length == 0)
        {
            Debug.LogWarning("[Rescue] Nenhum prefab em enemies.");
            return System.Array.Empty<EnemyCarFollowPath>();
        }

        var valid = new List<EnemyCarFollowPath>();
        foreach (EnemyCarFollowPath prefab in enemies)
        {
            if (prefab != null)
                valid.Add(prefab);
        }

        if (valid.Count == 0)
        {
            Debug.LogWarning("[Rescue] Lista enemies só tem nulls.");
            return System.Array.Empty<EnemyCarFollowPath>();
        }

        EnemyCarFollowPath chosen = valid[Random.Range(0, valid.Count)];
        Debug.Log($"[Rescue] Hostage prefab: {chosen.name}");
        return new[] { chosen };
    }

    private void SetupSpawnedEnemies()
    {
        for (int i = 0; i < enemyInstances.Count; i++)
        {
            EnemyCarFollowPath enemy = enemyInstances[i];
            if (enemy == null)
                continue;

            if (enemy.damage == null)
                enemy.damage = enemy.GetComponentInChildren<EnemyDamage>();

            bool isHostage = i == 0
                || (enemy.damage != null && enemy.damage.isHostageCarrier)
                || enemy.GetComponent<HostageMarker>() != null;

            if (isHostage && hostageCarrier == null)
                ConfigureHostageCarrier(enemy);
            else
                ConfigureEscort(enemy);
        }

        if (hostageCarrier == null && enemyInstances.Count > 0)
            ConfigureHostageCarrier(enemyInstances[0]);
    }

    private void ConfigureHostageCarrier(EnemyCarFollowPath enemy)
    {
        hostageCarrier = enemy;
        ActiveHostageCarrier = enemy;
        enemy.ConfigureHostagePacing();
        PlaceHostageForChase(SpawnLead);

        if (enemy.GetComponent<HostageMarker>() == null)
            enemy.gameObject.AddComponent<HostageMarker>();

        if (enemy.damage != null)
        {
            enemy.damage.isHostageCarrier = true;
            enemy.damage.onDamage += OnHostageHit;
            enemy.damage.onDie = null;
        }
    }

    private void ConfigureEscort(EnemyCarFollowPath enemy)
    {
        escorts.Add(enemy);

        if (enemy.damage == null)
            return;

        enemy.damage.isHostageCarrier = false;
        enemy.damage.onDie = () =>
        {
            if (missionEnded)
                return;

            capturedEscorts++;
            enemy.gameObject.SetActive(false);
            UpdateStatusDisplay();
            Debug.Log($"[Rescue] Escort captured {capturedEscorts}/{escorts.Count}");
        };
    }

    private void HookPlayerDamage()
    {
        if (playerCar == null || playerCar.carDamage == null)
            return;

        playerCar.carDamage.onDamage += OnPlayerTrafficHit;
    }

    private void UnhookPlayerDamage()
    {
        if (playerCar == null || playerCar.carDamage == null)
            return;

        playerCar.carDamage.onDamage -= OnPlayerTrafficHit;
    }

    private void OnPlayerTrafficHit()
    {
        if (missionEnded)
            return;

        timePenaltySeconds += trafficHitTimePenalty;
        if (hostageCarrier != null)
            hostageCarrier.ApplyPanicNudge();

        Debug.Log($"[Rescue] Traffic hit — time -{trafficHitTimePenalty}s, panic nudge");
    }

    private void OnHostageHit()
    {
        if (missionEnded || !timerStarted || !rescueSpawnFinished)
            return;

        // Collision fails while approaching or alongside. A scrape farther out still risks the hostage.
        if (followZone == FollowZone.Risk || followZone == FollowZone.Near || followZone == FollowZone.Far)
            FailMission("Hit hostage carrier — risk to hostage");
    }

    private void CheckFollowDistance()
    {
        if (hostageCarrier == null || hostageCarrier.player == null)
            return;

        float lead = hostageCarrier.distanceTravelled - hostageCarrier.player.distanceTravelled;
        currentPathGap = Mathf.Max(0f, lead);

        float worldDist = Vector3.Distance(
            hostageCarrier.transform.position,
            hostageCarrier.player.transform.position);

        if (currentPathGap > maxFollowDistance)
        {
            followZone = FollowZone.Lost;
            TryPlayEscapeAlert();
            if (farZoneEnterTime < 0f)
                farZoneEnterTime = Time.time;

            if (Time.time - farZoneEnterTime >= farFailDelay)
                FailMission($"Lost hostage — distance {currentPathGap:F1} > {maxFollowDistance}");
            return;
        }

        farZoneEnterTime = -1f;
        followZone = ResolveZone(currentPathGap, worldDist);
        TryPlayEscapeAlert();
    }

    private FollowZone ResolveZone(float lead, float worldDist)
    {
        float nearLimit = closeFollowDistance;
        float farLimit = riskFollowDistance;

        if (followZone == FollowZone.Near)
            nearLimit += ZoneHysteresis;
        if (followZone == FollowZone.Far)
            farLimit -= ZoneHysteresis;
        else if (followZone == FollowZone.Risk)
            farLimit += ZoneHysteresis;

        bool isNear = lead <= nearLimit || worldDist <= closeWorldDistance;
        if (isNear)
            return FollowZone.Near;
        if (lead > farLimit)
            return FollowZone.Far;
        return FollowZone.Risk;
    }

    private void TryPlayEscapeAlert()
    {
        if (alertStopPlayed)
            return;
        // Don't fire the "stop them" VO right as the chase starts — it feels like an instant fail.
        if (chaseStartedAt < 0f || Time.time - chaseStartedAt < AlertGraceSeconds)
            return;
        // Only the real escape (LOST) should shout; RISK is a HUD warning only.
        if (followZone != FollowZone.Lost)
            return;

        alertStopPlayed = true;
        AudioClip clip = LocalizedVoiceClips.Pick(alertStopClipPtBr, alertStopClip);
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }

    private void TryPlayTimeOverWarning()
    {
        if (timeOverPlayed || timeRemaining > TimeWarningThreshold)
            return;

        timeOverPlayed = true;
        AudioClip clip = LocalizedVoiceClips.Pick(timeOverClipPtBr, timeOverClip);
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }

    private void TryActivateRoadblock()
    {
        if (gameplayManager == null || tunnelSpawned)
            return;

        // Igual Fast Response: polícia na última volta
        if (gameplayManager.currentLap < lapsToRoadblock - 1)
            return;

        if (ActivatePoliceTunnel())
        {
            tunnelSpawned = true;
            roadblockActive = true;
            Debug.Log($"[Rescue] Police roadblock activated on lap {gameplayManager.currentLap}/{lapsToRoadblock}");
        }
    }

    /// <summary>
    /// Ativa os carros de polícia no túnel final — mesmo fluxo da Fast Response.
    /// </summary>
    private bool ActivatePoliceTunnel()
    {
        PathGenerator pathGenerator = PathGenerator.instance;
        if (pathGenerator == null || pathGenerator.StartTunnel == null)
        {
            Debug.LogWarning("[Rescue] StartTunnel não encontrado");
            return false;
        }

        PoliceTunnel tunnel = pathGenerator.StartTunnel.GetComponent<PoliceTunnel>();
        if (tunnel == null)
            tunnel = pathGenerator.StartTunnel.GetComponentInChildren<PoliceTunnel>(true);

        if (tunnel == null)
        {
            Debug.LogWarning("[Rescue] PoliceTunnel component not found in StartTunnel");
            return false;
        }

        tunnel.ActivatePolice();
        Debug.Log("[Rescue] Police activated in final tunnel");
        return true;
    }

    private bool IsNearTunnel(Transform target, float worldRadius)
    {
        PathGenerator pathGenerator = PathGenerator.instance;
        if (pathGenerator == null || pathGenerator.StartTunnel == null || target == null)
            return false;

        float worldDist = Vector3.Distance(target.position, pathGenerator.StartTunnel.transform.position);
        if (worldDist <= worldRadius)
            return true;

        if (pathGenerator.pathCreatorInstance == null || pathGenerator.pathCreatorInstance.path == null)
            return false;

        float pathLen = pathGenerator.pathCreatorInstance.path.length;
        if (pathLen <= 1f)
            return false;

        // Player/NPC perto do fim do path
        CarFollowPath follow = target.GetComponentInParent<CarFollowPath>();
        EnemyCarFollowPath enemy = target.GetComponentInParent<EnemyCarFollowPath>();
        float distTravelled = follow != null ? follow.distanceTravelled
            : enemy != null ? enemy.distanceTravelled : -1f;

        if (distTravelled < 0f)
            return false;

        float localDist = distTravelled % pathLen;
        return localDist >= pathLen - tunnelWinPathDistance;
    }

    private void CheckRoadblockWin()
    {
        if (hostageCarrier == null)
            return;

        // Vitória se o sequestrador chega no bloqueio
        if (IsNearTunnel(hostageCarrier.transform, tunnelWinRadius))
        {
            WinMission();
            return;
        }

        // Ou se o player chega no túnel ainda acompanhando (não Lost)
        if (playerCar != null
            && playerCar.Follow != null
            && IsNearTunnel(playerCar.Follow.transform, tunnelWinRadius)
            && followZone != FollowZone.Lost)
        {
            WinMission();
        }
    }

    private void WinMission()
    {
        if (missionEnded)
            return;

        missionEnded = true;
        OnMissionEnd();
        Debug.Log("[Rescue] Hostage secured at roadblock!");
        if (gameplayManager != null)
            gameplayManager.EndGameplay(true);
    }

    private void FailMission(string reason)
    {
        if (missionEnded)
            return;

        missionEnded = true;
        Debug.Log($"[Rescue] Failed — {reason}");
        OnMissionEnd();
        if (gameplayManager != null)
            gameplayManager.EndGameplay(false);
    }

    private void CacheHudDefaultColors()
    {
        if (hudDefaultColorsCached)
            return;

        if (timerText != null)
            timerDefaultColor = timerText.color;
        if (statusText != null)
            statusDefaultColor = statusText.color;

        hudDefaultColorsCached = timerText != null || statusText != null;
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        CacheHudDefaultColors();

        float display = Mathf.Max(0f, timeRemaining);
        int minutes = (int)(display / 60f);
        int seconds = (int)(display % 60f);
        timerText.text = $"{minutes:D2}:{seconds:D2}";
        timerText.color = display <= TimeWarningThreshold ? Color.red : timerDefaultColor;
    }

    private void UpdateProgressDisplay()
    {
        if (progressPercentageText == null || lapsToRoadblock <= 0 || gameplayManager == null)
            return;

        float progress = (gameplayManager.currentLap / lapsToRoadblock) * 100f;
        progress = Mathf.Clamp(progress, 0f, 100f);
        progressPercentageText.text = $"{progress:F0}%";
    }

    private void UpdateStatusDisplay()
    {
        CacheHudDefaultColors();

        string zone;
        Color color = statusDefaultColor;

        if (followZone == FollowZone.Lost)
        {
            zone = "LOST";
            color = Color.red;
        }
        else if (followZone == FollowZone.Near)
        {
            zone = "NEAR";
            color = new Color(1f, 0.85f, 0.2f);
        }
        else if (followZone == FollowZone.Risk)
        {
            zone = "RISK";
            color = new Color(1f, 0.55f, 0.1f);
        }
        else if (roadblockActive)
        {
            zone = "ROADBLOCK";
            color = new Color(0.35f, 1f, 0.45f);
        }
        else
        {
            zone = "FAR";
            color = statusDefaultColor;
        }

        // Mesmo padrão do Time: label fixo à esquerda, valor à direita
        if (statusLabelText != null)
            statusLabelText.text = "Status:";

        if (statusText != null)
        {
            statusText.text = zone;
            statusText.color = color;
        }
    }

    private void ReduceTrafficForRescue()
    {
        TrafficSpawner trafficSpawner = FindObjectOfType<TrafficSpawner>();
        if (trafficSpawner == null)
            return;

        // ~45% a menos de trânsito — missão é de gerenciamento, não de batida
        trafficSpawner.ReduceAmountForRescue();
    }

    private void ActivateMissionHuds(bool activate)
    {
        if (missionHudVisuals == null)
            return;

        foreach (GameObject hudVisual in missionHudVisuals)
        {
            if (hudVisual != null)
                hudVisual.SetActive(activate);
        }
    }

    // --- Powerups ---

    private IEnumerator EnsureRescuePowerUpSpawning()
    {
        if (rescueNpcBoostPrefab == null && rescueNpcSlowPrefab == null)
        {
            Debug.LogWarning("[Rescue] Nenhum prefab de NPC powerup configurado!");
            // Still enable global spawner for Health/Shield after intro.
            yield return GameplayManager.WaitUntilVehicleSpawnAllowed();
            if (!missionEnded)
                ConfigureGlobalSpawnerForRescue();
            yield break;
        }

        // Same timing as the hostage: after the whole intro, not mid-camera.
        while (rescueSpawnFinished == false && !missionEnded)
            yield return null;
        if (missionEnded)
            yield break;

        yield return new WaitUntil(() =>
            PathGenerator.instance != null
            && PathGenerator.instance.pathCreatorInstance != null
            && PathGenerator.instance.pathCreatorInstance.path != null
            && PathGenerator.instance.pathCreatorInstance.path.length > 10f);

        if (missionEnded)
            yield break;

        ConfigureGlobalSpawnerForRescue();

        if (powerUpHolder == null)
        {
            var holderGo = new GameObject("RescuePowerUpHolder");
            powerUpHolder = holderGo.transform;
        }

        PathCreator pathCreator = PathGenerator.instance.pathCreatorInstance;
        SubscribePath(pathCreator);
        SpawnPowerUpsAlongPath();
    }

    private void ConfigureGlobalSpawnerForRescue()
    {
        MultipleObjectSpawner globalSpawner = MultipleObjectSpawner.FindGameplayPowerupSpawner();
        if (globalSpawner == null)
            return;

        // Remove only cumulative SpeedPowerUp; keep Health/Shield
        if (globalSpawner.prefabs != null && globalSpawner.prefabs.Length > 0)
        {
            var filtered = new List<GameObject>();
            foreach (GameObject prefab in globalSpawner.prefabs)
            {
                if (prefab == null) continue;
                if (prefab.GetComponent<SpeedPowerUp>() != null) continue;
                filtered.Add(prefab);
            }
            if (filtered.Count > 0)
                globalSpawner.prefabs = filtered.ToArray();
        }

        globalSpawner.gameObject.SetActive(true);
    }

    private void SubscribePath(PathCreator pathCreator)
    {
        if (subscribedPathCreator == pathCreator)
            return;

        UnsubscribePath();
        subscribedPathCreator = pathCreator;
        if (subscribedPathCreator != null)
            subscribedPathCreator.pathUpdated += OnPathUpdated;
    }

    private void UnsubscribePath()
    {
        if (subscribedPathCreator != null)
        {
            subscribedPathCreator.pathUpdated -= OnPathUpdated;
            subscribedPathCreator = null;
        }
    }

    private void OnPathUpdated()
    {
        if (missionEnded)
            return;

        // Path/túnel mudou: sincroniza NPC e evita fail falso por distância
        pathRegenGraceUntil = Time.time + 3f;
        PlaceHostageForChase(PathRegenLead);

        // Reaplica polícia no túnel reposicionado (igual Fast Response no fim)
        if (tunnelSpawned)
            ActivatePoliceTunnel();

        SpawnPowerUpsAlongPath();
    }

    private void SpawnPowerUpsAlongPath()
    {
        CleanupSpawnedPowerUps();

        if (rescueNpcBoostPrefab == null || rescueNpcSlowPrefab == null)
        {
            Debug.LogWarning("[Rescue] Precisa dos dois prefabs (boost + slow) para spawn em pares.");
            return;
        }

        PathGenerator pathGenerator = PathGenerator.instance;
        if (pathGenerator == null || pathGenerator.pathCreatorInstance == null)
            return;

        VertexPath path = pathGenerator.pathCreatorInstance.path;
        if (path == null || path.length <= 10f)
            return;

        int pairCount = Random.Range(minPowerUpPairs, maxPowerUpPairs + 1);
        float minDist = path.length * 0.18f;
        float maxDist = path.length * 0.88f;
        float span = Mathf.Max(maxDist - minDist, 1f);
        // Espaça bem os pares ao longo do path (não a cada segundo)
        float step = span / (pairCount + 1);

        // Começa com um lado aleatório; pares seguintes tendem a alternar
        bool boostOnLeft = Random.value < 0.5f;

        for (int i = 0; i < pairCount; i++)
        {
            float dst = minDist + step * (i + 1);
            // Pequena variação pra não ficar em linha reta perfeita
            dst += Random.Range(-step * 0.15f, step * 0.15f);
            dst = Mathf.Clamp(dst, minDist, maxDist);

            // ~65% de chance de alternar lado a cada par
            if (i > 0 && Random.value < 0.65f)
                boostOnLeft = !boostOnLeft;

            GameObject leftPrefab = boostOnLeft ? rescueNpcBoostPrefab : rescueNpcSlowPrefab;
            GameObject rightPrefab = boostOnLeft ? rescueNpcSlowPrefab : rescueNpcBoostPrefab;

            SpawnPowerUpAt(path, dst, -sideOffset, leftPrefab);
            SpawnPowerUpAt(path, dst, sideOffset, rightPrefab);
        }

        Debug.Log($"[Rescue] NPC powerup pairs on path: {pairCount} ({spawnedPowerUps.Count} pickups)");
    }

    private void SpawnPowerUpAt(VertexPath path, float distance, float lateralOffset, GameObject prefab)
    {
        if (prefab == null)
            return;

        Vector3 point = path.GetPointAtDistance(distance, EndOfPathInstruction.Loop);
        Quaternion rot = path.GetRotationAtDistance(distance, EndOfPathInstruction.Loop);
        Vector3 normal = path.GetNormalAtDistance(distance, EndOfPathInstruction.Loop);
        point += normal * lateralOffset;
        point.y += heightOffset;

        Quaternion rotation = rot * Quaternion.Euler(0f, 0f, 90f);
        Transform parent = powerUpHolder != null ? powerUpHolder : null;
        GameObject powerUp = Instantiate(prefab, point, rotation, parent);
        spawnedPowerUps.Add(powerUp);
    }

    private void CleanupSpawnedPowerUps()
    {
        foreach (GameObject powerUp in spawnedPowerUps)
        {
            if (powerUp != null)
                Destroy(powerUp);
        }
        spawnedPowerUps.Clear();
    }

    private void OnMissionEnd()
    {
        if (hostageCarrier != null && hostageCarrier.damage != null)
            hostageCarrier.damage.onDamage -= OnHostageHit;

        UnhookPlayerDamage();
        ClearPlayerChaseLimit();
        UnsubscribePath();
        ActivateMissionHuds(false);
        CleanupSpawnedPowerUps();

        if (powerUpHolder != null)
            Destroy(powerUpHolder.gameObject);
        powerUpHolder = null;

        if (ActiveHostageCarrier == hostageCarrier)
            ActiveHostageCarrier = null;

        if (statusLabelText != null)
            statusLabelText.text = "Total Enemy:";
    }
}
