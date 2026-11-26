using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class HealthUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth health;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private Image healthBar;
    [SerializeField] private DelayedHealthBar delayedBar;
    [SerializeField, Min(0f)] private float fillSpeed = 14f;
    private float target;
    private float displayed;

    private void OnEnable()
    {
        if (health == null) return;
        health.HealthChanged += Refresh;
        Initialize();
    }
    private void Start()
    {
        // All scene Awake calls have run by now.
        if (health != null) Initialize();
        else Debug.LogWarning("HealthUI: assign PlayerHealth.", this);
    }
    private void OnDisable()
    {
        if (health != null) health.HealthChanged -= Refresh;
    }
    private void Initialize()
    {
        target = displayed = Ratio(health.Health, health.MaxHealth);
        SetText(health.Health, health.MaxHealth);
        if (healthBar != null) healthBar.fillAmount = displayed;
        if (delayedBar != null) delayedBar.Snap(target);
    }
    private void Refresh(float current, float maximum)
    {
        float next = Ratio(current, maximum);
        if (delayedBar != null) delayedBar.SetTarget(next, target, displayed);
        target = next;
        SetText(current, maximum);
        // Zero speed means instant rather than an indefinitely frozen bar.
        if (fillSpeed <= 0f)
        {
            displayed = target;
            if (healthBar != null) healthBar.fillAmount = displayed;
        }
    }
    private void Update()
    {
        float dt = Time.deltaTime;
        float t = fillSpeed <= 0f ? 1f : 1f - Mathf.Exp(-fillSpeed * dt);
        displayed = Mathf.Lerp(displayed, target, t);
        if (Mathf.Abs(displayed - target) < .0005f) displayed = target;
        if (healthBar != null) healthBar.fillAmount = displayed;
        if (delayedBar != null) delayedBar.Tick(dt, displayed);
    }
    private void SetText(float current, float maximum)
    {
        if (healthText != null)
            healthText.text = $"{Mathf.CeilToInt(Mathf.Max(0f, current))} / {Mathf.CeilToInt(maximum)}";
    }
    private static float Ratio(float current, float maximum) =>
        maximum > 0f ? Mathf.Clamp01(current / maximum) : 0f;
}
