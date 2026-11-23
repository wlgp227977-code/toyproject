using System.Collections.Generic;
using UnityEngine;

public class ImpactGrenade : MonoBehaviour
{
    private const float LifeTime = 5f;

    [Header("폭발")]
    [SerializeField] private int damage = 30;
    [SerializeField] private float explosionRadius = 3f;

    private Rigidbody rb;
    private bool isThrown;

    private HashSet<ReinforceWall> damagedWalls = new HashSet<ReinforceWall>();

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
            Physics.AllLayers,
            QueryTriggerInteraction.Collide
        );

        damagedWalls.Clear();

        foreach(Collider hit in hits)
        {
            ReinforceWall wall = hit.GetComponentInParent<ReinforceWall>();

            if(wall == null || !damagedWalls.Add(wall))
            {
                continue;
            }

            wall.TakeDamage(damage);
        }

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
