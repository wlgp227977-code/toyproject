using UnityEngine;

public class DestructibleWall : MonoBehaviour, IDamageable
{
    [Header("벽 체력")]
    [SerializeField] private float maxHealth = 30f;

    private float currentHealth;
    private bool isDestroyed;
    private bool isGrenadeDamage;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void OnGrenadeDamage(
        float damage,
        Vector3 hitPoint,
        Vector3 hitNormal)
    {
        if(isDestroyed)
        {
            return;
        }

        isGrenadeDamage = true;

        try
        {
            OnDamage(damage, hitPoint, hitNormal);
        }
        finally
        {
            isGrenadeDamage = false;
        }
    }

    public void OnDamage(
        float damage,
        Vector3 hitPoint,
        Vector3 hitNormal)
    {
        if(!isGrenadeDamage || isDestroyed || damage <= 0f)
        {
            return;
        }

        currentHealth = Mathf.Max(0f, currentHealth - damage);

        if(currentHealth <= 0f)
        {
            DestroyWall();
        }
    }

    private void DestroyWall()
    {
        isDestroyed = true;
        gameObject.SetActive(false);
    }
}
