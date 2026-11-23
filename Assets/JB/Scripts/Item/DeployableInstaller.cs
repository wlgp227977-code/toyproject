using UnityEngine;

public class DeployableInstaller : MonoBehaviour
{
    private const int MaxCount = 5;

    [Header("Prefab")]
    [SerializeField] private InstallableItem barricadePrefab;

    [Header("Install")]
    [SerializeField] private float installDistance = 2f;
    private float installHeight = 0.5f;
    private Vector3 checkOffset = new Vector3(0f, 0.02f, 0f);
    private Vector3 checkHalfExtents = new Vector3(0.5f, 0.48f, 0.5f);
    private LayerMask blockingLayers = Physics.AllLayers;

    [Header("Retrieve")]
    [SerializeField] private float retrieveDistance = 2f;

    private Camera playerCamera;
    private InstallableItem[] barricades = new InstallableItem[MaxCount];
    private Collider[] overlapResults = new Collider[32];

    private void Awake()
    {
        playerCamera = GetComponentInChildren<Camera>(true);

        if(barricadePrefab == null || playerCamera == null)
        {
            Debug.LogError("Barricade Prefab 또는 Camera가 없음");
            enabled = false;
            return;
        }

        CreatePool();
    }

    private void Update()//임시 테스트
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
            barricades[i] = Instantiate(barricadePrefab);
            barricades[i].Retrieve();
        }
    }

    private void Install()
    {
        InstallableItem barricade = GetAvailableBarricade();

        if(barricade == null)
        {
            Debug.Log("최대 설치 개수에 도달");
            return;
        }

        Vector3 position = GetInstallPosition();
        Quaternion rotation = transform.rotation;

        if(IsBlocked(position, rotation))
        {
            Debug.Log("설치 할 수 없음");
            return;
        }

        barricade.Install(position, rotation);
    }

    private Vector3 GetInstallPosition()
    {
        Vector3 position =
            transform.position + transform.forward * installDistance;

        position.y += installHeight;

        return position;
    }

    private InstallableItem GetAvailableBarricade()
    {
        foreach(InstallableItem barricade in barricades)
        {
            if(!barricade.IsInstalled)
            {
                return barricade;
            }
        }

        return null;
    }

    private bool IsBlocked(Vector3 position, Quaternion rotation)
    {
        int count = Physics.OverlapBoxNonAlloc(
            position + checkOffset,
            checkHalfExtents,
            overlapResults,
            rotation,
            blockingLayers,
            QueryTriggerInteraction.Ignore
        );

        if(count == overlapResults.Length)
        {
            return true;
        }

        for(int i = 0; i < count; i++)
        {
            Collider hit = overlapResults[i];

            if(hit == null || hit.transform.IsChildOf(transform))
            {
                continue;
            }

            return true;
        }

        return false;
    }

    private void Retrieve()
    {
        InstallableItem barricade = GetTargetBarricade();

        if(barricade == null || !IsMyBarricade(barricade))
        {
            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            barricade.transform.position
        );

        if(distance > retrieveDistance)
        {
            Debug.Log("회수 거리를 벗어났음");
            return;
        }

        barricade.Retrieve();
    }

    private InstallableItem GetTargetBarricade()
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

        return hit.collider.GetComponentInParent<InstallableItem>();
    }

    private bool IsMyBarricade(InstallableItem target)
    {
        foreach(InstallableItem barricade in barricades)
        {
            if(barricade == target)
            {
                return true;
            }
        }

        return false;
    }
}
