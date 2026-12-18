using System;
using System.Collections;
using System.Collections.Generic;
using PathCreation;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Developers.Vitor
{
    public class TrafficSpawner : MonoBehaviour
    {
        public TrafficCarFollowPath[] trafficCarPrefabs;
        // public float[] spawnPoints;
        public float minXOffset = -5f;
        public float maxXOffset = 5f;
        private PathGenerator _pathGenerator;
        public int amountSpawn = 18;
        public int minSpawnDist = 14;
        public int maxSpawnDist = 70;
        public bool goSameDirection = false;
        private int direction = 1;

        // Distâncias de segurança para evitar spawn perto do início e fim
        public float startSafetyDistance = 30f;
        public float endSafetyDistance = 30f;
        // Distância de bloqueio próximo ao tunnel (evitar spawn antes do player ter visão)
        public float tunnelBlockDistance = 50f;
        private GameplayManager _gameplayManager;

        [Tooltip("On mobile, amountSpawn is scaled by this factor (min 4 cars).")]
        [SerializeField] private float mobileSpawnScale = 0.5f;
        [Tooltip("Max concurrent looping traffic engine AudioSources on mobile.")]
        [SerializeField] private int mobileMaxEngineAudio = 3;
        private int _activeEngineAudioCount;

        const float MinCameraSpawnSeparation = 58f;
        const float MinRefillSpawnSeparation = 48f;

        readonly List<TrafficCarFollowPath> spawned = new List<TrafficCarFollowPath>();
        readonly HashSet<int> tunnelCars = new HashSet<int>();
        bool initialSpawnDone;
        bool difficultyApplied;
        int spawnSequence;
        float tunnelRefreshTimer;
        float despawnDistance;

        private void Awake()
        {
            _pathGenerator = GetComponent<PathGenerator>();
            _gameplayManager = FindObjectOfType<GameplayManager>();
            ApplyMobileSpawnBudget();
        }

        private void Start()
        {
            GameDifficulty.Load();
            // Easy = same as player; Medium = opposite; Hard/Chaos = per-lane (set at spawn).
            goSameDirection = GameDifficulty.Current == DifficultyMode.Easy;
            direction = GameDifficulty.Current == DifficultyMode.Easy ? 1 : -1;
            Debug.Log($"[TrafficSpawner] Difficulty {GameDifficulty.Current}, goSameDirection={goSameDirection}");

            // Aguardar o fim da introdução antes de spawnar traffic
            StartCoroutine(SpawnTrafficAfterIntro());
        }

        /// <summary>Called by Rescue before traffic is spawned.</summary>
        public void ReduceAmountForRescue()
        {
            int reduced = Mathf.Max(5, Mathf.RoundToInt(amountSpawn * 0.55f));
            Debug.Log($"[Rescue] Traffic reduzido: {amountSpawn} -> {reduced}");
            amountSpawn = reduced;
        }

        private void ApplyMobileSpawnBudget()
        {
            if (!MobileRuntimeHardening.IsMobileRuntime())
                return;

            int before = amountSpawn;
            amountSpawn = Mathf.Max(4, Mathf.RoundToInt(amountSpawn * mobileSpawnScale));
            if (amountSpawn != before)
                Debug.Log($"[TrafficSpawner] Mobile traffic budget: {before} -> {amountSpawn}");
        }

        private void ApplyDifficultyBudget()
        {
            if (difficultyApplied)
                return;

            difficultyApplied = true;
            GameDifficulty.Load();
            int before = amountSpawn;
            amountSpawn = GameDifficulty.ScaleCount(amountSpawn);
            if (amountSpawn != before)
                Debug.Log($"[TrafficSpawner] Difficulty traffic budget: {before} -> {amountSpawn}");
        }

        private IEnumerator SpawnTrafficAfterIntro()
        {
            Debug.Log("TrafficSpawner: Aguardando término da introdução...");

            // Let mission Start adjust amountSpawn before the intro wait finishes.
            yield return null;

            // Aguardar a introdução terminar
            if (_gameplayManager != null)
            {
                while (!_gameplayManager.isIntroPlaying && !_gameplayManager.HasGameplayEnded)
                    yield return null;

                while (!_gameplayManager.CanSpawnVehicles && !_gameplayManager.HasGameplayEnded)
                    yield return null;

                Debug.Log("TrafficSpawner: Áudio da introdução terminou. Spawn antes da curva da câmera.");
            }
            else
            {
                Debug.LogWarning("TrafficSpawner: GameplayManager não encontrado! Iniciando spawn imediatamente...");
            }

            if (_gameplayManager != null && _gameplayManager.HasGameplayEnded)
                yield break;

            if (_pathGenerator != null && _pathGenerator.pathCreatorInstance != null && _pathGenerator.pathCreatorInstance.path != null)
                VehicleSpacing.PathLength = _pathGenerator.pathCreatorInstance.path.length;

            ApplyDifficultyBudget();
            despawnDistance = Mathf.Max(maxSpawnDist * 4f, minSpawnDist + amountSpawn * GameDifficulty.MinimumVehicleSpacing);

            if (_pathGenerator != null && _pathGenerator.pathCreatorInstance != null && _pathGenerator.pathCreatorInstance.path != null)
            {
                float initialLength = _pathGenerator.pathCreatorInstance.path.length;
                SpawnInsideTunnel(4f, Mathf.Max(startSafetyDistance, 36f), GetPlayerDistance());
                SpawnInsideTunnel(Mathf.Max(4f, initialLength - Mathf.Max(endSafetyDistance, 36f)), initialLength - 4f, GetPlayerDistance());
            }

            int remaining = Mathf.Max(0, amountSpawn - CountAliveTraffic());
            bool easy = GameDifficulty.Current == DifficultyMode.Easy;
            for (int i = 0; i < remaining; i++)
            {
                bool preferNear = easy ? i < 2 : i < remaining / 2;
                if (!TrySpawnNearPlayer(false, preferNear) && !TrySpawnNearPlayer(true, preferNear))
                    TrySpawnNearPlayer(true, false);
            }

            initialSpawnDone = true;
            RefreshTunnelTraffic(true);
            SpawnInsideTunnel(4f, Mathf.Max(startSafetyDistance, 36f), GetPlayerDistance());
            float pathLength = _pathGenerator.pathCreatorInstance.path.length;
            SpawnInsideTunnel(Mathf.Max(4f, pathLength - Mathf.Max(endSafetyDistance, 36f)), pathLength - 4f, GetPlayerDistance());
            Debug.Log($"TrafficSpawner: {spawned.Count} carros spawned com sucesso!");
        }

        private void Update()
        {
            if (!initialSpawnDone || _pathGenerator == null || _pathGenerator.pathCreatorInstance == null)
                return;

            if (_gameplayManager != null && (!_gameplayManager.CanSpawnVehicles || _gameplayManager.HasGameplayEnded))
                return;

            MaintainTraffic();
            SeparateGroupedTraffic();

            tunnelRefreshTimer -= Time.deltaTime;
            if (tunnelRefreshTimer <= 0f)
            {
                tunnelRefreshTimer = 0.75f;
                RefreshTunnelTraffic(false);
            }
        }

        void SeparateGroupedTraffic()
        {
            if (_pathGenerator == null || _pathGenerator.pathCreatorInstance == null || _pathGenerator.pathCreatorInstance.path == null)
                return;

            float spacing = GameDifficulty.MinimumVehicleSpacing;
            var path = _pathGenerator.pathCreatorInstance.path;
            bool chaos = GameDifficulty.Current == DifficultyMode.Chaos;

            for (int i = 0; i < spawned.Count; i++)
            {
                TrafficCarFollowPath a = spawned[i];
                if (a == null)
                    continue;

                for (int j = i + 1; j < spawned.Count; j++)
                {
                    TrafficCarFollowPath b = spawned[j];
                    if (b == null)
                        continue;

                    float lateral = Mathf.Abs(a.LaneX - b.LaneX);
                    if (lateral > 2.4f)
                        continue;

                    float gap = VehicleSpacing.PathGap(a.distanceTravelled, b.distanceTravelled);
                    float worldGap = Vector3.Distance(a.transform.position, b.transform.position);
                    float collideAt = chaos ? spacing * 0.9f : spacing;
                    if (gap >= collideAt && worldGap >= collideAt)
                        continue;

                    if (chaos)
                    {
                        // Let them "hit" and weave instead of neatly unstacking.
                        a.SwerveAwayFrom(b.LaneX);
                        b.SwerveAwayFrom(a.LaneX);
                        continue;
                    }

                    if (GameDifficulty.Current == DifficultyMode.Hard && CountNearby(a, spacing) < 3 && CountNearby(b, spacing) < 3)
                        continue;

                    TrafficCarFollowPath rear = a.distanceTravelled <= b.distanceTravelled ? a : b;
                    float shifted = rear.distanceTravelled - (spacing - gap);
                    rear.distanceTravelled = shifted;
                    Vector3 point = path.GetPointAtDistance(rear.distanceTravelled, PathCreation.EndOfPathInstruction.Loop) + new Vector3(0f, rear.yOffset, 0f);
                    if (ValidationUtility.IsValidVector3(point))
                        rear.transform.position = point;
                }
            }
        }

        int CountNearby(TrafficCarFollowPath car, float spacing)
        {
            int count = 0;
            for (int i = 0; i < spawned.Count; i++)
            {
                TrafficCarFollowPath other = spawned[i];
                if (other == null || other == car)
                    continue;

                float gap = Mathf.Abs(car.distanceTravelled - other.distanceTravelled);
                if (VehicleSpacing.PathLength > 1f)
                    gap = Mathf.Min(gap, Mathf.Abs(VehicleSpacing.PathLength - gap));
                if (gap < spacing && Mathf.Abs(car.LaneX - other.LaneX) <= 2.2f)
                    count++;
            }
            return count;
        }

        void MaintainTraffic()
        {
            float playerDistance = GetPlayerDistance();
            for (int i = spawned.Count - 1; i >= 0; i--)
            {
                TrafficCarFollowPath car = spawned[i];
                if (car == null)
                {
                    spawned.RemoveAt(i);
                    continue;
                }

                float separation = VehicleSpacing.PathGap(car.distanceTravelled, playerDistance);
                if (separation <= despawnDistance)
                    continue;

                if (tunnelCars.Contains(car.GetHashCode()) && car.distanceTravelled >= playerDistance - 20f)
                    continue;

                VehicleSpacing.RememberDespawn(car.distanceTravelled);
                VehicleSpacing.Unregister(car.GetHashCode());
                tunnelCars.Remove(car.GetHashCode());
                spawned.RemoveAt(i);
                Destroy(car.gameObject);
            }

            // Keep the budget filled. Failed invisible-only spawns used to thin the road permanently.
            int alive = CountAliveTraffic();
            if (alive > amountSpawn)
                TrimTrafficToBudget(playerDistance);

            alive = CountAliveTraffic();
            int missing = amountSpawn - alive;
            if (missing >= Mathf.Max(3, amountSpawn / 4))
                VehicleSpacing.ClearRecentDespawns();

            int aheadNear = CountTrafficAhead(playerDistance, 60f);
            // Fill ahead without popping into the camera frustum.
            int wantNearAhead = GameDifficulty.Current == DifficultyMode.Easy
                ? 2
                : Mathf.Max(3, amountSpawn / 3);
            int nearMissing = Mathf.Max(0, wantNearAhead - aheadNear);
            for (int i = 0; i < nearMissing; i++)
            {
                if (!TrySpawnNearPlayer(false, preferNearAhead: true))
                    break;
            }

            alive = CountAliveTraffic();
            missing = amountSpawn - alive;
            for (int i = 0; i < missing; i++)
            {
                // Visible fallback only for distant placements — never on the player's nose.
                if (!TrySpawnNearPlayer(false) && !TrySpawnNearPlayer(true))
                    break;
            }
        }

        int CountTrafficAhead(float playerDistance, float maxAhead)
        {
            int count = 0;
            for (int i = 0; i < spawned.Count; i++)
            {
                TrafficCarFollowPath car = spawned[i];
                if (car == null)
                    continue;
                float delta = car.distanceTravelled - playerDistance;
                if (delta > 8f && delta <= maxAhead)
                    count++;
            }
            return count;
        }

        int CountAliveTraffic()
        {
            int count = 0;
            for (int i = 0; i < spawned.Count; i++)
            {
                if (spawned[i] != null)
                    count++;
            }
            return count;
        }

        void TrimTrafficToBudget(float playerDistance)
        {
            while (CountAliveTraffic() > amountSpawn)
            {
                int farthest = -1;
                float best = -1f;
                for (int i = 0; i < spawned.Count; i++)
                {
                    TrafficCarFollowPath car = spawned[i];
                    if (car == null)
                        continue;

                    float separation = VehicleSpacing.PathGap(car.distanceTravelled, playerDistance);
                    if (separation > best)
                    {
                        best = separation;
                        farthest = i;
                    }
                }

                if (farthest < 0)
                    break;

                TrafficCarFollowPath extra = spawned[farthest];
                VehicleSpacing.RememberDespawn(extra.distanceTravelled);
                VehicleSpacing.Unregister(extra.GetHashCode());
                tunnelCars.Remove(extra.GetHashCode());
                spawned.RemoveAt(farthest);
                Destroy(extra.gameObject);
            }
        }

        bool TrySpawnNearPlayer(bool allowVisibleFallback, bool preferNearAhead = false)
        {
            if (_pathGenerator == null || _pathGenerator.pathCreatorInstance == null || _pathGenerator.pathCreatorInstance.path == null)
                return false;
            if (trafficCarPrefabs == null || trafficCarPrefabs.Length == 0)
                return false;
            if (CountAliveTraffic() >= amountSpawn)
                return false;

            float pathLength = _pathGenerator.pathCreatorInstance.path.length;
            float playerDistance = GetPlayerDistance();
            // After the opening wave, keep refill spawns well away so cars don't pop beside the player.
            bool refill = initialSpawnDone;
            float minDistance = refill
                ? Mathf.Max(minSpawnDist, MinRefillSpawnSeparation)
                : Mathf.Max(minSpawnDist, 22f);
            float maxDistance = Mathf.Max(maxSpawnDist, minDistance + 16f);
            float farBand = Mathf.Max(maxDistance, minDistance + amountSpawn * GameDifficulty.MinimumVehicleSpacing * 0.4f);
            float nearBand = Mathf.Clamp(Mathf.Max(72f, minDistance + 18f), minDistance + 12f, farBand);

            for (int attempt = 0; attempt < 28; attempt++)
            {
                bool easySpread = GameDifficulty.Current == DifficultyMode.Easy && !preferNearAhead;
                bool forceNear = preferNearAhead || (!easySpread && attempt < 10);
                bool ahead = preferNearAhead || attempt < 20 || attempt % 4 != 0;
                float bandMax = forceNear ? nearBand : farBand;
                float offset = Random.Range(minDistance, bandMax);
                float candidate = playerDistance + (ahead ? offset : -offset);
                candidate = Mathf.Clamp(candidate, startSafetyDistance, Mathf.Max(startSafetyDistance + 1f, pathLength - endSafetyDistance));

                if (Mathf.Abs(candidate - playerDistance) < minDistance)
                    continue;

                float lane = PickLaneOffset(false);
                int spawnDirection = ChooseDirectionForLane(lane);
                float speed = 5f * GameDifficulty.TrafficSpeedScale;
                // Keep the spacing search from sliding the car back into the player's bubble.
                float searchMin = preferNearAhead || ahead
                    ? Mathf.Max(startSafetyDistance, playerDistance + minDistance)
                    : startSafetyDistance;
                float searchMax = preferNearAhead
                    ? Mathf.Min(pathLength - endSafetyDistance, playerDistance + nearBand + 16f)
                    : (ahead
                        ? pathLength - endSafetyDistance
                        : Mathf.Min(pathLength - endSafetyDistance, playerDistance - minDistance));
                if (!ahead && searchMax <= searchMin)
                {
                    searchMin = startSafetyDistance;
                    searchMax = Mathf.Max(startSafetyDistance + 1f, playerDistance - minDistance);
                }
                if (searchMax <= searchMin)
                    continue;

                if (!VehicleSpacing.TryFindFreeDistance(candidate, searchMin, searchMax, speed, spawnDirection, out float spawnDistance))
                    continue;

                float separation = Mathf.Abs(spawnDistance - playerDistance);
                if (separation < minDistance)
                    continue;

                bool visible = IsVisibleToPlayerCamera(spawnDistance);
                // Refills: hard floor even off-camera. Visible: even farther.
                if (refill && separation < MinRefillSpawnSeparation)
                    continue;
                if (visible && separation < MinCameraSpawnSeparation)
                    continue;
                if (visible && !allowVisibleFallback)
                    continue;

                SpawnTrafficCar(spawnDistance, spawnDirection, false, lane);
                return true;
            }

            return false;
        }

        void RefreshTunnelTraffic(bool force)
        {
            if (_pathGenerator == null || _pathGenerator.pathCreatorInstance == null || _pathGenerator.pathCreatorInstance.path == null)
                return;

            float pathLength = _pathGenerator.pathCreatorInstance.path.length;
            float playerDistance = GetPlayerDistance();
            float approach = Mathf.Max(tunnelBlockDistance, 80f);

            bool nearStart = playerDistance <= approach + 40f;
            bool nearEnd = pathLength - playerDistance <= approach + 40f;
            if (!force && !nearStart && !nearEnd)
                return;

            if (nearStart || force)
                SpawnInsideTunnel(4f, Mathf.Max(startSafetyDistance, 36f), playerDistance);
            if (nearEnd || force)
                SpawnInsideTunnel(Mathf.Max(4f, pathLength - Mathf.Max(endSafetyDistance, 36f)), pathLength - 4f, playerDistance);
        }

        void SpawnInsideTunnel(float from, float to, float playerDistance)
        {
            float pathLength = _pathGenerator.pathCreatorInstance.path.length;
            from = Mathf.Clamp(from, 2f, pathLength - 2f);
            to = Mathf.Clamp(to, 2f, pathLength - 2f);
            if (to < from)
            {
                float swap = from;
                from = to;
                to = swap;
            }

            int wanted = 2;
            int placed = CountTunnelCarsInRange(from, to);
            float cursor = from + 4f;
            int guard = 0;
            while (placed < wanted && cursor <= to && guard < 12)
            {
                if (CountAliveTraffic() >= amountSpawn)
                    break;
                guard++;
                float lane = PickLaneOffset(true);
                int spawnDirection = ChooseDirectionForLane(lane);
                float speed = 5f * GameDifficulty.TrafficSpeedScale;
                if (VehicleSpacing.TryFindFreeDistance(cursor, from, to, speed, spawnDirection, out float spawnDistance)
                    && (!IsVisibleToPlayerCamera(spawnDistance) || Mathf.Abs(spawnDistance - playerDistance) > MinCameraSpawnSeparation))
                {
                    SpawnTrafficCar(spawnDistance, spawnDirection, true, lane);
                    placed++;
                    cursor = spawnDistance + GameDifficulty.MinimumVehicleSpacing;
                }
                else
                {
                    cursor += GameDifficulty.MinimumVehicleSpacing * 0.5f;
                }
            }
        }

        int CountTunnelCarsInRange(float from, float to)
        {
            int count = 0;
            for (int i = 0; i < spawned.Count; i++)
            {
                TrafficCarFollowPath car = spawned[i];
                if (car == null || !tunnelCars.Contains(car.GetHashCode()))
                    continue;
                float distance = car.distanceTravelled;
                if (VehicleSpacing.PathLength > 1f)
                    distance = Mathf.Repeat(distance, VehicleSpacing.PathLength);
                if (distance >= from && distance <= to)
                    count++;
            }
            return count;
        }

        float GetPlayerDistance()
        {
            if (_pathGenerator != null && _pathGenerator.carFollowPath != null)
                return _pathGenerator.carFollowPath.distanceTravelled;

            GameplayManager manager = _gameplayManager != null ? _gameplayManager : FindObjectOfType<GameplayManager>();
            if (manager != null && manager.playerCar != null && manager.playerCar.Follow != null)
                return manager.playerCar.Follow.distanceTravelled;
            return 0f;
        }

        bool IsVisibleToPlayerCamera(float spawnDistance)
        {
            Camera camera = null;
            GameplayManager manager = _gameplayManager != null ? _gameplayManager : FindObjectOfType<GameplayManager>();
            if (manager != null && manager.playerCar != null)
                camera = manager.playerCar.GetComponentInChildren<Camera>(true);
            if (camera == null)
                camera = Camera.main;
            if (camera == null || !camera.isActiveAndEnabled)
                return false;

            Vector3 point = _pathGenerator.pathCreatorInstance.path.GetPointAtDistance(spawnDistance, EndOfPathInstruction.Stop);
            Vector3 viewport = camera.WorldToViewportPoint(point);
            return viewport.z > 0.5f && viewport.x > -0.05f && viewport.x < 1.05f && viewport.y > -0.05f && viewport.y < 1.05f;
        }

        private float GetSafeSpawnDistance()
        {
            // Gerar distância de spawn com zonas de segurança
            float pathLength = _pathGenerator.pathCreatorInstance.path.length;
            float safeMinDist = startSafetyDistance;
            float safeMaxDist = pathLength - endSafetyDistance;

            // Garantir que há espaço suficiente para spawn
            if (safeMaxDist <= safeMinDist)
            {
                safeMaxDist = pathLength;
            }

            // Gerar distância aleatória dentro da zona segura
            float spawnDistance = Random.Range(safeMinDist, safeMaxDist);

            // Evitar spawn muito perto do tunnel (final do caminho)
            // Se o spawn ficar muito perto do final, afastar mais
            if (spawnDistance > pathLength - tunnelBlockDistance)
            {
                spawnDistance = pathLength - tunnelBlockDistance - 5f;

                // Se ainda não conseguir lugar seguro, tentar no início
                if (spawnDistance < safeMinDist)
                {
                    spawnDistance = safeMinDist + Random.Range(5f, 20f);
                }
            }

            return spawnDistance;
        }

        private void SpawnTrafficCar(float spawnDistance, int spawnDirection, bool insideTunnel, float lane)
        {
            Vector3 spawnPosition = _pathGenerator.pathCreatorInstance.path.GetPointAtDistance(spawnDistance, EndOfPathInstruction.Reverse);
            if (!ValidationUtility.IsValidVector3(spawnPosition))
                return;

            TrafficCarFollowPath selectedTrafficCarPrefab = trafficCarPrefabs[Random.Range(0, trafficCarPrefabs.Length)];
            TrafficCarFollowPath trafficCarInstance = Instantiate(selectedTrafficCarPrefab, spawnPosition, Quaternion.identity);
            trafficCarInstance.Init(_pathGenerator.pathCreatorInstance,
                spawnDistance,
                spawnDirection);
            ConfigureSpawnedLane(trafficCarInstance, insideTunnel, lane);
            ApplyTrafficCollisionRules(trafficCarInstance);

            VehicleSpacing.Register(trafficCarInstance.GetHashCode(), spawnDistance, trafficCarInstance.speed, spawnDirection);
            spawned.Add(trafficCarInstance);
            if (insideTunnel)
                tunnelCars.Add(trafficCarInstance.GetHashCode());

            DisableTrafficListeners(trafficCarInstance);
            LimitTrafficEngineAudio(trafficCarInstance);
        }

        float PickLaneOffset(bool insideTunnel)
        {
            // Bias outer curb so hugging the border is no longer free; keep some inner offsets.
            bool left = spawnSequence % 2 == 0;
            spawnSequence++;
            bool outer = Random.value < 0.72f;
            float lane;
            if (left)
                lane = outer ? Random.Range(-4.35f, -3.55f) : Random.Range(-2.25f, -1.35f);
            else
                lane = outer ? Random.Range(3.55f, 4.35f) : Random.Range(1.35f, 2.25f);

            if (insideTunnel)
                lane = Mathf.Clamp(lane, -2.4f, 2.4f);
            return lane;
        }

        int ChooseDirectionForLane(float lane)
        {
            switch (GameDifficulty.Current)
            {
                case DifficultyMode.Easy:
                    return 1; // same as player
                case DifficultyMode.Medium:
                    return -1; // opposite
                case DifficultyMode.Hard:
                    // Left descends (oncoming), right ascends (with player).
                    return lane < 0f ? -1 : 1;
                case DifficultyMode.Chaos:
                default:
                {
                    // Two-way baseline like Hard, with occasional wrong-way cars to force swerves.
                    int dir = lane < 0f ? -1 : 1;
                    if (Random.value < 0.18f)
                        dir = -dir;
                    return dir;
                }
            }
        }

        void ConfigureSpawnedLane(TrafficCarFollowPath car, bool insideTunnel, float lane)
        {
            if (car == null)
                return;

            float limit = insideTunnel ? 2.4f : 4.5f;
            bool changeLane = GameDifficulty.Current == DifficultyMode.Chaos;
            if (insideTunnel)
                lane = Mathf.Clamp(lane, -2.4f, 2.4f);

            car.ConfigureLane(lane, changeLane, limit);
            if (insideTunnel)
                car.lateralLimit = Mathf.Min(car.lateralLimit, 2.6f);
        }

        void ApplyTrafficCollisionRules(TrafficCarFollowPath newborn)
        {
            if (newborn == null)
                return;

            bool chaos = GameDifficulty.Current == DifficultyMode.Chaos;
            Collider[] newbornCols = newborn.GetComponentsInChildren<Collider>(true);
            if (newbornCols == null || newbornCols.Length == 0)
                return;

            for (int i = 0; i < spawned.Count; i++)
            {
                TrafficCarFollowPath other = spawned[i];
                if (other == null)
                    continue;

                Collider[] otherCols = other.GetComponentsInChildren<Collider>(true);
                for (int a = 0; a < newbornCols.Length; a++)
                {
                    if (newbornCols[a] == null || newbornCols[a].isTrigger)
                        continue;
                    for (int b = 0; b < otherCols.Length; b++)
                    {
                        if (otherCols[b] == null || otherCols[b].isTrigger)
                            continue;
                        // Non-chaos traffic ghosts through each other; Chaos keeps real collisions.
                        Physics.IgnoreCollision(newbornCols[a], otherCols[b], !chaos);
                    }
                }
            }
        }

        private void DisableTrafficListeners(TrafficCarFollowPath trafficCar)
        {
            if (trafficCar == null)
                return;

            AudioListener[] listeners = trafficCar.GetComponentsInChildren<AudioListener>(true);
            for (int i = 0; i < listeners.Length; i++)
            {
                if (listeners[i] != null)
                    listeners[i].enabled = false;
            }
        }

        private void LimitTrafficEngineAudio(TrafficCarFollowPath trafficCar)
        {
            if (!MobileRuntimeHardening.IsMobileRuntime() || trafficCar == null)
                return;

            // Mute looping engines on most NPCs; keep a small budget audible to avoid AudioSource spam.
            AudioSource[] sources = trafficCar.GetComponentsInChildren<AudioSource>(true);
            if (sources == null || sources.Length == 0)
                return;

            // First N spawned keep audio; the rest are muted (player car uses EngineSound separately).
            if (_activeEngineAudioCount >= mobileMaxEngineAudio)
            {
                for (int i = 0; i < sources.Length; i++)
                {
                    if (sources[i] == null)
                        continue;
                    sources[i].mute = true;
                    sources[i].Stop();
                    sources[i].playOnAwake = false;
                    sources[i].enabled = false;
                }
                return;
            }

            _activeEngineAudioCount++;
        }
    }
}
