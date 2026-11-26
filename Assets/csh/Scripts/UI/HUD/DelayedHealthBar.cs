using UnityEngine;
using UnityEngine.UI;

// HealthUI supplies the actual health ratio; this component only animates the trail.
[DisallowMultipleComponent]
public sealed class DelayedHealthBar : MonoBehaviour
{
    [SerializeField] private Image trailImage;
    [SerializeField, Min(0f)] private float damageDelay = .35f;
    [SerializeField, Min(0f)] private float recoverySpeed = 5f;
    private float target, displayed, delayRemaining;

    private void Awake()
    {
        if (trailImage == null) trailImage = GetComponent<Image>();
    }
    public void Snap(float ratio)
    {
        target = displayed = Mathf.Clamp01(ratio);
        delayRemaining = 0f;
        Paint();
    }
    public void SetTarget(float ratio, float previousTarget, float mainFill)
    {
        target = Mathf.Clamp01(ratio);
        if (target < previousTarget)
        {
            displayed = Mathf.Max(displayed, previousTarget, mainFill);
            delayRemaining = damageDelay;
        }
        else
        {
            // Healing removes the damage trail rather than displaying stale damage.
            displayed = Mathf.Max(target, mainFill);
            delayRemaining = 0f;
        }
        Paint();
    }
    public void Tick(float dt, float mainFill)
    {
        if (dt <= 0f) return;
        float remaining = Mathf.Max(0f, dt - delayRemaining);
        delayRemaining = Mathf.Max(0f, delayRemaining - dt);
        if (remaining > 0f && delayRemaining <= 0f)
        {
            float t = recoverySpeed <= 0f ? 1f : 1f - Mathf.Exp(-recoverySpeed * remaining);
            displayed = Mathf.Lerp(displayed, target, t);
            if (Mathf.Abs(displayed - target) < .0005f) displayed = target;
        }
        displayed = Mathf.Clamp01(Mathf.Max(displayed, mainFill));
        Paint();
    }
    private void Paint()
    {
        if (trailImage != null) trailImage.fillAmount = displayed;
    }
}
