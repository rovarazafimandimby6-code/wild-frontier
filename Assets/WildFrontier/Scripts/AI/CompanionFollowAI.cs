using UnityEngine;
using UnityEngine.AI;

namespace WildFrontier.AI
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class CompanionFollowAI : MonoBehaviour
    {
        [SerializeField] private Transform leader;
        [SerializeField] private Vector3 localFormationOffset = new Vector3(-1.5f, 0f, -1.8f);
        [SerializeField, Min(0.1f)] private float updateInterval = 0.2f;
        [SerializeField, Min(0.1f)] private float catchUpDistance = 7f;
        [SerializeField] private Animator animator;

        private NavMeshAgent agent;
        private float nextUpdate;

        private void Awake() => agent = GetComponent<NavMeshAgent>();

        private void Update()
        {
            if (leader == null || !agent.isOnNavMesh || Time.time < nextUpdate) return;
            nextUpdate = Time.time + updateInterval;

            Vector3 destination = leader.TransformPoint(localFormationOffset);
            float distance = Vector3.Distance(transform.position, destination);
            agent.speed = distance > catchUpDistance ? 4.5f : 3.5f;

            if (distance > 1.4f) agent.SetDestination(destination);
            else agent.ResetPath();

            if (animator != null)
                animator.SetBool("IsMoving", agent.velocity.sqrMagnitude > 0.05f);
        }

        public void SetLeader(Transform newLeader, Vector3 formationOffset)
        {
            leader = newLeader;
            localFormationOffset = formationOffset;
        }
    }
}