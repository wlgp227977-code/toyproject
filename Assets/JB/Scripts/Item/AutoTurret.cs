using UnityEngine;

public class AutoTurret : InstallableItem
{
    [Header("포탑")]
    [SerializeField] private Transform rotatingPart;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private LineRenderer bulletLine;

    [Header("탐지")]
    [SerializeField] private LayerMask enemyLayers;
    [SerializeField] private float detectionRadius = 10f;

    [Header("회전")]
    [SerializeField] private float scanAngle = 60f;
    [SerializeField] private float scanSpeed = 30f;
    [SerializeField] private float trackingSpeed = 120f;

    [Header("공격")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private float fireInterval = 0.2f;
    [SerializeField] private float attackAngle = 5f;
    [SerializeField] private float lineDuration = 0.05f;

    // SO owns the common combat tuning; prefab retains rotation / VFX settings.
    public void Configure(TurretData data)
    {
        if (data == null) return;
        damage = Mathf.Max(0f, data.damage);
        detectionRadius = Mathf.Max(0f, data.detectionRange);
        fireInterval = 60f / Mathf.Max(1f, data.fireRate);
    }

    private Quaternion initialTurretRotation;
    private Enemy target;

    private float scanTime;
    private float nextSearchTime;
    private float nextFireTime;
    private float lineEndTime;

    private readonly Collider[] targets = new Collider[32];
    private readonly RaycastHit[] rayHits = new RaycastHit[32];

    private void Awake()
    {
        if (rotatingPart != null) initialTurretRotation = rotatingPart.localRotation;
        if(bulletLine != null)
        {
            bulletLine.positionCount = 2;
            bulletLine.useWorldSpace = true;
            bulletLine.enabled = false;
        }
    }

    private void OnEnable()
    {
        target = null;
        if (rotatingPart != null) rotatingPart.localRotation = initialTurretRotation;
        scanTime = 0f;
        nextSearchTime = 0f;
        nextFireTime = 0f;

        if(bulletLine != null)
        {
            bulletLine.enabled = false;
        }
    }

    private void OnDisable()
    {
        if(bulletLine != null)
        {
            bulletLine.enabled = false;
        }
    }

    private void Update()
    {
        if(rotatingPart == null || muzzlePoint == null)
        {
            return;
        }

        // 탄도선 표시 시간 종료
        if(bulletLine != null && Time.time >= lineEndTime)
        {
            bulletLine.enabled = false;
        }

        // 일정 간격으로 적 탐색
        if(Time.time >= nextSearchTime)
        {
            FindTarget();
            nextSearchTime = Time.time + 0.2f;
        }

        // 적이 없으면 좌우 감시 회전
        if(target == null)
        {
            Scan();
            return;
        }

        // 적을 향해 회전
        Vector3 direction = target.enemyCollider.bounds.center
            - rotatingPart.position;

        direction.y = 0f;

        if(direction.sqrMagnitude < 0.001f)
        {
            return;
        }

        Quaternion rotation = Quaternion.LookRotation(direction);

        rotatingPart.rotation = Quaternion.RotateTowards(
            rotatingPart.rotation,
            rotation,
            trackingSpeed * Time.deltaTime
        );

        // 조준이 완료되면 공격
        if(Quaternion.Angle(rotatingPart.rotation, rotation) <= attackAngle
            && Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + fireInterval;
        }
    }

    private void Scan()
    {
        scanTime += Time.deltaTime;

        float angle = Mathf.PingPong(
            scanTime * scanSpeed,
            scanAngle * 2f
        ) - scanAngle;

        Quaternion rotation = transform.rotation
            * Quaternion.Euler(0f, angle, 0f);

        rotatingPart.rotation = Quaternion.RotateTowards(
            rotatingPart.rotation,
            rotation,
            scanSpeed * Time.deltaTime
        );
    }

    private void FindTarget()
    {
        // 현재 목표가 유효하면 유지
        if(IsValidTarget(target))
        {
            return;
        }

        target = null;
        float nearestDistance = Mathf.Infinity;

        int count = Physics.OverlapSphereNonAlloc(
            transform.position,
            detectionRadius,
            targets,
            enemyLayers,
            QueryTriggerInteraction.Ignore
        );

        for(int i = 0; i < count; i++)
        {
            Enemy enemy = targets[i].GetComponentInParent<Enemy>();

            if(!IsValidTarget(enemy))
            {
                continue;
            }

            float distance = (
                enemy.transform.position - transform.position
            ).sqrMagnitude;

            if(distance < nearestDistance)
            {
                nearestDistance = distance;
                target = enemy;
            }
        }
    }

    private bool IsValidTarget(Enemy enemy)
    {
        if(enemy == null || !enemy.isActiveAndEnabled || enemy.IsDead)
        {
            return false;
        }

        Collider enemyCollider = enemy.enemyCollider;

        if(enemyCollider == null || !enemyCollider.enabled)
        {
            return false;
        }

        Vector3 direction = enemyCollider.bounds.center
            - muzzlePoint.position;

        if(direction.sqrMagnitude >
            detectionRadius * detectionRadius)
        {
            return false;
        }

        // 적과 포탑 사이의 장애물 검사
        if(!TryGetFirstHit(direction, out RaycastHit hit))
        {
            return false;
        }

        return hit.collider.GetComponentInParent<Enemy>() == enemy;
    }

    private bool TryGetFirstHit(
        Vector3 direction,
        out RaycastHit firstHit)
    {
        firstHit = default;

        float distance = direction.magnitude;

        if(distance < 0.001f)
        {
            return false;
        }

        int count = Physics.RaycastNonAlloc(
            muzzlePoint.position,
            direction.normalized,
            rayHits,
            distance + 0.1f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        float nearestDistance = Mathf.Infinity;
        bool found = false;

        for(int i = 0; i < count; i++)
        {
            RaycastHit hit = rayHits[i];

            // 자신의 포탑 Collider는 무시
            if(hit.collider.transform.IsChildOf(transform))
            {
                continue;
            }

            if(hit.distance < nearestDistance)
            {
                nearestDistance = hit.distance;
                firstHit = hit;
                found = true;
            }
        }

        return found;
    }

    private void Fire()
    {
        if(!IsValidTarget(target))
        {
            return;
        }

        Vector3 direction = target.enemyCollider.bounds.center
            - muzzlePoint.position;

        if(!TryGetFirstHit(direction, out RaycastHit hit))
        {
            return;
        }

        IDamageable damageable =
            hit.collider.GetComponentInParent<IDamageable>();

        if(damageable != null)
        {
            damageable.OnDamage(
                damage,
                hit.point,
                hit.normal
            );
        }

        // 총구에서 명중 위치까지 탄도선 표시
        if(bulletLine != null)
        {
            bulletLine.SetPosition(0, muzzlePoint.position);
            bulletLine.SetPosition(1, hit.point);
            bulletLine.enabled = true;

            lineEndTime = Time.time + lineDuration;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
