using UnityEngine;

namespace WildFrontier.World
{
    public sealed class FortressNPCWander : MonoBehaviour
    {
        public enum NPCActivity { Resident, Merchant, Livestock }

        [SerializeField] private NPCActivity activity = NPCActivity.Resident;
        [SerializeField, Min(0f)] private float wanderRadius = 1.5f;
        [SerializeField, Min(0f)] private float moveSpeed = 0.6f;
        [SerializeField, Min(0.2f)] private float pauseMin = 1.5f;
        [SerializeField, Min(0.2f)] private float pauseMax = 4f;
        [SerializeField, Min(0.1f)] private float turnSpeed = 4f;

        private Vector3 homePosition;
        private Vector3 destination;
        private float pauseRemaining;
        private bool moving;
        private bool evacuating;
        private Vector3 assignedShelter;
        private Transform playerTransform;
        private float nextDistanceCheckTime;
        private bool outsideSimulationRange;

        public void Configure(float radius, float speed, NPCActivity role = NPCActivity.Resident)
        {
            activity = role;
            wanderRadius = Mathf.Max(0f, radius);
            moveSpeed = Mathf.Max(0f, speed);

            switch (activity)
            {
                case NPCActivity.Merchant:
                    pauseMin = 5f;
                    pauseMax = 10f;
                    break;
                case NPCActivity.Livestock:
                    pauseMin = 2f;
                    pauseMax = 5f;
                    break;
                default:
                    pauseMin = 2.5f;
                    pauseMax = 6f;
                    break;
            }
        }

        private void OnValidate()
        {
            wanderRadius = IsFinite(wanderRadius) ? Mathf.Clamp(wanderRadius, 0f, 30f) : 1.5f;
            moveSpeed = IsFinite(moveSpeed) ? Mathf.Clamp(moveSpeed, 0f, 5f) : 0.6f;
            pauseMin = IsFinite(pauseMin) ? Mathf.Clamp(pauseMin, 0.2f, 60f) : 1.5f;
            pauseMax = IsFinite(pauseMax) ? Mathf.Clamp(pauseMax, pauseMin, 90f) : 4f;
            turnSpeed = IsFinite(turnSpeed) ? Mathf.Clamp(turnSpeed, 0.1f, 20f) : 4f;
        }

        private void Start()
        {
            homePosition = transform.position;
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
            ChooseNextDestination();
        }

        private void Update()
        {
            if (Time.time >= nextDistanceCheckTime)
            {
                nextDistanceCheckTime = Time.time + 2f;
                if (playerTransform == null)
                {
                    GameObject player = GameObject.FindGameObjectWithTag("Player");
                    if (player != null) playerTransform = player.transform;
                }
                outsideSimulationRange = playerTransform != null &&
                    (playerTransform.position - transform.position).sqrMagnitude > 95f * 95f;
            }
            if (outsideSimulationRange && !FortressSiegeManager.IsUnderAttack) return;

            if (FortressSiegeManager.IsUnderAttack)
            {
                if (!evacuating)
                {
                    Vector3 primary = FortressSiegeManager.ShelterPosition;
                    Vector3 secondary = FortressSiegeManager.SecondaryShelterPosition;
                    assignedShelter = (transform.position - secondary).sqrMagnitude <
                        (transform.position - primary).sqrMagnitude ? secondary : primary;
                }
                evacuating = true;
                destination = assignedShelter;
                Vector3 shelterPoint = new Vector3(destination.x, transform.position.y, destination.z);
                Vector3 shelterDirection = shelterPoint - transform.position;
                if (shelterDirection.sqrMagnitude <= 0.64f)
                {
                    moving = false;
                    return;
                }
                shelterDirection.Normalize();
                Quaternion shelterRotation = Quaternion.LookRotation(shelterDirection, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, shelterRotation, 1f - Mathf.Exp(-turnSpeed * Time.deltaTime));
                float evacuationSpeed = Mathf.Max(moveSpeed * 1.8f, 1.1f);
                transform.position = Vector3.MoveTowards(transform.position, shelterPoint, evacuationSpeed * Time.deltaTime);
                moving = true;
                return;
            }

            if (evacuating)
            {
                evacuating = false;
                ChooseNextDestination();
            }

            if (!moving)
            {
                pauseRemaining -= Time.deltaTime;
                if (pauseRemaining <= 0f) ChooseNextDestination();
                return;
            }

            Vector3 flatDestination = new Vector3(destination.x, transform.position.y, destination.z);
            Vector3 direction = flatDestination - transform.position;
            if (direction.sqrMagnitude <= 0.0144f)
            {
                moving = false;
                pauseRemaining = Random.Range(pauseMin, Mathf.Max(pauseMin, pauseMax));
                return;
            }

            direction.Normalize();
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            transform.position = Vector3.MoveTowards(transform.position, flatDestination, moveSpeed * Time.deltaTime);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private void ChooseNextDestination()
        {
            Vector2 offset = Random.insideUnitCircle * wanderRadius;
            destination = homePosition + new Vector3(offset.x, 0f, offset.y);
            moving = moveSpeed > 0.01f && wanderRadius > 0.05f;
            if (!moving)
                pauseRemaining = Random.Range(pauseMin, Mathf.Max(pauseMin, pauseMax));
        }
    }
}