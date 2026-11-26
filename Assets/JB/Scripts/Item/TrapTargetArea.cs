using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 전개된 덫의 실제 가로/세로 범위에서 적을 한 번씩 수집한다.
/// Trigger Exit에 의존하지 않아 적이 죽거나 풀로 반환되어도 다음 검사에서 제외된다.
/// </summary>
internal sealed class TrapTargetArea
{
    private Collider[] buffer = new Collider[16];
    private readonly Dictionary<Enemy, Collider> targets =
        new Dictionary<Enemy, Collider>();

    public IReadOnlyDictionary<Enemy, Collider> Collect(
        Vector3 center, Vector3 halfExtents, LayerMask enemyLayers)
    {
        targets.Clear();

        int count;
        // 버퍼가 가득 차면 확장하여 많은 적/Collider가 있어도 누락을 줄인다.
        while (true)
        {
            count = Physics.OverlapBoxNonAlloc(
                center, halfExtents, buffer, Quaternion.identity,
                enemyLayers, QueryTriggerInteraction.Ignore);

            if (count < buffer.Length)
                break;

            Array.Resize(ref buffer, buffer.Length * 2);
        }

        for (int i = 0; i < count; i++)
        {
            Collider hit = buffer[i];
            buffer[i] = null;

            if (hit == null || !hit.enabled)
                continue;

            Enemy enemy = hit.GetComponentInParent<Enemy>();

            if (enemy == null || !enemy.isActiveAndEnabled || enemy.IsDead)
                continue;

            if (!targets.ContainsKey(enemy))
                targets.Add(enemy, hit);
        }

        return targets;
    }

    public void Clear()
    {
        targets.Clear();
    }
}
