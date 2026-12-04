using UnityEngine;

namespace WildFrontier.World
{
    /// <summary>
    /// Lightweight patrol movement for fortress guards. Uses four local waypoints
    /// and transform movement so it stays inexpensive on low-end mobile devices.
    /// </summary>
    public sealed class FortressGuardPatrol : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float patrolRadius = 1.5f;
        [SerializeField, Min(0.1f)] private float moveSpeed = 0.65f;
        [SerializeField, Min(0.1f)] private float turnSpeed = 4f;
        [SerializeField, Min(0f)] private float pauseAtWaypoint = 1.2f;

        private Vector3 homePosition;
        private Vector3[] waypoints;
        private int waypointIndex;
        private float pauseRemaining;

        public void Configure(float radius, float speed)
        {
            patrolRadius = Mathf.Max(0.1f, radius);
            moveSpeed = Mathf.Max(0.1f, speed);
        }

        private void Start()
        {
            homePosition = transform.position;
            waypoints = new[]
            {
                homePosition + new Vector3(-patrolRadius, 0f, -patrolRadius),
                homePosition + new Vector3(patrolRadius, 0f, -patrolRadius),
                homePosition + new Vector3(patrolRadius, 0f, patrolRadius),
                homePosition + new Vector3(-patrolRadius, 0f, patrolRadius)
            };
            waypointIndex = 0;
            pauseRemaining = Random.Range(0.2f, pauseAtWaypoint);
        }

        private void Update()
        {
            if (waypoints == null || waypoints.Length == 0)
                return;

            if (pauseRemaining > 0f)
            {
                pauseRemaining -= Time.deltaTime;
                return;
            }

            Vector3 destination = waypoints[waypointIndex];
            Vector3 direction = destination - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude <= 0.04f)
            {
                waypointIndex = (waypointIndex + 1) % waypoints.Length;
                pauseRemaining = pauseAtWaypoint;
                return;
            }

            direction.Normalize();
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, targetRotation, turnSpeed * Time.deltaTime);

            Vector3 step = direction * (moveSpeed * Time.deltaTime);
            if (step.sqrMagnitude > direction.sqrMagnitude)
                step = direction * direction.magnitude;

            transform.position += step;
        }
    }
}