using System.Collections.Generic;
using UnityEngine;

public class ImpactGrenade : MonoBehaviour
{
    [Header("폭발")]
    [SerializeField] private float explosionRadius = 3f;
    [SerializeField] private float damage = 20f;
    [SerializeField] private LayerMask damageLayers = Physics.AllLayers;

    private Rigidbody rb;
    private bool isThrown;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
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

        isThrown = true;

        rb.AddForce(velocity, ForceMode.VelocityChange);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(!isThrown)
        {
            return;
        }

        Vector3 position = transform.position;

        Explode(position);
    }

    private void Explode(Vector3 position)
    {
        isThrown = false;

        Collider[] hits = Physics.OverlapSphere(
            position,
            explosionRadius,
            damageLayers,
            QueryTriggerInteraction.Ignore
        );

        HashSet<IDamageable> damagedTargets =
            new HashSet<IDamageable>();

        foreach(Collider hit in hits)
        {
            IDamageable damageable =
                hit.GetComponentInParent<IDamageable>();

            if(damageable == null ||
               !damagedTargets.Add(damageable))
            {
                continue;
            }

            Vector3 hitPoint = hit.ClosestPoint(position);

            Vector3 hitNormal = hitPoint - position;

            if(hitNormal.sqrMagnitude < 0.001f)
            {
                hitNormal = Vector3.up;
            }
            else
            {
                hitNormal.Normalize();
            }

            damageable.OnDamage(
                damage,
                hitPoint,
                hitNormal
            );
        }

        Deactivate();
    }

    private void Deactivate()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        gameObject.SetActive(false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            explosionRadius
        );
    }
}
