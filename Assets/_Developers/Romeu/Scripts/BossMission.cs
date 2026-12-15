using _Developers.Vitor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BossMission : MonoBehaviour
{
    public GameplayManager gameplayManager;
    public bool allowChaoticTraffic = true;
    public EnemyCarFollowPath[] enemies;
    public EnemySpawner enemySpawner;

    [Header("Boss combat")]
    [SerializeField] private int hitsToWin = 10;
    [SerializeField] private GameObject barrelThrowablePrefab;
    [SerializeField] private GameObject pianoHazardPrefab;
    [SerializeField] private GameObject dropEffectPrefab;

    [Header("HUD")]
    [SerializeField] private TextMeshProUGUI hitsStatusText;
    [SerializeField] private TextMeshProUGUI hitsLabelText;
    [SerializeField] private GameObject[] missionHudVisuals;
    [SerializeField] private string hitsLabel = "Hits in Boss:";
    [SerializeField] private string defaultEnemyLabel = "Total Enemy:";

    List<EnemyCarFollowPath> enemyInstances = new();
    public int destroyedEnemies = 0;
    public int hitsLanded = 0;

    private bool missionEnded;
    private Transform dropHolder;
    private BossDropController dropController;

    public bool IsMissionEnded => missionEnded;
    public static BossMission Active { get; private set; }
    public int pianoHits;

    [SerializeField] private GameObject pianoGroundEffectPrefab;
    [SerializeField] private GameObject pianoPlayerEffectPrefab;

    void OnEnable()
    {
        if (SceneControl.instance != null)
        {
            if (SceneControl.instance.currentMission != MissionType.Boss)
            {
                Destroy(this.gameObject);
            }
        }
    }

    void OnDisable()
    {
        if (Active == this)
            Active = null;
        if (dropController != null)
            dropController.StopDrops();
        RestoreHudLabel();
    }

    public void PlayPianoGroundImpact(Vector3 point)
    {
        BossDropController.SpawnBurst(point, new Color(0.55f, 0.45f, 0.35f), 1.1f);
        GameObject prefab = pianoGroundEffectPrefab != null ? pianoGroundEffectPrefab : null;
        if (prefab == null && dropController != null)
            prefab = dropController.DropEffectPrefab;
        if (prefab != null)
        {
            GameObject fx = Instantiate(prefab, point, Quaternion.identity);
            Destroy(fx, 2.5f);
        }
    }

    public void RegisterPianoPlayerHit(Vector3 point)
    {
        if (missionEnded)
            return;

        pianoHits++;
        BossDropController.SpawnBurst(point, new Color(1f, 0.2f, 0.55f), 0.85f);
        GameObject prefab = pianoPlayerEffectPrefab != null ? pianoPlayerEffectPrefab : null;
        if (prefab == null && dropController != null)
            prefab = dropController.DropEffectPrefab;
        if (prefab != null)
        {
            GameObject fx = Instantiate(prefab, point, Quaternion.identity);
            fx.transform.localScale = Vector3.one * 1.4f;
            Destroy(fx, 2.5f);
        }

        Debug.Log($"[Boss] Piano hit player {pianoHits}/3");
        if (pianoHits >= 3)
            FailMission("Third piano impact");
    }

    private void FailMission(string reason)
    {
        if (missionEnded)
            return;

        missionEnded = true;
        Debug.Log($"[Boss] Failed — {reason}");
        OnMissionEnd();
        if (gameplayManager != null)
            gameplayManager.EndGameplay(false);
    }

    void Start()
    {
        if (SceneControl.instance != null && SceneControl.instance.currentMission != MissionType.Boss)
            return;

        Active = this;
        pianoHits = 0;
        enemyInstances.Clear();
        hitsLanded = 0;
        destroyedEnemies = 0;
        missionEnded = false;

        if (gameplayManager == null)
            gameplayManager = FindObjectOfType<GameplayManager>();
        if (enemySpawner == null)
            enemySpawner = FindObjectOfType<EnemySpawner>();

        StartCoroutine(SpawnBossWhenAllowed());

        UpdateHitsDisplay();
        ApplyBossHudLabel();
        ActivateMissionHuds(true);
        StartCoroutine(SetupBossCombat());
    }

    private IEnumerator SpawnBossWhenAllowed()
    {
        yield return GameplayManager.WaitUntilVehicleSpawnAllowed();
        if (missionEnded || enemySpawner == null)
            yield break;

        GameDifficulty.Load();
        int scaledHits = Mathf.Max(4, Mathf.RoundToInt(hitsToWin * GameDifficulty.BossHitsScale));

        enemyInstances.AddRange(enemySpawner.SpawnEnemies(enemies));

        foreach (EnemyCarFollowPath enemy in enemyInstances)
        {
            if (enemy == null)
                continue;

            enemy.ConfigureBossPacing();

            if (enemy.damage != null)
            {
                enemy.damage.ignorePlayerRamming = true;
                enemy.damage.maxHits = scaledHits;
                enemy.damage.onDamage += OnBossHit;
                enemy.damage.onDie = OnBossDefeated;
            }

            dropController = enemy.GetComponent<BossDropController>();
            if (dropController == null)
                dropController = enemy.gameObject.AddComponent<BossDropController>();
        }

        UpdateHitsDisplay();
    }

    private IEnumerator SetupBossCombat()
    {
        yield return new WaitUntil(() =>
            PathGenerator.instance != null
            && PathGenerator.instance.pathCreatorInstance != null
            && PathGenerator.instance.pathCreatorInstance.path != null
            && PathGenerator.instance.pathCreatorInstance.path.length > 10f);

        if (missionEnded)
            yield break;

        float wait = 20f;
        while (enemyInstances.Count == 0 && wait > 0f && !missionEnded)
        {
            wait -= Time.deltaTime;
            yield return null;
        }

        ConfigureGlobalSpawnerForBoss();

        if (dropHolder == null)
        {
            var holderGo = new GameObject("BossDropHolder");
            dropHolder = holderGo.transform;
        }

        Transform playerTransform = gameplayManager != null && gameplayManager.playerCar != null
            ? gameplayManager.playerCar.transform
            : null;

        EnemyDamage bossDamage = enemyInstances.Count > 0 ? enemyInstances[0].damage : null;

        if (dropController != null)
        {
            dropController.Configure(
                barrelThrowablePrefab,
                pianoHazardPrefab,
                dropEffectPrefab,
                playerTransform,
                bossDamage,
                dropHolder);
            dropController.BeginDrops();
        }
    }

    private void OnBossHit()
    {
        if (missionEnded)
            return;

        hitsLanded++;
        UpdateHitsDisplay();
    }

    private void OnBossDefeated()
    {
        if (missionEnded)
            return;

        missionEnded = true;
        destroyedEnemies++;

        foreach (EnemyCarFollowPath enemy in enemyInstances)
        {
            if (enemy != null)
                enemy.gameObject.SetActive(false);
        }

        OnMissionEnd();
        if (gameplayManager != null)
            gameplayManager.EndGameplay(true);
    }

    private void ConfigureGlobalSpawnerForBoss()
    {
        MultipleObjectSpawner globalSpawner = MultipleObjectSpawner.FindGameplayPowerupSpawner();
        if (globalSpawner == null)
            return;

        // Mantem Vida/Shield; remove SpeedPowerUp acumulativo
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

    private void UpdateHitsDisplay()
    {
        if (hitsStatusText != null)
        {
            int shownHits = Mathf.Max(4, Mathf.RoundToInt(hitsToWin * GameDifficulty.BossHitsScale));
            hitsStatusText.text = $"{hitsLanded}/{shownHits}";
        }
    }

    private void ApplyBossHudLabel()
    {
        ResolveHitsLabel();
        if (hitsLabelText != null)
            hitsLabelText.text = hitsLabel;
    }

    private void RestoreHudLabel()
    {
        ResolveHitsLabel();
        if (hitsLabelText != null)
            hitsLabelText.text = defaultEnemyLabel;
    }

    private void ResolveHitsLabel()
    {
        if (hitsLabelText != null || hitsStatusText == null)
            return;

        // TotalEnemyText é filho do TotalEnemyLabel no canvas compartilhado
        hitsLabelText = hitsStatusText.transform.parent != null
            ? hitsStatusText.transform.parent.GetComponent<TextMeshProUGUI>()
            : null;
    }

    private void ActivateMissionHuds(bool activate)
    {
        if (missionHudVisuals == null || missionHudVisuals.Length == 0)
            return;

        foreach (GameObject hudVisual in missionHudVisuals)
        {
            if (hudVisual != null)
                hudVisual.SetActive(activate);
        }
    }

    private void OnMissionEnd()
    {
        if (dropController != null)
            dropController.StopDrops();

        if (Active == this)
            Active = null;

        RestoreHudLabel();
        ActivateMissionHuds(false);

        if (dropHolder != null)
        {
            Destroy(dropHolder.gameObject);
            dropHolder = null;
        }
    }
}
