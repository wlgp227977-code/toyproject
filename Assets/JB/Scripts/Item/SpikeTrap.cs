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

    [Header("전개")]
    [SerializeField] private float maxSize = 3f;
    [SerializeField] private float thickness = 0.1f;
    [SerializeField] private float margin = 0.1f;

    [Header("피해")]
    [SerializeField] private float damage = 30f;

    private Rigidbody rb;
    private bool isThrown;
    private bool isDeployed;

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
        if(!isThrown)
        {
            return;
        }

        int layer = collision.gameObject.layer;

        if((groundLayers.value & (1 << layer)) == 0)
        {
            return;
        }

        for(int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint contact = collision.GetContact(i);

            if(contact.normal.y > 0.6f)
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
        if(width < 0.5f || depth < 0.5f)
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

        isDeployed = true;
        deployedTrap.SetActive(true);
    }

    private float GetDistance(Vector3 origin, Vector3 direction)
    {
        float maxDistance = maxSize * 0.5f;

        if(Physics.Raycast(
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

    private void OnTriggerEnter(Collider other)
    {
        if(!isDeployed)
        {
            return;
        }

        if((enemyLayers.value & (1 << other.gameObject.layer)) == 0)
        {
            return;
        }

        Enemy enemy = other.GetComponentInParent<Enemy>();

        if(enemy == null || enemy.IsDead)
        {
            return;
        }

        IDamageable damageable =
            other.GetComponentInParent<IDamageable>();

        if(damageable == null)
        {
            return;
        }

        isDeployed = false;

        Vector3 hitPoint =
            other.ClosestPoint(transform.position);

        damageable.OnDamage(
            damage,
            hitPoint,
            Vector3.up
        );

        gameObject.SetActive(false);
    }
}
