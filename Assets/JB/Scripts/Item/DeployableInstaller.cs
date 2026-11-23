using UnityEngine;

public class DeployableInstaller : MonoBehaviour
{
    private const int MaxCount = 5;
    private const float CheckMargin = 0.02f;
    private const float RayHeight = 2f;
    private const float RayDistance = 5f;

    [Header("Prefab")]
    [SerializeField] private ReinforceWall wallPrefab;

    [Header("Install")]
    [SerializeField] private float installDistance = 2f;
    [SerializeField] private LayerMask groundLayers;

    [Header("Retrieve")]
    [SerializeField] private float retrieveDistance = 2f;

    private Camera playerCamera;
    private ReinforceWall[] walls = new ReinforceWall[MaxCount];
    private Collider[] overlapResults = new Collider[32];

    private void Awake()
    {
        playerCamera = GetComponentInChildren<Camera>(true);

        if(wallPrefab == null || playerCamera == null)
        {
            Debug.LogError("ReinforceWall Prefab 또는 Camera가 없습니다.");
            enabled = false;
            return;
        }

        CreatePool();
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            Install();
        }

        if(Input.GetKeyDown(KeyCode.Alpha2))
        {
            Retrieve();
        }
    }

    private void CreatePool()
    {
        for(int i = 0; i < MaxCount; i++)
        {
            walls[i] = Instantiate(wallPrefab);
            walls[i].Retrieve();
        }
    }

    private void Install()
    {
        ReinforceWall wall = GetAvailableWall();

        if(wall == null)
        {
            Debug.Log("최대 설치 개수에 도달했습니다.");
            return;
        }

        if(!TryGetInstallPosition(out Vector3 position, out Collider ground))
        {
            Debug.Log("설치 할 수 없습니다. 바닥이 없습니다.");
            return;
        }

        Quaternion rotation = Quaternion.Euler(
            0f, transform.eulerAngles.y, 0f
        );

        if(IsBlocked(position, rotation, wall.Size, ground))
        {
            Debug.Log("설치 할 수 없습니다.");
            return;
        }

        wall.Install(position, rotation);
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
            position = hit.point + Vector3.up * (wallPrefab.Size.y * 0.5f);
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
        halfExtents.y = Mathf.Max(0.01f, halfExtents.y - CheckMargin);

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

            if(hit == null || hit == ground)
            {
                continue;
            }

            if(hit.transform.IsChildOf(transform))
            {
                continue;
            }

            return true;
        }

        return false;
    }

    private void Retrieve()
    {
        ReinforceWall wall = GetTargetWall();

        if(wall == null || !IsMyWall(wall))
        {
            return;
        }

        if(Vector3.Distance(transform.position, wall.transform.position)
            > retrieveDistance)
        {
            return;
        }

        wall.Retrieve();
    }

    private ReinforceWall GetTargetWall()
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
            return null;
        }

        return hit.collider.GetComponentInParent<ReinforceWall>();
    }

    private bool IsMyWall(ReinforceWall target)
    {
        foreach(ReinforceWall wall in walls)
        {
            if(wall == target)
            {
                return true;
            }
        }

        return false;
    }
}
