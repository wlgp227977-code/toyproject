using System.Collections.Generic;
using UnityEngine;

public class SlowTrap : InstallableItem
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

    [Header("감속")]
    [SerializeField, Range(0f, 1f)]
    private float slowMultiplier = 0.5f;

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

    private readonly Dictionary<Enemy, ISlowable> slowedTargets =
        new Dictionary<Enemy, ISlowable>();

    private readonly List<Enemy> departedTargets = new List<Enemy>();

    public override bool CanRetrieve =>
        gameObject.activeSelf && isDeployed;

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

        ClearSlow();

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

        // 주변 장애물까지 거리 계산
        Vector3 origin = position + Vector3.up * 0.3f;

        float right = GetDistance(origin, Vector3.right);
        float left = GetDistance(origin, Vector3.left);
        float forward = GetDistance(origin, Vector3.forward);
        float back = GetDistance(origin, Vector3.back);

        float width = left + right;
        float depth = forward + back;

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

    private float GetDistance(
        Vector3 origin,
        Vector3 direction)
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

        if (Time.time >= expiresAt)
        {
            // 자연 만료는 회수로 처리하지 않는다.
            gameObject.SetActive(false);
            return;
        }

        var present = targetArea.Collect(areaCenter, areaHalfExtents, enemyLayers);

        // 죽음, 풀 반환, Collider 비활성화 또는 범위 이탈 시 감속을 해제한다.
        departedTargets.Clear();
        foreach (var pair in slowedTargets)
        {
            if (!present.ContainsKey(pair.Key))
                departedTargets.Add(pair.Key);
        }

        foreach (Enemy enemy in departedTargets)
        {
            ISlowable slowable = slowedTargets[enemy];
            slowedTargets.Remove(enemy);
            RemoveSlow(slowable);
        }

        // Collider가 여러 개인 적도 한 번만 감속시킨다.
        foreach (var pair in present)
        {
            if (slowedTargets.ContainsKey(pair.Key))
                continue;

            ISlowable slowable = pair.Value.GetComponentInParent<ISlowable>();
            if (slowable == null)
                continue;

            slowedTargets.Add(pair.Key, slowable);
            slowable.ApplySlow(this, Mathf.Clamp01(slowMultiplier));
        }
    }

    public override void Retrieve()
    {
        if (!CanRetrieve)
            return;

        base.Retrieve(); // OnDisable에서 효과와 상태 초기화
    }

    private void RemoveSlow(ISlowable slowable)
    {
        if (slowable == null ||
            (slowable is UnityEngine.Object obj && obj == null))
            return;

        slowable.RemoveSlow(this);
    }

    private void ClearSlow()
    {
        foreach (ISlowable slowable in slowedTargets.Values)
            RemoveSlow(slowable);

        slowedTargets.Clear();
        departedTargets.Clear();
    }

    private void OnDisable()
    {
        isThrown = false;
        isDeployed = false;
        expiresAt = 0f;

        ClearSlow();
        targetArea.Clear();
    }
}
