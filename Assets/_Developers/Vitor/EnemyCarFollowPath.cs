using PathCreation;
using UnityEngine;

namespace _Developers.Vitor
{
    public class EnemyCarFollowPath : MonoBehaviour
    {
        public PathCreator pathCreator;
        public EndOfPathInstruction endOfPathInstruction;
        public float speed = 5;
        public float lateralSpeed = 5;
        public float yOffset = 0;
        public float distanceTravelled;
        public Transform car;
        public EnemyDamage damage;

        private float horizontalInput = 0f;
        private float changeDirectionInterval = 2f;
        private float lastDirectionChangeTime;
        public float lateralLimit = 7f;
        public CarFollowPath player;
        public float minSpeedDifference = 0.5f;
        public float maxSpeedDifference = 3f;
        public float minDistance = 5f;
        public float maxDistance = 50f;
        public float damageSpeedBoost = 5f;
        public float boostDuration = 2f;
        public float negativeOffsetAfterBoost = -1;
        private bool isBoosted = false;
        private float boostEndTime = 0f;

        public float randomBoostInterval = 5f;
        public float randomBoostChance = 0.3f;
        private float lastRandomBoostCheckTime = 0f;

        // Soft temporary modifiers (Rescue powerups / panic nudge)
        private float temporarySpeedOffset = 0f;
        private float temporaryOffsetEndTime = 0f;
        [SerializeField] private float panicNudgeOffset = 2.5f;
        [SerializeField] private float panicNudgeDuration = 1.5f;

        // Boss: mantém lead à frente do player (inclusive após troca de fase/path)
        private bool useBossPacing;
        private float preferredLeadDistance = 35f;

        // Rescue: pace against the player's base speed so boost/slow actually change the gap.
        private bool useHostagePacing;

        private void OnEnable()
        {
            if (damage == null) damage = GetComponentInChildren<EnemyDamage>();
            SubscribePath();
        }

        void Start()
        {
            SubscribePath();

            if (damage != null)
            {
                damage.onDamage -= OnTakeDamage;
                damage.onDamage += OnTakeDamage;
            }

            lastRandomBoostCheckTime = Time.time;
        }

        public void Init(CarFollowPath playerRef, PathCreator pathCreatorRef, float initialDistanceTravelled)
        {
            distanceTravelled = initialDistanceTravelled;
            player = playerRef;
            pathCreator = pathCreatorRef;
            SubscribePath();
        }

        void SubscribePath()
        {
            if (pathCreator == null)
                return;

            pathCreator.pathUpdated -= OnPathChanged;
            pathCreator.pathUpdated += OnPathChanged;
        }

        void UnsubscribePath()
        {
            if (pathCreator != null)
                pathCreator.pathUpdated -= OnPathChanged;
        }

        void OnDisable()
        {
            UnsubscribePath();
        }

        void OnDestroy()
        {
            UnsubscribePath();
            VehicleSpacing.Unregister(GetHashCode());
            if (damage != null)
                damage.onDamage -= OnTakeDamage;
        }

        /// <summary>
        /// Soft pacing so the hostage carrier stays near the player instead of racing away.
        /// </summary>
        public void ConfigureHostagePacing()
        {
            useHostagePacing = true;
            minSpeedDifference = 0.4f;
            maxSpeedDifference = 2.2f;
            minDistance = 12f;
            maxDistance = 42f;
            randomBoostChance = 0f;
            damageSpeedBoost = 1.2f;
            boostDuration = 1f;
            negativeOffsetAfterBoost = -12f;
            panicNudgeOffset = 2.5f;
            panicNudgeDuration = 1.2f;
            // Stay in a side lane so the hostage is never stacked on the player.
            lateralSpeed = 0f;
            horizontalInput = 0f;
            if (car != null)
            {
                Vector3 local = car.localPosition;
                local.x = 3.2f;
                car.localPosition = local;
            }
        }

        /// <summary>
        /// Instantly sync transform to the current path distance.
        /// </summary>
        public void SnapToPath()
        {
            if (pathCreator == null || pathCreator.path == null)
                return;

            Vector3 nextPosition = pathCreator.path.GetPointAtDistance(distanceTravelled, endOfPathInstruction) + new Vector3(0, yOffset, 0);
            if (ValidationUtility.IsValidVector3(nextPosition))
                transform.position = nextPosition;

            Quaternion nextRotation = pathCreator.path.GetRotationAtDistance(distanceTravelled, endOfPathInstruction);
            if (ValidationUtility.IsValidQuaternion(nextRotation))
                transform.rotation = nextRotation;
        }

        public void PlaceAheadOfPlayer(float lead)
        {
            if (player == null)
                return;
            distanceTravelled = player.distanceTravelled + Mathf.Max(8f, lead);
            SnapToPath();
            VehicleSpacing.Update(GetHashCode(), distanceTravelled, speed, 1);
        }

        /// <summary>
        /// Boss: fica um pouco à frente do player e não deixa colar (também após troca de fase).
        /// </summary>
        public void ConfigureBossPacing()
        {
            useBossPacing = true;
            preferredLeadDistance = 35f;
            minSpeedDifference = 0.5f;
            maxSpeedDifference = 2f;
            minDistance = 25f;
            maxDistance = 50f;
            randomBoostChance = 0.1f;
            damageSpeedBoost = 7f;
            boostDuration = 2.2f;
            negativeOffsetAfterBoost = 25f;
            panicNudgeOffset = 4f;
            panicNudgeDuration = 1.2f;
        }

        /// <summary>
        /// Soft boost/slow that stacks on top of normal pace matching (does not use hard Boost).
        /// </summary>
        public void ApplyTemporarySpeedOffset(float offset, float duration)
        {
            temporarySpeedOffset = offset;
            temporaryOffsetEndTime = Time.time + duration;
            isBoosted = false;
        }

        /// <summary>
        /// Small pull-away when the player hits traffic during Rescue.
        /// </summary>
        public void ApplyPanicNudge()
        {
            ApplyTemporarySpeedOffset(panicNudgeOffset, panicNudgeDuration);
        }

        void FixedUpdate()
        {
            if (Time.time - lastDirectionChangeTime > changeDirectionInterval)
            {
                horizontalInput = Random.Range(-1f, 1f);
                lastDirectionChangeTime = Time.time;
            }
            if (horizontalInput != 0 && car != null)
            {
                float deltaX = horizontalInput * lateralSpeed * Time.fixedDeltaTime;
                car.transform.Translate(Vector3.right * deltaX);

                Vector3 carPosition = car.transform.localPosition;
                carPosition.x = Mathf.Clamp(carPosition.x, -lateralLimit, lateralLimit);
                car.transform.localPosition = carPosition;
            }
            if (pathCreator != null)
            {
                distanceTravelled += speed * Time.fixedDeltaTime;
                Vector3 nextPosition = pathCreator.path.GetPointAtDistance(distanceTravelled, endOfPathInstruction) + new Vector3(0, yOffset, 0);
                if (ValidationUtility.IsValidVector3(nextPosition))
                    transform.position = nextPosition;

                Quaternion nextRotation = pathCreator.path.GetRotationAtDistance(distanceTravelled, endOfPathInstruction);
                if (ValidationUtility.IsValidQuaternion(nextRotation))
                    transform.rotation = nextRotation;
            }

            UpdateVelocity();
            // Hostage chase must track the player gap; difficulty scale would pull them into LOST.
            if (!useHostagePacing)
                speed *= GameDifficulty.EnemySpeedScale;
            VehicleSpacing.Update(GetHashCode(), distanceTravelled, speed, 1);
            if (!useHostagePacing)
                CheckRandomBoost();
        }

        void OnPathChanged()
        {
            // Path/túnel regenerou: player volta pro início — recoloca inimigo à frente
            float lead = useBossPacing ? preferredLeadDistance : 40f;
            if (player != null)
                distanceTravelled = player.distanceTravelled + lead;
            else
                distanceTravelled = lead + 10f;
        }

        private void OnTakeDamage()
        {
            Boost();
        }

        private void CheckRandomBoost()
        {
            if (randomBoostChance <= 0f)
                return;

            if (Time.time - lastRandomBoostCheckTime > randomBoostInterval && !isBoosted)
            {
                randomBoostInterval = Random.Range(4f, 6f);
                lastRandomBoostCheckTime = Time.time;

                if (Random.value < randomBoostChance)
                {
                    Boost();
                }
            }
        }

        private void UpdateVelocity()
        {
            if (player == null)
                return;

            if (Time.time >= temporaryOffsetEndTime)
                temporarySpeedOffset = 0f;

            float distance = distanceTravelled - player.distanceTravelled;
            if (isBoosted && Time.time >= boostEndTime)
            {
                isBoosted = false;
            }

            if (useBossPacing)
            {
                UpdateBossVelocity(distance);
                return;
            }

            if (!isBoosted)
            {
                float speedDifference = Mathf.Lerp(maxSpeedDifference, minSpeedDifference, Mathf.InverseLerp(minDistance, maxDistance, distance));
                // Rescue paces from base speed so player boost/slow change the gap.
                float pace = player.speed;
                if (useHostagePacing && distance > maxDistance)
                    speedDifference = Mathf.Lerp(minSpeedDifference, 5f, Mathf.InverseLerp(maxDistance, maxDistance + 25f, distance));
                speed = pace - speedDifference + temporarySpeedOffset;
                speed = Mathf.Max(speed, 1f);

                if (!useHostagePacing && distance < negativeOffsetAfterBoost)
                    Boost();
            }
            else
            {
                speed = player.speed + damageSpeedBoost + temporarySpeedOffset;
                speed = Mathf.Max(speed, 1f);
            }
        }

        private void UpdateBossVelocity(float distance)
        {
            // Erro positivo = player chegou perto demais → boss acelera
            float leadError = preferredLeadDistance - distance;

            if (isBoosted)
            {
                speed = player.speed + damageSpeedBoost + temporarySpeedOffset;
            }
            else
            {
                // Mantém ~preferredLeadDistance à frente
                float match = Mathf.Clamp(leadError * 0.2f, -2.5f, 6f);
                speed = player.speed + match + temporarySpeedOffset;

                if (distance < preferredLeadDistance * 0.7f || distance < negativeOffsetAfterBoost)
                    Boost();
            }

            speed = Mathf.Max(speed, 1f);
        }

        [ContextMenu("Take Damage")]
        public void Boost()
        {
            isBoosted = true;
            speed = player != null ? player.speed + damageSpeedBoost : speed + damageSpeedBoost;
            boostEndTime = Time.time + boostDuration;
        }
    }
}
