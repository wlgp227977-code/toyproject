using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class Enemy : MonoBehaviour, IDamageable
{
    public enum Status
    {
        Idle,
        Trace,
        Attack,
        Die
    }

    public Transform target;
    public LayerMask targetLayer;

    public float traceDistance = 10f;
    public float attackDistance = 1f;
    public float damage = 10f;
    private float lastAttackTime;
    public float attackInterval = 1f;
    private float deactiveTime;
    private Status currentStatus;
    public Collider enemyCollider;
    public Renderer enemyRenderer;
    public AudioClip hitClip;
    public AudioClip deathClip;
    private NavMeshAgent agent;
    private Animator enemyAnimator;
    private AudioSource enemyAudioSource;
    public static readonly int IdHasTarget = Animator.StringToHash("HasTarget");
    public static readonly int IdDie = Animator.StringToHash("Die");

    public float startingHealth = 100f;
    public float Health { get; private set; }
    public bool IsDead { get; private set; }
    public UnityEvent OnDead;

    public Status CurrentStatus
    {
        get => currentStatus;
        set
        {
            currentStatus = value;
            Debug.Log(currentStatus);
            switch (currentStatus)
            {
                case Status.Idle:
                    enemyAnimator.SetBool(IdHasTarget, false);
                    agent.isStopped = true;
                    break;
                case Status.Trace:
                    enemyAnimator.SetBool(IdHasTarget, true);
                    agent.isStopped = false;
                    break;
                case Status.Attack:
                    enemyAnimator.SetBool(IdHasTarget, false);
                    agent.isStopped = true;
                    break;
                case Status.Die:
                    agent.isStopped = true;
                    enemyAnimator.SetTrigger(IdDie);
                    enemyCollider.enabled = false;
                    enemyAudioSource.PlayOneShot(deathClip);
                    deactiveTime = Time.time + 5f;
                    break;
            }
        }
    }
    public void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyAnimator = GetComponent<Animator>();
        enemyAudioSource = GetComponent<AudioSource>();
    }

    public void OnEnable()
    {
        IsDead = false;
        Health = startingHealth;
        agent.enabled = true;

        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 10f, NavMesh.AllAreas))
        {
            agent.Warp(hit.position);
        }

        enemyCollider.enabled = true;
        CurrentStatus = Status.Idle;
    }
    public void OnDisable()
    {
        if (agent.isOnNavMesh)
        {
            agent.ResetPath();
        }
    }
    private void Update()
    {
        switch (CurrentStatus)
        {
            case Status.Idle:
                UpdateIdle();
                break;
            case Status.Trace:
                UpdateTrace();
                break;
            case Status.Attack:
                UpdateAttack();
                break;
            case Status.Die:
                UpdateDie();
                break;
        }
    }
    private void UpdateDie()
    {
        if (Time.time >= deactiveTime)
        {
            gameObject.SetActive(false);
        }
    }
    private void UpdateAttack()
    {
        if (target == null || Vector3.Distance(transform.position, target.position) > attackDistance)
        {
            CurrentStatus = Status.Trace;
            return;
        }
        if (Time.time >= lastAttackTime + attackInterval)
        {
            lastAttackTime = Time.time;
            IDamageable damageable = target.GetComponent<IDamageable>();
            var hitNormal = (transform.position - target.position).normalized;
            damageable.OnDamage(damage, target.position, hitNormal);
        }
    }
    private void UpdateTrace()
    {
        if (target != null && Vector3.Distance(transform.position, target.position) < attackDistance)
        {
            CurrentStatus = Status.Attack;
            return;
        }

        if (target == null || Vector3.Distance(transform.position, target.position) > traceDistance)
        {
            target = null;
            CurrentStatus = Status.Idle;
            return;
        }
        agent.SetDestination(target.position);
    }
    private void UpdateIdle()
    {
        if (target != null && Vector3.Distance(transform.position, target.position) < traceDistance)
        {
            CurrentStatus = Status.Trace;
            return;
        }
        target = FindTarget(traceDistance);
    }

    private Transform FindTarget(float radius)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius, targetLayer);

        Transform closet = null;
        float closetDistance = float.MaxValue;

        for (int i = 0; i < colliders.Length; i++)
        {
            float distance = Vector3.Distance(transform.position, colliders[i].transform.position);
            if (distance < closetDistance)
            {
                closetDistance = distance;
                closet = colliders[i].transform;
            }
        }
        return closet;
    }
    public void Die()
    {
        IsDead = true;
        OnDead.Invoke();

        CurrentStatus = Status.Die;
    }
    public void OnDamage(float damage, Vector3 hitPosition, Vector3 hitNormal)
    {
        if (IsDead)
        {
            return;
        }
        Health -= damage;
        if (Health <= 0f)
        {
            Health = 0f;
            Die();
        }

        enemyAudioSource.PlayOneShot(hitClip);
    }

}
