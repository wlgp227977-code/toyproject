using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemySlowEffect : MonoBehaviour, ISlowable
{
    private NavMeshAgent agent;

    private readonly Dictionary<object, float> slowEffects
        = new Dictionary<object, float>();

    private float normalSpeed;
    private bool hasNormalSpeed;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void ApplySlow(object source, float multiplier)
    {
        if(source == null)
        {
            return;
        }

        // 첫 감속 발생 시 현재 이동속도를 기본값으로 저장
        if(!hasNormalSpeed)
        {
            normalSpeed = agent.speed;
            hasNormalSpeed = true;
        }

        slowEffects[source] = Mathf.Clamp01(multiplier);
        UpdateMoveSpeed();
    }

    public void RemoveSlow(object source)
    {
        if(slowEffects.Remove(source))
        {
            UpdateMoveSpeed();
        }
    }

    private void LateUpdate()
    {
        if(slowEffects.Count > 0)
        {
            UpdateMoveSpeed();
        }
    }

    private void UpdateMoveSpeed()
    {
        if(!hasNormalSpeed)
        {
            return;
        }

        float multiplier = 1f;

        foreach(float value in slowEffects.Values)
        {
            multiplier = Mathf.Min(multiplier, value);
        }

        agent.speed = normalSpeed * multiplier;

        if(slowEffects.Count == 0)
        {
            hasNormalSpeed = false;
        }
    }

    private void OnDisable()
    {
        slowEffects.Clear();

        if(agent != null && hasNormalSpeed)
        {
            agent.speed = normalSpeed;
        }

        hasNormalSpeed = false;
    }
}
