using PathCreation;
using UnityEngine;

namespace _Developers.Vitor
{
    public class TrafficCarFollowPath : MonoBehaviour
    {
        public PathCreator pathCreator;
        public EndOfPathInstruction endOfPathInstruction;
        public float speed = 5;
        public float lateralSpeed = 5;
        public float yOffset = 0;
        public float distanceTravelled;
        public Transform movingPart;
        public Transform visual;

        // Variáveis para controle de movimentação aleatória
        private float horizontalInput = 0f;
        private float changeDirectionInterval = 8f; // Intervalo de tempo para mudar a direção
        private float lastDirectionChangeTime;
        public float lateralLimit = 7f;
        private bool isBoosted = false;
        private float boostEndTime = 0f;
        private float _direction = 1;
        public bool changeDirection = false;
        public float minXOffset = -5f;
        public float maxXOffset = 5f;

        // Melhorias de física e rotação suave
        public float rotationSmoothSpeed = 5f; // Velocidade de suavização da rotação
        private Quaternion targetRotation;
        private Quaternion lastRotation;
        float targetLane;
        float leftLane = -3.6f;
        float rightLane = 3.6f;
        bool allowLaneChange;
        float nextLaneChangeTime;
        float nextSwerveTime;
        Quaternion visualRestRotation = Quaternion.identity;
        Quaternion movingRestRotation = Quaternion.identity;
        bool laneConfigured;

        void Start() {
            SubscribePath();
        }

        public void Init(PathCreator pathCreatorRef, float initialDistanceTravelled, int direction)
        {
            distanceTravelled = initialDistanceTravelled;
            pathCreator = pathCreatorRef;
            SubscribePath();
            _direction = direction;
            speed *= GameDifficulty.TrafficSpeedScale;

            PlaceOnPath();

            if (direction == -1)
            {
                if (visual != null)
                    visual.Rotate(Vector3.up, 180f);
                if (movingPart != null)
                    movingPart.Rotate(Vector3.up, 180f);
            }

            if (visual != null)
                visualRestRotation = visual.localRotation;
            if (movingPart != null)
                movingRestRotation = movingPart.localRotation;

            StabilizeVisual();
        }

        public void ConfigureLane(float laneX, bool canChangeLane, float laneLimit)
        {
            targetLane = Mathf.Clamp(laneX, -laneLimit, laneLimit);
            // Keep a stable hold on the chosen offset; only lane-changers use full side bounds.
            float hold = Mathf.Max(1.2f, Mathf.Abs(targetLane));
            if (canChangeLane)
            {
                leftLane = -Mathf.Min(4.0f, laneLimit);
                rightLane = Mathf.Min(4.0f, laneLimit);
            }
            else
            {
                leftLane = -Mathf.Min(hold, laneLimit);
                rightLane = Mathf.Min(hold, laneLimit);
            }

            allowLaneChange = canChangeLane;
            changeDirection = false;
            nextLaneChangeTime = Time.time + Random.Range(2.5f, 5f);
            laneConfigured = true;

            if (movingPart != null)
            {
                Vector3 local = movingPart.localPosition;
                local.x = targetLane;
                movingPart.localPosition = local;
            }
        }

        public float LaneX => movingPart != null ? movingPart.localPosition.x : targetLane;
        public int PathDirection => Mathf.RoundToInt(_direction);

        /// <summary>Chaos / near-miss: dodge sideways so traffic can bump and weave.</summary>
        public void SwerveAwayFrom(float otherLaneX)
        {
            if (movingPart == null || Time.time < nextSwerveTime)
                return;

            float away = LaneX >= otherLaneX ? 1f : -1f;
            float curb = LaneX >= 0f ? rightLane : leftLane;
            float desired = Mathf.Clamp(LaneX + away * Random.Range(1.6f, 2.6f), -lateralLimit, lateralLimit);
            if (Mathf.Abs(desired) < 0.35f)
                desired = Mathf.Clamp(curb, -lateralLimit, lateralLimit);

            targetLane = desired;
            allowLaneChange = true;
            nextSwerveTime = Time.time + Random.Range(0.7f, 1.4f);
            nextLaneChangeTime = Time.time + Random.Range(1.2f, 2.4f);
        }

        void PlaceOnPath()
        {
            if (pathCreator == null || pathCreator.path == null)
                return;

            Vector3 point = pathCreator.path.GetPointAtDistance(distanceTravelled, endOfPathInstruction) + new Vector3(0, yOffset, 0);
            if (ValidationUtility.IsValidVector3(point))
                transform.position = point;

            Quaternion rotation = pathCreator.path.GetRotationAtDistance(distanceTravelled, endOfPathInstruction);
            if (ValidationUtility.IsValidQuaternion(rotation))
                transform.rotation = rotation;
        }
        
        void FixedUpdate()
        {
            if (laneConfigured)
                UpdateLane();
            else if (changeDirection)
            {
                if (Time.time - lastDirectionChangeTime > changeDirectionInterval)
                {
                    horizontalInput = Random.Range(-1f, 1f);
                    lastDirectionChangeTime = Time.time;
                }

                if (horizontalInput != 0 && movingPart != null)
                {
                    float deltaX = horizontalInput * lateralSpeed * Time.fixedDeltaTime;
                    movingPart.transform.Translate(Vector3.right * deltaX);

                    Vector3 carPosition = movingPart.transform.localPosition;
                    carPosition.x = Mathf.Clamp(carPosition.x, -lateralLimit, lateralLimit);
                    movingPart.transform.localPosition = carPosition;
                }
            }

            if (pathCreator != null)
            {
                distanceTravelled += speed * _direction * Time.fixedDeltaTime;

                // Obter nova posição do path
                Vector3 newPosition = pathCreator.path.GetPointAtDistance(distanceTravelled, endOfPathInstruction) + new Vector3(0, yOffset, 0);

                // Validar posição antes de aplicar
                if (ValidationUtility.IsValidVector3(newPosition))
                {
                    transform.position = newPosition;
                }
                else
                {
                    Debug.LogError($"[TrafficCarFollowPath] Posição inválida do path: {newPosition}. Destruindo carro de tráfego.");
                    Destroy(gameObject);
                    return;
                }

                // Obter rotação alvo do path
                targetRotation = pathCreator.path.GetRotationAtDistance(distanceTravelled, endOfPathInstruction);

                // Validar rotação
                if (!ValidationUtility.IsValidQuaternion(targetRotation))
                {
                    Debug.LogError($"[TrafficCarFollowPath] Rotação inválida do path: {targetRotation}");
                    Destroy(gameObject);
                    return;
                }

                transform.rotation = targetRotation;
                VehicleSpacing.Update(GetHashCode(), distanceTravelled, speed, Mathf.RoundToInt(_direction));
            }

            StabilizeVisual();
        }

        void UpdateLane()
        {
            if (movingPart == null)
                return;

            if (allowLaneChange && Time.time >= nextLaneChangeTime)
            {
                targetLane = targetLane <= 0f ? rightLane : leftLane;
                nextLaneChangeTime = Time.time + Random.Range(3.5f, 6.5f);
            }

            Vector3 local = movingPart.localPosition;
            local.x = Mathf.MoveTowards(local.x, targetLane, lateralSpeed * Time.fixedDeltaTime);
            movingPart.localPosition = local;
        }

        void LateUpdate()
        {
            StabilizeVisual();
        }

        void StabilizeVisual()
        {
            if (visual != null)
            {
                visual.localRotation = visualRestRotation;
                Rigidbody body = visual.GetComponent<Rigidbody>();
                if (body != null)
                {
                    if (!body.isKinematic)
                        body.angularVelocity = Vector3.zero;
                    body.constraints = RigidbodyConstraints.FreezeRotation;
                }
            }

            if (movingPart != null)
            {
                movingPart.localRotation = movingRestRotation;
                Rigidbody body = movingPart.GetComponent<Rigidbody>();
                if (body != null && !body.isKinematic)
                    body.angularVelocity = Vector3.zero;
            }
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
        }

        void OnPathChanged() {
            if (pathCreator != null && pathCreator.path != null)
                distanceTravelled = pathCreator.path.GetClosestDistanceAlongPath(transform.position);
        }
    }
}
