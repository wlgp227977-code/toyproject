using System.Collections.Generic;
using UnityEngine;

public class ImpactGrenade : MonoBehaviour
{
    private const float LifeTime = 5f;

    [Header("폭발")]
    [SerializeField] private int damage = 30;
    [SerializeField] private float explosionRadius = 3f;
    [SerializeField] private LayerMask damageLayers = Physics.AllLayers;

    private Rigidbody rb;
    private bool isThrown;

    private readonly HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.isKinematic = false;
        rb.useGravity = true;
    }

    public void Throw(Vector3 position, Vector3 direction, float speed, float angle)
    {
        CancelInvoke();

        transform.position = position;
        transform.rotation = Quaternion.identity;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        float radians = angle * Mathf.Deg2Rad;

        Vector3 horizontal = Vector3.ProjectOnPlane(direction, Vector3.up);

        if(horizontal.sqrMagnitude < 0.0001f)
        {
            horizontal = Vector3.forward;
        }

        horizontal.Normalize();

        Vector3 velocity =
            horizontal * speed * Mathf.Cos(radians)
            + Vector3.up * speed * Mathf.Sin(radians);

        isThrown = true;
        gameObject.SetActive(true);

        rb.AddForce(velocity, ForceMode.VelocityChange);

        Invoke(nameof(Deactivate), LifeTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(!isThrown)
        {
            return;
        }

        Explode();
    }

    private void Explode()
    {
        if(!isThrown)
        {
            return;
        }

        isThrown = false;

        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            explosionRadius,
            damageLayers,
            QueryTriggerInteraction.Collide
        );

        damagedTargets.Clear();

        foreach(Collider hit in hits)
        {
            IDamageable target = hit.GetComponentInParent<IDamageable>();
            if(target == null || !damagedTargets.Add(target)) continue;
            if(target is MonoBehaviour behaviour && !behaviour.isActiveAndEnabled) continue;

            Vector3 point = hit.ClosestPoint(transform.position);
            Vector3 normal = (transform.position - point).normalized;
            // OverlapSphere has no contact normal; approximate the outward-facing normal.
            if(normal.sqrMagnitude < 0.001f) normal = Vector3.up;
            target.OnDamage(damage, point, normal);
        }

        damagedTargets.Clear();
        Debug.Log("충격 수류탄 폭발");

        Deactivate();
    }

    private void Deactivate()
    {
        CancelInvoke();
        isThrown = false;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        gameObject.SetActive(false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
