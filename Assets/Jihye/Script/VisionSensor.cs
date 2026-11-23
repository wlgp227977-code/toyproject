
using UnityEngine;

public class VisionSensor : MonoBehaviour
{
    [Header("Vision Settings")]
    [SerializeField] private float viewAngle = 90f;
    [SerializeField] private float viewDistance = 10f;

    [Header("Layer Settings")]
    [SerializeField] private LayerMask targetLayer;
    [SerializeField] private LayerMask obstacleLayer;

    public Transform DetectTarget()
    {
        Collider[] colliders = Physics.OverlapSphere(
            transform.position, viewDistance, targetLayer);

        Transform nearestTarget = null;
        float nearestDistance = Mathf.Infinity;

        foreach (Collider col in colliders)
        {
            Transform candidate = col.transform;
            Vector3 direction = candidate.position - transform.position;

            // 1. 시야각 검사
            float angle = Vector3.Angle(transform.forward, direction);

            if (angle > viewAngle / 2f)
                continue;

            // 2. 거리 계산
            float distance = direction.magnitude;

            // 3. 장애물 검사
            Vector3 rayOrigin = transform.position + Vector3.up;
            Vector3 rayDirection = candidate.position - rayOrigin;
            float rayDistance = rayDirection.magnitude;

            if (Physics.Raycast(rayOrigin, rayDirection.normalized,
                out RaycastHit hit, rayDistance, obstacleLayer | targetLayer))
            {
                if (!hit.transform.IsChildOf(candidate) && hit.transform != candidate)
                    continue;
            }
            else
            {
                continue;
            }

            // 4. 가장 가까운 대상 선택
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestTarget = candidate;
            }
        }

        return nearestTarget;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        // 감지 범위 표시
        Gizmos.DrawWireSphere(transform.position, viewDistance);

        // 바라보는 방향 표시
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, transform.forward * viewDistance);
    }
}
