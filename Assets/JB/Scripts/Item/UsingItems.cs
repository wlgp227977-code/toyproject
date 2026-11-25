using UnityEngine;
using ZeroCola.Checkpoint;

public class UsingItems : MonoBehaviour
{
    private const int MaxWallCount = 2;
    private const int MaxGrenadeCount = 3;
    private const int MaxSpikeTrapCount = 3;
    private const int MaxSlowTrapCount = 3;

    private const float RayHeight = 2f;
    private const float RayDistance = 5f;
    private const float CheckMargin = 0.02f;
    private const float AimDistance = 30f;

    [SerializeField] private CheckpointMarine checkpointMarine;

    public int wallcount { get; private set; } = MaxWallCount;
    public string Notice { get; private set; }
    public float NoticeUntil { get; private set; }

    [Header("키 설정 (임시)")]
    [SerializeField] private KeyCode grenadeKey = KeyCode.G;
    [SerializeField] private KeyCode installKey = KeyCode.T;
    [SerializeField] private KeyCode retrieveKey = KeyCode.V;
    [SerializeField] private KeyCode spikeTrapKey = KeyCode.Alpha4;
    [SerializeField] private KeyCode slowTrapKey = KeyCode.Alpha5;

    [Header("강화벽")]
    [SerializeField] private ReinforceWall wallPrefab;
    [SerializeField] private float installDistance = 2f;
    [SerializeField] private float retrieveDistance = 2f;
    [SerializeField] private LayerMask groundLayers = Physics.AllLayers;

    [Header("충격 수류탄")]
    [SerializeField] private ImpactGrenade grenadePrefab;
    [SerializeField] private Transform grenadeSpawnPoint;
    [SerializeField] private float throwSpeed = 8f;
    [SerializeField] private float throwAngle = 30f;

    [Header("가시덫")]
    [SerializeField] private SpikeTrap spikeTrapPrefab;
    [SerializeField] private float spikeThrowSpeed = 8f;
    [SerializeField] private float spikeThrowAngle = 30f;

    [Header("감속덫")]
    [SerializeField] private SlowTrap slowTrapPrefab;
    [SerializeField] private float slowThrowSpeed = 8f;
    [SerializeField] private float slowThrowAngle = 30f;

    private Camera playerCamera;

    private ReinforceWall[] walls =
        new ReinforceWall[MaxWallCount];

    private ImpactGrenade[] grenades =
        new ImpactGrenade[MaxGrenadeCount];

    private SpikeTrap[] spikeTraps =
        new SpikeTrap[MaxSpikeTrapCount];

    private SlowTrap[] slowTraps =
        new SlowTrap[MaxSlowTrapCount];

    private Collider[] overlapResults = new Collider[32];

    private int remainingGrenades = MaxGrenadeCount;
    private int remainingSpikeTraps = MaxSpikeTrapCount;
    private int remainingSlowTraps = MaxSlowTrapCount;

    private void Awake()
    {
        playerCamera = GetComponentInChildren<Camera>(true);

        if(wallPrefab == null ||
           grenadePrefab == null ||
           spikeTrapPrefab == null ||
           slowTrapPrefab == null ||
           grenadeSpawnPoint == null ||
           playerCamera == null)
        {
            Debug.LogError("UsingItems의 참조를 확인해주세요.");
            enabled = false;
            return;
        }

        CreatePool();
    }

    private void Update()
    {
        detectedObject();

        if(Input.GetKeyDown(installKey))
        {
            InstallWall();
        }

        if(Input.GetKeyDown(retrieveKey))
        {
            RetrieveItem();
        }

        if(Input.GetKeyDown(grenadeKey))
        {
            ThrowGrenade();
        }

        if(Input.GetKeyDown(spikeTrapKey))
        {
            ThrowSpikeTrap();
        }

        if(Input.GetKeyDown(slowTrapKey))
        {
            ThrowSlowTrap();
        }
    }

    private void CreatePool()
    {
        for(int i = 0; i < MaxWallCount; i++)
        {
            walls[i] = Instantiate(wallPrefab);
            walls[i].Retrieve();
        }

        for(int i = 0; i < MaxGrenadeCount; i++)
        {
            grenades[i] = Instantiate(grenadePrefab);
            grenades[i].gameObject.SetActive(false);
        }

        for(int i = 0; i < MaxSpikeTrapCount; i++)
        {
            spikeTraps[i] = Instantiate(spikeTrapPrefab);
            spikeTraps[i].gameObject.SetActive(false);
        }

        for(int i = 0; i < MaxSlowTrapCount; i++)
        {
            slowTraps[i] = Instantiate(slowTrapPrefab);
            slowTraps[i].gameObject.SetActive(false);
        }
    }

    // 강화벽 설치

    private void InstallWall()
    {
        ReinforceWall wall = GetAvailableWall();

        if(wall == null)
        {
            Debug.Log("최대 설치 개수에 도달했습니다.");
            return;
        }

        if(!TryGetInstallPosition(
            out Vector3 position,
            out Collider ground))
        {
            Debug.Log("설치할 바닥이 없습니다.");
            return;
        }

        Quaternion rotation = Quaternion.Euler(
            0f,
            transform.eulerAngles.y,
            0f
        );

        if(IsBlocked(position, rotation, wall.Size, ground))
        {
            Debug.Log("설치할 수 없습니다.");
            return;
        }

        wall.Install(position, rotation);
        wallcount--;
    }

    private ReinforceWall GetAvailableWall()
    {
        foreach(ReinforceWall wall in walls)
        {
            if(!wall.IsInstalled)
            {
                return wall;
            }
        }

        return null;
    }

    private bool TryGetInstallPosition(
        out Vector3 position,
        out Collider ground)
    {
        Vector3 target =
            transform.position + transform.forward * installDistance;

        Vector3 rayStart = target + Vector3.up * RayHeight;

        if(Physics.Raycast(
            rayStart,
            Vector3.down,
            out RaycastHit hit,
            RayDistance,
            groundLayers,
            QueryTriggerInteraction.Ignore))
        {
            position = hit.point
                + Vector3.up * (wallPrefab.Size.y * 0.5f);

            ground = hit.collider;
            return true;
        }

        position = Vector3.zero;
        ground = null;
        return false;
    }

    private bool IsBlocked(
        Vector3 position,
        Quaternion rotation,
        Vector3 size,
        Collider ground)
    {
        Vector3 halfExtents = size * 0.5f;

        halfExtents.y = Mathf.Max(
            0.01f,
            halfExtents.y - CheckMargin
        );

        int count = Physics.OverlapBoxNonAlloc(
            position + Vector3.up * CheckMargin,
            halfExtents,
            overlapResults,
            rotation,
            Physics.AllLayers,
            QueryTriggerInteraction.Ignore
        );

        if(count == overlapResults.Length)
        {
            return true;
        }

        for(int i = 0; i < count; i++)
        {
            Collider hit = overlapResults[i];

            if(hit == null || hit == ground ||
               hit.transform.IsChildOf(transform))
            {
                continue;
            }

            return true;
        }

        return false;
    }

    // 설치형 아이템 공통 회수

    private void RetrieveItem()
    {
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        RaycastHit[] hits = Physics.RaycastAll(
            ray,
            retrieveDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide
        );

        System.Array.Sort(
            hits,
            (a, b) => a.distance.CompareTo(b.distance)
        );

        foreach(RaycastHit hit in hits)
        {
            // 플레이어 자신의 Collider 무시
            if(hit.collider.transform.IsChildOf(transform))
            {
                continue;
            }

            IRetrievable target =
                hit.collider.GetComponentInParent<IRetrievable>();

            if(target == null)
            {
                // 감지용 Trigger는 무시하고 계속 검사
                if(hit.collider.isTrigger)
                {
                    continue;
                }

                // 벽이나 지형이 가로막고 있으면 회수 불가
                return;
            }

            if(!target.CanRetrieve)
            {
                return;
            }

            // 강화벽 회수
            foreach(ReinforceWall wall in walls)
            {
                if(ReferenceEquals(target, wall))
                {
                    target.Retrieve();
                    wallcount++;
                    return;
                }
            }

            // 감속덫 회수
            foreach(SlowTrap trap in slowTraps)
            {
                if(ReferenceEquals(target, trap))
                {
                    target.Retrieve();
                    remainingSlowTraps++;
                    return;
                }
            }

            // 현재 플레이어가 관리하지 않는 아이템
            return;
        }
    }

    // 충격 수류탄 투척

    private void ThrowGrenade()
    {
        if(remainingGrenades <= 0)
        {
            Debug.Log("수류탄이 없습니다.");
            return;
        }

        ImpactGrenade grenade = GetAvailableGrenade();

        if(grenade == null)
        {
            Debug.Log("사용 가능한 수류탄이 없습니다.");
            return;
        }

        grenade.Throw(
            grenadeSpawnPoint.position,
            GetThrowDirection(),
            throwSpeed,
            throwAngle
        );

        remainingGrenades--;
    }

    private ImpactGrenade GetAvailableGrenade()
    {
        foreach(ImpactGrenade grenade in grenades)
        {
            if(!grenade.gameObject.activeSelf)
            {
                return grenade;
            }
        }

        return null;
    }

    // 가시덫 투척

    private void ThrowSpikeTrap()
    {
        if(remainingSpikeTraps <= 0)
        {
            Debug.Log("가시덫이 없습니다.");
            return;
        }

        SpikeTrap spikeTrap = GetAvailableSpikeTrap();

        if(spikeTrap == null)
        {
            Debug.Log("사용 가능한 가시덫이 없습니다.");
            return;
        }

        spikeTrap.Throw(
            grenadeSpawnPoint.position,
            GetThrowDirection(),
            spikeThrowSpeed,
            spikeThrowAngle
        );

        remainingSpikeTraps--;
    }

    private SpikeTrap GetAvailableSpikeTrap()
    {
        foreach(SpikeTrap spikeTrap in spikeTraps)
        {
            if(!spikeTrap.gameObject.activeSelf)
            {
                return spikeTrap;
            }
        }

        return null;
    }

    // 감속덫 투척

    private void ThrowSlowTrap()
    {
        if(remainingSlowTraps <= 0)
        {
            Debug.Log("감속덫이 없습니다.");
            return;
        }

        SlowTrap slowTrap = GetAvailableSlowTrap();

        if(slowTrap == null)
        {
            Debug.Log("사용 가능한 감속덫이 없습니다.");
            return;
        }

        slowTrap.Throw(
            grenadeSpawnPoint.position,
            GetThrowDirection(),
            slowThrowSpeed,
            slowThrowAngle
        );

        remainingSlowTraps--;
    }

    private SlowTrap GetAvailableSlowTrap()
    {
        foreach(SlowTrap slowTrap in slowTraps)
        {
            if(!slowTrap.gameObject.activeSelf)
            {
                return slowTrap;
            }
        }

        return null;
    }

    // 공통 투척 방향

    private Vector3 GetThrowDirection()
    {
        Vector3 targetPosition =
            playerCamera.transform.position
            + playerCamera.transform.forward * AimDistance;

        Vector3 direction =
            targetPosition - grenadeSpawnPoint.position;

        direction.y = 0f;

        return direction.normalized;
    }

    // 회수 안내

    private void detectedObject()
    {
        if(checkpointMarine == null)
        {
            return;
        }

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        RaycastHit[] hits = Physics.RaycastAll(
            ray,
            retrieveDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide
        );

        System.Array.Sort(
            hits,
            (a, b) => a.distance.CompareTo(b.distance)
        );

        foreach(RaycastHit hit in hits)
        {
            if(hit.collider.transform.IsChildOf(transform))
            {
                continue;
            }

            IRetrievable target =
                hit.collider.GetComponentInParent<IRetrievable>();

            if(target == null)
            {
                if(hit.collider.isTrigger)
                {
                    continue;
                }

                return;
            }

            if(target.CanRetrieve)
            {
                checkpointMarine.Say($"{retrieveKey}를 눌러 회수");
            }

            return;
        }
    }
}
