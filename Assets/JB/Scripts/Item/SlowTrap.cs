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

    private readonly Dictionary<Collider, ISlowable> colliders
        = new Dictionary<Collider, ISlowable>();

    private readonly Dictionary<ISlowable, int> targets
        = new Dictionary<ISlowable, int>();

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


    private void OnTriggerEnter(Collider other)
    {

        if (!isDeployed)
        {
            return;
        }

        if ((enemyLayers.value & (1 << other.gameObject.layer)) == 0)
        {
            return;
        }

        if (colliders.ContainsKey(other))
        {
            return;
        }

        Enemy enemy = other.GetComponentInParent<Enemy>();

        if (enemy == null || enemy.IsDead)
        {
            return;
        }

        ISlowable slowable =
            other.GetComponentInParent<ISlowable>();

        if (slowable == null)
        {
            return;
        }

        colliders.Add(other, slowable);

        if (targets.TryGetValue(slowable, out int count))
        {
            targets[slowable] = count + 1;
        }
        else
        {
            targets.Add(slowable, 1);
            slowable.ApplySlow(this, slowMultiplier);
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (!colliders.TryGetValue(other, out ISlowable slowable))
        {
            return;
        }

        colliders.Remove(other);

        if (!targets.TryGetValue(slowable, out int count))
        {
            return;
        }

        if (count > 1)
        {
            targets[slowable] = count - 1;
        }
        else
        {
            targets.Remove(slowable);

            if (slowable is MonoBehaviour behaviour &&
               behaviour == null)
            {
                return;
            }

            slowable.RemoveSlow(this);
        }
    }

    public override void Retrieve()
    {
        if (!CanRetrieve)
        {
            return;
        }

        ClearSlow();
        isDeployed = false;

        base.Retrieve();
    }

    private void ClearSlow()
    {
        foreach (ISlowable slowable in targets.Keys)
        {
            if (slowable is MonoBehaviour behaviour &&
               behaviour == null)
            {
                continue;
            }

            slowable.RemoveSlow(this);
        }

        targets.Clear();
        colliders.Clear();
    }

    private void OnDisable()
    {
        ClearSlow();

        isThrown = false;
        isDeployed = false;
    }
}
