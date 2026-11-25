using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerHealth : MonoBehaviour, IDamageable, IHealthReceiver
{
    [SerializeField, Min(1f)] private float maxHealth = 100f;
    [SerializeField, Min(0f)] private float startingHealth = 100f;

    public float MaxHealth => Mathf.Max(1f, maxHealth);
    public float Health { get; private set; }
    public bool IsDead => Health <= 0f;

    public event Action<float, float> HealthChanged;
    public event Action<float, Vector3, Vector3> Damaged;
    public event Action Died;

    private void Awake()
    {
        Health = Mathf.Clamp(startingHealth, 0f, MaxHealth);
    }

    public void OnDamage(float damage, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (IsDead || !IsPositiveFinite(damage)) return;

        float previous = Health;
        Health = Mathf.Max(0f, Health - damage);
        float applied = previous - Health;
        if (applied <= 0f) return;

        bool died = IsDead;
        HealthChanged?.Invoke(Health, MaxHealth);
        Damaged?.Invoke(applied, hitPoint, hitNormal);
        if (died) Died?.Invoke();
    }

    public bool TryHeal(float amount)
    {
        if (IsDead || !IsPositiveFinite(amount) || Health >= MaxHealth)
            return false;

        float next = Mathf.Min(MaxHealth, Health + amount);
        if (next <= Health) return false;
        Health = next;
        HealthChanged?.Invoke(Health, MaxHealth);
        return true;
    }

    private static bool IsPositiveFinite(float value) =>
        value > 0f && !float.IsInfinity(value) && !float.IsNaN(value);
}
