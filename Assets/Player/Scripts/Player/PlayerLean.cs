using UnityEngine;

[DisallowMultipleComponent]
[DefaultExecutionOrder(-20)]
public sealed class PlayerLean : MonoBehaviour
{
    [SerializeField] private Transform leanPivot;
    [SerializeField, Min(0f)] private float leanDistance = 0.28f;
    [SerializeField, Range(0f, 45f)] private float leanAngle = 12f;
    [SerializeField, Min(0.01f)] private float leanSpeed = 6f;
    [SerializeField, Min(0.01f)] private float probeRadius = 0.15f;
    [SerializeField, Min(0f)] private float wallSkin = 0.03f;
    [SerializeField] private LayerMask obstructionMask = ~0;
    private Vector3 neutralPosition;
    private Quaternion neutralRotation;
    private float requested, offset;
    private bool ready;
    public bool IsLeaning => Mathf.Abs(requested) > 0.01f || Mathf.Abs(offset) > 0.01f;
    public float LeanAmount => leanDistance > 0f ? offset / leanDistance : 0f;

    private void Awake()
    {
        if (leanPivot == null || leanPivot.parent == null || !leanPivot.IsChildOf(transform))
        {
            Debug.LogError("PlayerLean: assign LeanPivot under StancePivot.", this);
            enabled = false;
            return;
        }
        neutralPosition = leanPivot.localPosition;
        neutralRotation = leanPivot.localRotation;
        ready = true;
    }

    public void SetLeanInput(float value) => requested = Mathf.Clamp(value, -1f, 1f);

    private void LateUpdate()
    {
        if (!ready || Time.deltaTime <= 0f) return;
        Vector3 origin = leanPivot.parent.TransformPoint(neutralPosition);
        Vector3 right = leanPivot.parent.right;
        float leftLimit = GetClearance(origin, -right);
        float rightLimit = GetClearance(origin, right);
        float target = Mathf.Clamp(requested * leanDistance, -leftLimit, rightLimit);
        offset = Mathf.MoveTowards(offset, target, leanSpeed * Time.deltaTime);
        // Snap inward if moving near a wall; outward movement remains smooth.
        offset = Mathf.Clamp(offset, -leftLimit, rightLimit);
        leanPivot.localPosition = neutralPosition + Vector3.right * offset;
        leanPivot.localRotation = neutralRotation * Quaternion.Euler(0f, 0f, -LeanAmount * leanAngle);
    }

    private float GetClearance(Vector3 origin, Vector3 direction)
    {
        if (leanDistance <= 0f) return 0f;
        foreach (Collider hit in Physics.OverlapSphere(origin, probeRadius, obstructionMask, QueryTriggerInteraction.Ignore))
            if (!IsOwn(hit)) return 0f;
        float limit = leanDistance;
        foreach (RaycastHit hit in Physics.SphereCastAll(origin, probeRadius, direction, leanDistance + wallSkin, obstructionMask, QueryTriggerInteraction.Ignore))
        {
            if (IsOwn(hit.collider)) continue;
            limit = Mathf.Min(limit, Mathf.Max(0f, hit.distance - wallSkin));
        }
        return limit;
    }

    private bool IsOwn(Collider hit) => hit == null || hit.transform == transform || hit.transform.IsChildOf(transform);

    private void OnDisable()
    {
        requested = offset = 0f;
        if (!ready || leanPivot == null) return;
        leanPivot.localPosition = neutralPosition;
        leanPivot.localRotation = neutralRotation;
    }
}
