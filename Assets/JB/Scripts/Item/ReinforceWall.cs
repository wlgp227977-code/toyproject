using UnityEngine;
using UnityEngine.AI;

public class ReinforceWall : InstallableItem, IDamageable
{
    [Header("강화벽 크기")]
    [SerializeField] private float width = 2f;
    [SerializeField] private float height = 2f;
    [SerializeField] private float thickness = 0.2f;

    [Header("강화벽 체력")]
    [SerializeField] private float maxHp = 30f;

    private float currentHp;

    private Transform skin;
    private BoxCollider boxCollider;
    private NavMeshObstacle navMeshObstacle;

    public Vector3 Size => new Vector3(
        Mathf.Max(0.1f, width),
        Mathf.Max(0.1f, height),
        Mathf.Max(0.1f, thickness)
    );

    private void Awake()
    {
        skin = transform.Find("Skin");
        boxCollider = GetComponentInChildren<BoxCollider>(true);
        navMeshObstacle = GetComponent<NavMeshObstacle>();

        ApplySize();
    }

    private void OnEnable()
    {
        currentHp = maxHp;
    }

    [ContextMenu("Apply Wall Size")]
    private void ApplySize()
    {
        if(skin == null)
        {
            skin = transform.Find("Skin");
        }

        if(boxCollider == null)
        {
            boxCollider = GetComponentInChildren<BoxCollider>(true);
        }

        if(navMeshObstacle == null)
        {
            navMeshObstacle = GetComponent<NavMeshObstacle>();
        }

        if(skin == null || boxCollider == null || navMeshObstacle == null)
        {
            Debug.LogWarning("ReinforceWall 컴포넌트를 확인바람");
            return;
        }

        skin.localPosition = Vector3.zero;
        skin.localRotation = Quaternion.identity;
        skin.localScale = Size;

        boxCollider.center = Vector3.zero;
        boxCollider.size = Vector3.one;
        boxCollider.isTrigger = false;

        navMeshObstacle.shape = NavMeshObstacleShape.Box;
        navMeshObstacle.center = Vector3.zero;
        navMeshObstacle.size = Size;
        navMeshObstacle.carving = true;
    }

    public void OnDamage(
        float damage,
        Vector3 hitPoint,
        Vector3 hitNormal)
    {
        if(damage <= 0f || !IsInstalled)
        {
            return;
        }

        currentHp = Mathf.Max(0f, currentHp - damage);

        if(currentHp <= 0f)
        {
            Retrieve();
        }
    }
}
