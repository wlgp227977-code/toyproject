using UnityEngine;
using ZeroCola.Checkpoint;

public class UsingItems : MonoBehaviour
{
    private const int MaxWallCount = 2;
    private const int MaxGrenadeCount = 3;
    private const int MaxSpikeTrapCount = 3;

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

    private Camera playerCamera;

    private ReinforceWall[] walls = new ReinforceWall[MaxWallCount];
    private ImpactGrenade[] grenades = new ImpactGrenade[MaxGrenadeCount];
    private SpikeTrap[] spikeTraps = new SpikeTrap[MaxSpikeTrapCount];

    private Collider[] overlapResults = new Collider[32];

    private int remainingGrenades = MaxGrenadeCount;
    private int remainingSpikeTraps = MaxSpikeTrapCount;

    private void Awake()
    {
        playerCamera = GetComponentInChildren<Camera>(true);

        if(wallPrefab == null || grenadePrefab == null ||
           spikeTrapPrefab == null || grenadeSpawnPoint == null ||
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
            RetrieveWall();
        }

        if(Input.GetKeyDown(grenadeKey))
        {
            ThrowGrenade();
        }

        if(Input.GetKeyDown(spikeTrapKey))
        {
            ThrowSpikeTrap();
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

        if(!TryGetInstallPosition(out Vector3 position, out Collider ground))
        {
            Debug.Log("설치할 바닥이 없습니다.");
            return;
        }

        Quaternion rotation = Quaternion.Euler(
            0f, transform.eulerAngles.y, 0f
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

    // 강화벽 회수

    private void RetrieveWall()
    {
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if(!Physics.Raycast(
            ray,
            out RaycastHit hit,
            retrieveDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            return;
        }

        ReinforceWall target =
            hit.collider.GetComponentInParent<ReinforceWall>();

        if(target == null)
        {
            return;
        }

        foreach(ReinforceWall wall in walls)
        {
            if(wall != target)
            {
                continue;
            }

            if(Vector3.Distance(
                transform.position,
                wall.transform.position) <= retrieveDistance)
            {
                wall.Retrieve();
                wallcount++;
            }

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

        Vector3 direction = GetThrowDirection();

        grenade.Throw(
            grenadeSpawnPoint.position,
            direction,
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

        Vector3 direction = GetThrowDirection();

        spikeTrap.Throw(
            grenadeSpawnPoint.position,
            direction,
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

    private void detectedObject()
    {
        if(checkpointMarine == null)
        {
            return;
        }

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if(Physics.Raycast(
            ray,
            out RaycastHit hit,
            1f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            if(hit.collider.GetComponentInParent<ReinforceWall>() != null)
            {
                checkpointMarine.Say($"{retrieveKey}를 눌러 회수");
            }
        }
    }
}
