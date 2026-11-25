using System.Collections.Generic;
using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    [Header("프리팹")]
    [SerializeField] private GameObject trapSkin;
    [SerializeField] private GameObject deployedTrap;
    [SerializeField] private Transform deployedTrapSkin;

    [Header("레이어")]
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private LayerMask obstacleLayers;
    [SerializeField] private LayerMask enemyLayers;

    [Header("지속 시간")]
    [SerializeField, Min(0.1f)] private float duration = 15f;
    [SerializeField, Min(0.05f)] private float detectionHeight = 0.35f;

    [Header("전개")]
    [SerializeField] private float maxSize = 3f;
    [SerializeField] private float thickness = 0.1f;
    [SerializeField] private float margin = 0.1f;

    [Header("피해")]
    [SerializeField, Min(0f)] private float damage = 30f;
    [SerializeField, Min(0.02f)] private float damageInterval = 1f;

    private Rigidbody rb;
    private bool isThrown;
    private bool isDeployed;
    private float expiresAt;
    private Vector3 areaCenter;
    private Vector3 areaHalfExtents;

    private readonly TrapTargetArea targetArea = new TrapTargetArea();

    public bool IsDeployed => isDeployed;
    public float RemainingDuration => isDeployed
        ? Mathf.Max(0f, expiresAt - Time.time) : 0f;

    // 적마다 독립적인 다음 피해 시간을 유지한다.
    private readonly Dictionary<Enemy, float> nextDamageTimes =
        new Dictionary<Enemy, float>();

    private readonly List<Enemy> departedTargets = new List<Enemy>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        deployedTrap.SetActive(false);
    }

    public void Throw(
        Vector3 position,
        Vector3 direction,
        float speed,
        float angle)
    {
        gameObject.SetActive(true);

        transform.SetPositionAndRotation(
            position,
            Quaternion.identity
        );

        trapSkin.SetActive(true);
        deployedTrap.SetActive(false);

        isThrown = true;
        isDeployed = false;
        expiresAt = 0f;
        targetArea.Clear();
        nextDamageTimes.Clear();
        departedTargets.Clear();

        rb.isKinematic = false;
        rb.useGravity = true;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        float radians = angle * Mathf.Deg2Rad;

        Vector3 horizontal =
            Vector3.ProjectOnPlane(direction, Vector3.up).normalized;

        Vector3 velocity =
            horizontal * speed * Mathf.Cos(radians)
            + Vector3.up * speed * Mathf.Sin(radians);

        rb.AddForce(velocity, ForceMode.VelocityChange);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isThrown)
        {
            return;
        }

        int layer = collision.gameObject.layer;

        if ((groundLayers.value & (1 << layer)) == 0)
        {
            return;
        }

        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint contact = collision.GetContact(i);

            if (contact.normal.y > 0.6f)
            {
                Deploy(contact.point);
                return;
            }
        }
    }

    private void Deploy(Vector3 position)
    {
        isThrown = false;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        rb.useGravity = false;

        transform.position =
            position + Vector3.up * (thickness * 0.5f + 0.02f);

        transform.rotation = Quaternion.identity;

        trapSkin.SetActive(false);

        // 주변 장애물까지의 거리 계산
        Vector3 origin = position + Vector3.up * 0.3f;

        float right = GetDistance(origin, Vector3.right);
        float left = GetDistance(origin, Vector3.left);
        float forward = GetDistance(origin, Vector3.forward);
        float back = GetDistance(origin, Vector3.back);

        float width = left + right;
        float depth = forward + back;

        // 전개 공간 부족
        if (width < 0.5f || depth < 0.5f)
        {
            gameObject.SetActive(false);
            return;
        }

        deployedTrapSkin.localPosition = new Vector3(
            (right - left) * 0.5f,
            0f,
            (forward - back) * 0.5f
        );

        deployedTrapSkin.localScale =
            new Vector3(width, thickness, depth);

        // 실제 전개 폭/깊이를 사용하고 바닥 위쪽의 얇은 범위만 검사한다.
        float height = Mathf.Max(0.05f, detectionHeight);
        areaCenter = new Vector3(
            deployedTrapSkin.position.x,
            position.y + height * 0.5f,
            deployedTrapSkin.position.z
        );
        areaHalfExtents = new Vector3(width * 0.5f, height * 0.5f, depth * 0.5f);

        expiresAt = Time.time + Mathf.Max(0.1f, duration);
        isDeployed = true;
        deployedTrap.SetActive(true);
    }

    private float GetDistance(Vector3 origin, Vector3 direction)
    {
        float maxDistance = maxSize * 0.5f;

        if (Physics.Raycast(
            origin,
            direction,
            out RaycastHit hit,
            maxDistance,
            obstacleLayers,
            QueryTriggerInteraction.Ignore))
        {
            return Mathf.Max(0f, hit.distance - margin);
        }

        return maxDistance;
    }

    private void FixedUpdate()
    {
        if (!isDeployed)
            return;

        float now = Time.time;
        if (now >= expiresAt)
        {
            gameObject.SetActive(false);
            return;
        }

        var present = targetArea.Collect(areaCenter, areaHalfExtents, enemyLayers);

        // 범위를 벗어난 적의 타이머를 제거한다.
        departedTargets.Clear();
        foreach (var pair in nextDamageTimes)
        {
            if (!present.ContainsKey(pair.Key))
                departedTargets.Add(pair.Key);
        }

        foreach (Enemy enemy in departedTargets)
            nextDamageTimes.Remove(enemy);

        foreach (var pair in present)
        {
            Enemy enemy = pair.Key;
            Collider hit = pair.Value;

            if (enemy == null || !enemy.isActiveAndEnabled ||
                enemy.IsDead || hit == null || !hit.enabled)
                continue;

            if (nextDamageTimes.TryGetValue(enemy, out float nextTime) &&
                now < nextTime)
                continue;

            IDamageable damageable = hit.GetComponentInParent<IDamageable>();
            if (damageable == null)
                continue;

            // 최초 진입 즉시 피해, 이후 적별 주기로 피해.
            nextDamageTimes[enemy] = now + Mathf.Max(0.02f, damageInterval);

            if (damage <= 0f || float.IsNaN(damage) || float.IsInfinity(damage))
                continue;

            Vector3 hitPoint = hit.ClosestPoint(areaCenter);
            damageable.OnDamage(damage, hitPoint, Vector3.up);

            // 피해 이벤트에 의해 덫이 비활성화된 경우 즉시 중단.
            if (!isDeployed)
                return;
        }
    }

    private void OnDisable()
    {
        isThrown = false;
        isDeployed = false;
        expiresAt = 0f;

        nextDamageTimes.Clear();
        departedTargets.Clear();
        targetArea.Clear();
    }
}
