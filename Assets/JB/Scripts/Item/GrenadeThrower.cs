using UnityEngine;

public class GrenadeThrower : MonoBehaviour
{
    private const int MaxCount = 5;

    [Header("Grenade")]
    [SerializeField] private ImpactGrenade grenadePrefab;

    [Header("Throw")]
    [SerializeField] private float throwForce = 8f;
    [SerializeField] private float spawnDistance = 1f;

    private Camera playerCamera;
    private ImpactGrenade[] grenades = new ImpactGrenade[MaxCount];
    private int remainingCount = MaxCount;

    private void Awake()
    {
        playerCamera = GetComponentInChildren<Camera>(true);

        if(grenadePrefab == null || playerCamera == null)
        {
            Debug.LogError("Grenade Prefab 또는 Camera가 없습니다.");
            enabled = false;
            return;
        }

        CreatePool();
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Alpha3))
        {
            ThrowGrenade();
        }
    }

    private void CreatePool()
    {
        for(int i = 0; i < MaxCount; i++)
        {
            grenades[i] = Instantiate(grenadePrefab);
            grenades[i].gameObject.SetActive(false);
        }
    }

    private void ThrowGrenade()
    {
        if(remainingCount <= 0)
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

        Vector3 direction = playerCamera.transform.forward;

        Vector3 position =
            playerCamera.transform.position + direction * spawnDistance;

        grenade.Throw(position, direction, throwForce);

        remainingCount--;

        Debug.Log($"남은 수류탄: {remainingCount}");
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
}
