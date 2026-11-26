using UnityEngine;
using UnityEngine.AI;

// Visual presentation only. Does not change navigation, damage, death or pool lifetime.
[DisallowMultipleComponent]
public sealed class EnemyAnimationDriver : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;
    [Header("Animator parameters")]
    [SerializeField] private string speedParameter = "MoveSpeed";
    [SerializeField] private string attackParameter = "Attack";
    [SerializeField] private string deathParameter = "Die";
    [SerializeField, Min(0f)] private float speedDampTime = 0.12f;
    [Header("Pooled spawn")]
    [SerializeField] private bool resetOnEnable = true;
    [SerializeField] private string spawnState = "Base Layer.Locomotion";

    private int speedId, attackId, deathId;
    private bool hasSpeed, hasAttack, hasDeath;

    private void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>(true);
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (animator == null || animator.runtimeAnimatorController == null || agent == null)
        {
            Debug.LogWarning("EnemyAnimationDriver: assign Animator with controller and NavMeshAgent.", this);
            enabled = false;
            return;
        }
        speedId = Animator.StringToHash(speedParameter);
        attackId = Animator.StringToHash(attackParameter);
        deathId = Animator.StringToHash(deathParameter);
        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.nameHash == speedId && parameter.type == AnimatorControllerParameterType.Float) hasSpeed = true;
            if (parameter.nameHash == attackId && parameter.type == AnimatorControllerParameterType.Trigger) hasAttack = true;
            if (parameter.nameHash == deathId && parameter.type == AnimatorControllerParameterType.Trigger) hasDeath = true;
        }
        if (!hasSpeed || !hasAttack)
            Debug.LogWarning("EnemyAnimationDriver: add MoveSpeed (Float) and Attack (Trigger), or set their actual names.", this);
    }

    private void OnEnable()
    {
        if (resetOnEnable) ResetForSpawn();
    }

    private void Update()
    {
        if (!hasSpeed || animator == null || !animator.isActiveAndEnabled || agent == null) return;
        float speed = agent.isActiveAndEnabled && agent.isOnNavMesh && !agent.isStopped
            ? agent.velocity.magnitude : 0f;
        animator.SetFloat(speedId, speed, speedDampTime, Time.deltaTime);
    }

    // Call once per actual attack from the existing AI or its attack-start event.
    public void PlayAttack()
    {
        if (hasAttack && animator != null && animator.isActiveAndEnabled)
            animator.SetTrigger(attackId);
    }

    // Optional explicit pool hook if the pool activates the Animator after this component.
    public void ResetForSpawn()
    {
        if (animator == null || !animator.isActiveAndEnabled || animator.runtimeAnimatorController == null) return;
        if (hasSpeed) animator.SetFloat(speedId, 0f);
        if (hasAttack) animator.ResetTrigger(attackId);
        if (hasDeath) animator.ResetTrigger(deathId);
        if (!string.IsNullOrWhiteSpace(spawnState))
        {
            int state = Animator.StringToHash(spawnState);
            if (animator.HasState(0, state)) animator.Play(state, 0, 0f);
            else Debug.LogWarning("EnemyAnimationDriver: spawn state not found: " + spawnState, this);
        }
    }
}
