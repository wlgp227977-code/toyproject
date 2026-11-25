using UnityEngine;

// Test-only receiver. Replace with an adapter to your existing PlayerHealth.
public sealed class DemoHealthReceiver : MonoBehaviour, IHealthReceiver
{
    [SerializeField, Min(1)] private float maxHealth = 100;
    [SerializeField, Min(0)] private float health = 40;
    public float Health => health;
    public bool TryHeal(float amount)
    {
        if (amount <= 0 || health >= maxHealth || health <= 0) return false;
        health = Mathf.Min(maxHealth, health + amount); return true;
    }
}
