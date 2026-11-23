using UnityEngine;
using UnityEngine.AI;

public class ReinforceWall : InstallableItem
{
    [Header("Wall Size")]
    [SerializeField] private float width = 2f;
    [SerializeField] private float height = 2f;
    [SerializeField] private float thickness = 0.2f;

    [Header("Health")]
    [SerializeField] private int maxHp = 30;
    private int currentHp;

    private Transform skin;
    private BoxCollider boxCollider;
    private NavMeshObstacle navMeshObstacle;

    public Vector3 Size => new Vector3(width, height, thickness);

    private void Awake()
    {
        skin = transform.Find("Skin");
        boxCollider = GetComponentInChildren<BoxCollider>();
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
            boxCollider = GetComponentInChildren<BoxCollider>();
        }

        if(navMeshObstacle == null)
        {
            navMeshObstacle = GetComponent<NavMeshObstacle>();
        }

        if(skin == null || boxCollider == null || navMeshObstacle == null)
        {
            Debug.LogWarning("ReinforceWall 컴포넌트를 확인해주세요.");
            return;
        }

        Vector3 size = Size;
        size.x = Mathf.Max(0.1f, size.x);
        size.y = Mathf.Max(0.1f, size.y);
        size.z = Mathf.Max(0.1f, size.z);

        Vector3 center = new Vector3(0f, size.y * 0.5f, 0f);

        skin.localPosition = center;
        skin.localScale = size;

        boxCollider.center = Vector3.zero;
        boxCollider.size = Vector3.one;
        boxCollider.isTrigger = false;

        navMeshObstacle.shape = NavMeshObstacleShape.Box;
        navMeshObstacle.center = center;
        navMeshObstacle.size = size;
        navMeshObstacle.carving = true;
    }

    public void TakeDamage(int damage)
    {
        if(damage <= 0 || !IsInstalled)
        {
            return;
        }

        currentHp = Mathf.Max(0, currentHp - damage);

        if(currentHp == 0)
        {
            Retrieve();
        }
    }
}
