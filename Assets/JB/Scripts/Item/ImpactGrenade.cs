using System.Collections.Generic;
using UnityEngine;

public class ImpactGrenade : MonoBehaviour
{
    [Header("Explosion")]
    [SerializeField] private int damage = 30;
    [SerializeField] private float explosionRadius = 3f;

    private const float LifeTime = 5f;

    private Rigidbody rb;
    private bool isThrown;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Throw(Vector3 position, Vector3 direction, float force)
    {
        CancelInvoke();

        transform.position = position;
        transform.rotation = Quaternion.identity;

        isThrown = true;
        gameObject.SetActive(true);

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.AddForce(direction.normalized * force, ForceMode.Impulse);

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
        isThrown = false;

        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            explosionRadius,
            Physics.AllLayers,
            QueryTriggerInteraction.Collide
        );

        HashSet<ReinforceWall> damagedWalls = new HashSet<ReinforceWall>();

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
