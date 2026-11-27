using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class Enemy : MonoBehaviour, IDamageable, IVisibleTarget, ISlowable
{
    public enum Status
    {
        Idle,
        Trace,
        Attack,
        Die
    }

    public Transform TargetTransform => transform;
    public Transform target;

    private VisionSensor visionSensor;
    public EnemyData enemyData;

    public float traceDistance = 100f;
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

    [SerializeField]
    private EnemyAnimationDriver animationDriver;
    private NavMeshAgent agent;
    private Animator enemyAnimator;
    private AudioSource enemyAudioSource;

    public static readonly int IdHasTarget =
        Animator.StringToHash("HasTarget");

    public static readonly int IdDie =
        Animator.StringToHash("Die");

    [SerializeField] private float startingHealth = 100f;

    public float Health { get; private set; }
    public bool IsDead { get; private set; }
    public UnityEvent OnDead;

    // 감속 효과 관리
    private readonly Dictionary<object, float> slowEffects
        = new Dictionary<object, float>();

    private float baseMoveSpeed;

    public Status CurrentStatus
    {
        get => currentStatus;
        set
        {
            currentStatus = value;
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

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyAnimator = GetComponent<Animator>();
        enemyAudioSource = GetComponent<AudioSource>();
        visionSensor = GetComponent<VisionSensor>();
        if (animationDriver == null)
        {
            animationDriver =
                GetComponent<EnemyAnimationDriver>();
        }
        Setup(enemyData);
    }

    public void Setup(EnemyData data)
    {
        startingHealth = data.maxHealth;
        damage = data.damage;

        baseMoveSpeed = data.moveSpeed;
        UpdateMoveSpeed();
    }

    private void OnEnable()
    {
        IsDead = false;
        Health = startingHealth;

        // 풀에서 재사용할 때 감속 초기화
        slowEffects.Clear();
        UpdateMoveSpeed();

        agent.enabled = true;

        if (NavMesh.SamplePosition(
            transform.position,
            out NavMeshHit hit,
            10f,
            NavMesh.AllAreas))
        {
            agent.Warp(hit.position);
        }

        enemyCollider.enabled = true;
        CurrentStatus = Status.Idle;
    }

    private void OnDisable()
    {
        // 이전 감속 효과 초기화
        slowEffects.Clear();
        UpdateMoveSpeed();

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
        if (target == null ||
           Vector3.Distance(transform.position, target.position)
           > attackDistance)
        {
            CurrentStatus = Status.Trace;
            return;
        }

        if (Time.time >= lastAttackTime + attackInterval)
        {
            lastAttackTime = Time.time;

            IDamageable damageable =
                target.GetComponent<IDamageable>();

            if (damageable != null)
            {
                animationDriver?.PlayAttack();
                Vector3 hitNormal =
                    (transform.position - target.position).normalized;

                damageable.OnDamage(
                    damage,
                    target.position,
                    hitNormal
                );
            }
        }
    }

    private void UpdateTrace()
    {
        if (target != null &&
           Vector3.Distance(transform.position, target.position)
           < attackDistance)
        {
            CurrentStatus = Status.Attack;
            return;
        }

        if (target == null ||
           Vector3.Distance(transform.position, target.position)
           > traceDistance)
        {
            target = null;
            CurrentStatus = Status.Idle;
            return;
        }

        agent.SetDestination(target.position);
    }

    private void UpdateIdle()
    {
        target = visionSensor.DetectTarget();

        if (target != null)
        {
            CurrentStatus = Status.Trace;
        }
    }

    public void Die()
    {
        IsDead = true;
        OnDead?.Invoke();

        CurrentStatus = Status.Die;
    }

    public void OnDamage(
        float damage,
        Vector3 hitPosition,
        Vector3 hitNormal)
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

        if (hitClip != null)
        {
            enemyAudioSource.PlayOneShot(hitClip);
        }
    }


    public void ApplySlow(object source, float multiplier)
    {
        if (IsDead || source == null)
        {
            return;
        }

        slowEffects[source] = Mathf.Clamp01(multiplier);
        UpdateMoveSpeed();
    }

    public void RemoveSlow(object source)
    {
        if (slowEffects.Remove(source))
        {
            UpdateMoveSpeed();
        }
    }

    private void UpdateMoveSpeed()
    {
        float multiplier = 1f;

        foreach (float value in slowEffects.Values)
        {
            multiplier = Mathf.Min(multiplier, value);
        }

        agent.speed = baseMoveSpeed * multiplier;
    }
}