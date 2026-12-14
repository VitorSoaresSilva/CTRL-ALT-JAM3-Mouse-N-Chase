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
        public int amountSpawn = 20;
        public int minSpawnDist = 15;
        public int maxSpawnDist = 45;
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

        readonly List<TrafficCarFollowPath> spawned = new List<TrafficCarFollowPath>();
        readonly HashSet<int> tunnelCars = new HashSet<int>();
        bool initialSpawnDone;
        bool difficultyApplied;
        bool hardSameDestination;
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
            goSameDirection = GameDifficulty.Current != DifficultyMode.Chaos;
            direction = GameDifficulty.Current == DifficultyMode.Hard ? 1 : -1;
            hardSameDestination = GameDifficulty.Current == DifficultyMode.Hard && Random.Range(0, 2) == 0;
            if (GameDifficulty.Current == DifficultyMode.Hard)
                direction = hardSameDestination ? 1 : -1;
            Debug.Log($"[TrafficSpawner] Difficulty {GameDifficulty.Current}, same destination: {hardSameDestination}, direction {direction}");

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

            for (int i = 0; i < amountSpawn; i++)
            {
                if (!TrySpawnNearPlayer(false))
                    TrySpawnNearPlayer(true);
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

            if (GameDifficulty.Current == DifficultyMode.Chaos)
                return;

            float spacing = GameDifficulty.MinimumVehicleSpacing;
            var path = _pathGenerator.pathCreatorInstance.path;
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

                    if (Mathf.Abs(a.LaneX - b.LaneX) > 2.2f)
                        continue;

                    float gap = Mathf.Abs(a.distanceTravelled - b.distanceTravelled);
                    if (VehicleSpacing.PathLength > 1f)
                        gap = Mathf.Min(gap, Mathf.Abs(VehicleSpacing.PathLength - gap));

                    float worldGap = Vector3.Distance(a.transform.position, b.transform.position);
                    if (gap >= spacing || worldGap >= spacing)
                        continue;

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

                float separation = Mathf.Abs(car.distanceTravelled - playerDistance);
                if (separation <= despawnDistance)
                    continue;

                if (tunnelCars.Contains(car.GetHashCode()) && car.distanceTravelled >= playerDistance - 20f)
                    continue;

                VehicleSpacing.RememberDespawn(car.distanceTravelled);
                VehicleSpacing.Unregister(car.GetHashCode());
                tunnelCars.Remove(car.GetHashCode());
                spawned.RemoveAt(i);
                Destroy(car.gameObject);
                TrySpawnNearPlayer(false);
            }
        }

        bool TrySpawnNearPlayer(bool allowVisibleFallback)
        {
            if (_pathGenerator == null || _pathGenerator.pathCreatorInstance == null || _pathGenerator.pathCreatorInstance.path == null)
                return false;
            if (trafficCarPrefabs == null || trafficCarPrefabs.Length == 0)
                return false;

            float pathLength = _pathGenerator.pathCreatorInstance.path.length;
            float playerDistance = GetPlayerDistance();
            float minDistance = Mathf.Max(minSpawnDist, 18f);
            float maxDistance = Mathf.Max(maxSpawnDist, minDistance + 8f);
            float distribution = Mathf.Max(maxDistance, Mathf.Min(despawnDistance * 0.65f, minDistance + amountSpawn * GameDifficulty.MinimumVehicleSpacing * 0.55f));

            for (int attempt = 0; attempt < 18; attempt++)
            {
                bool ahead = attempt % 2 == 0;
                float offset = Random.Range(minDistance, distribution);
                float candidate = playerDistance + (ahead ? offset : -offset);
                candidate = Mathf.Clamp(candidate, startSafetyDistance, Mathf.Max(startSafetyDistance + 1f, pathLength - endSafetyDistance));

                if (Mathf.Abs(candidate - playerDistance) < minDistance)
                    continue;

                int spawnDirection = ChooseDirection();
                float speed = 5f * GameDifficulty.TrafficSpeedScale;
                if (!VehicleSpacing.TryFindFreeDistance(candidate, startSafetyDistance, pathLength - endSafetyDistance, speed, spawnDirection, out float spawnDistance))
                    continue;

                if (Mathf.Abs(spawnDistance - playerDistance) < minDistance)
                    continue;

                if (!allowVisibleFallback && IsVisibleToPlayerCamera(spawnDistance))
                    continue;

                SpawnTrafficCar(spawnDistance, spawnDirection, false);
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
                guard++;
                int spawnDirection = ChooseDirection();
                float speed = 5f * GameDifficulty.TrafficSpeedScale;
                if (VehicleSpacing.TryFindFreeDistance(cursor, from, to, speed, spawnDirection, out float spawnDistance)
                    && (!IsVisibleToPlayerCamera(spawnDistance) || Mathf.Abs(spawnDistance - playerDistance) > 55f))
                {
                    SpawnTrafficCar(spawnDistance, spawnDirection, true);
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

        private void SpawnTrafficCar(float spawnDistance)
        {
            SpawnTrafficCar(spawnDistance, ChooseDirection(), false);
        }

        private void SpawnTrafficCar(float spawnDistance, int spawnDirection, bool insideTunnel)
        {
            Vector3 spawnPosition = _pathGenerator.pathCreatorInstance.path.GetPointAtDistance(spawnDistance, EndOfPathInstruction.Reverse);
            if (!ValidationUtility.IsValidVector3(spawnPosition))
                return;

            TrafficCarFollowPath selectedTrafficCarPrefab = trafficCarPrefabs[Random.Range(0, trafficCarPrefabs.Length)];
            TrafficCarFollowPath trafficCarInstance = Instantiate(selectedTrafficCarPrefab, spawnPosition, Quaternion.identity);
            trafficCarInstance.Init(_pathGenerator.pathCreatorInstance,
                spawnDistance,
                spawnDirection);
            ConfigureSpawnedLane(trafficCarInstance, insideTunnel);

            VehicleSpacing.Register(trafficCarInstance.GetHashCode(), spawnDistance, trafficCarInstance.speed, spawnDirection);
            spawned.Add(trafficCarInstance);
            if (insideTunnel)
                tunnelCars.Add(trafficCarInstance.GetHashCode());

            DisableTrafficListeners(trafficCarInstance);
            LimitTrafficEngineAudio(trafficCarInstance);
        }

        int ChooseDirection()
        {
            if (GameDifficulty.Current == DifficultyMode.Chaos)
                return Random.Range(0, 2) < 0.5f ? -1 : 1;
            if (GameDifficulty.Current == DifficultyMode.Hard)
                return hardSameDestination ? 1 : -1;
            return -1;
        }

        void ConfigureSpawnedLane(TrafficCarFollowPath car, bool insideTunnel)
        {
            if (car == null)
                return;

            float lane;
            bool changeLane = false;
            float limit = insideTunnel ? 2.4f : 4.2f;

            if (GameDifficulty.Current == DifficultyMode.Chaos)
            {
                int pick = Random.Range(0, 3);
                lane = pick == 0 ? -2.4f : pick == 1 ? 0f : 2.4f;
            }
            else
            {
                bool left = spawnSequence % 2 == 0;
                spawnSequence++;
                lane = left ? -3.6f : 3.6f;
                changeLane = GameDifficulty.Current == DifficultyMode.Hard && hardSameDestination;
            }

            if (insideTunnel)
                lane = Mathf.Clamp(lane, -2.4f, 2.4f);

            car.ConfigureLane(lane, changeLane, limit);
            if (insideTunnel)
                car.lateralLimit = Mathf.Min(car.lateralLimit, 2.6f);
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
