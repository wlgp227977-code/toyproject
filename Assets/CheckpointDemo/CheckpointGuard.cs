using UnityEngine;
using UnityEngine.AI;

namespace ZeroCola.Checkpoint
{
    public sealed class CheckpointGuard : MonoBehaviour, IDamageable
    {
        private CheckpointMission mission;
        private NavMeshAgent agent;
        private float health, damage, moveSpeed, nextPath, nextAttack;
        private bool alert;
        public void Initialize(CheckpointMission owner, EnemyData data, bool aggressive)
        {
            mission = owner; health = Mathf.Max(1f, data.maxHealth);
            damage = Mathf.Max(1f, data.damage); moveSpeed = Mathf.Max(1f, data.moveSpeed);
            alert = aggressive; agent = GetComponent<NavMeshAgent>();
        }
        private void Start() { agent.speed = moveSpeed; agent.stoppingDistance = 1.05f; }
        private void Update()
        {
            if (!mission.Playing || health <= 0 || !agent.isOnNavMesh) return;
            Vector3 from = transform.position;
            Vector3 to = mission.Marine.BodyCenter - from;
            float range = to.magnitude;
            bool sight = range < 14f && !Physics.Linecast(from, mission.Marine.BodyCenter, 1, QueryTriggerInteraction.Ignore);
            alert |= sight || mission.Phase == MissionPhase.Clear;
            if (!alert) return;
            if (Time.time >= nextPath)
            {
                agent.SetDestination(mission.Marine.transform.position);
                nextPath = Time.time + 0.24f;
            }
            if (range < 1.9f && sight && Time.time >= nextAttack)
            {
                nextAttack = Time.time + 1.35f;
                mission.Marine.OnDamage(damage, from, -to.normalized);
            }
        }
        public void OnDamage(float amount, Vector3 position, Vector3 normal)
        {
            if (!mission.Playing || health <= 0f) return;
            health -= amount; alert = true;
            if (health > 0f) return;
            mission.GuardLost(this); gameObject.SetActive(false); Destroy(gameObject);
        }
        public void Halt() { if (agent && agent.isOnNavMesh) agent.isStopped = true; }
    }
}
