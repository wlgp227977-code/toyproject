using UnityEngine;

// Optional target for isolated testing. Actual enemies implement IDamageable themselves.
public sealed class DemoDamageTarget : MonoBehaviour, IDamageable
{
    [SerializeField, Min(1f)] private float maxHealth = 100f;
    public float Health { get; private set; }
    public float MaxHealth => Mathf.Max(1f, maxHealth);
    public bool IsDead => Health <= 0f;
    private void Awake() => Health = MaxHealth;

    public void OnDamage(float damage, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (damage <= 0f || float.IsNaN(damage) || float.IsInfinity(damage) || IsDead)
            return;
        Health = Mathf.Max(0f, Health - damage);
        if (IsDead) gameObject.SetActive(false);
    }
}
