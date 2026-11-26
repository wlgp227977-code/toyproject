using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(CapsuleCollider))]
[DefaultExecutionOrder(-30)]
public sealed class PlayerCrouch : MonoBehaviour
{
    [SerializeField] private Transform stancePivot;
    [SerializeField, Min(0.1f)] private float crouchHeight = 1.15f;
    [SerializeField, Min(0f)] private float crouchSpeed = 2.5f;
    [SerializeField, Min(0.01f)] private float cameraSpeed = 5f;
    [SerializeField] private LayerMask obstructionMask = ~0;
    [SerializeField, Min(0.001f)] private float clearanceSkin = 0.02f;

    private CapsuleCollider capsule;
    private float standingHeight;
    private Vector3 standingCenter, standingPivotPosition;
    private bool requested;
    private bool ready;
    public bool IsCrouching { get; private set; }
    public float CrouchSpeed => crouchSpeed;
    public bool WantsCrouch => requested;

    private void Awake()
    {
        capsule = GetComponent<CapsuleCollider>();
        if (capsule.direction != 1 || stancePivot == null || stancePivot.parent != transform)
        {
            Debug.LogError("PlayerCrouch: assign a direct child StancePivot and a Y-axis CapsuleCollider.", this);
            enabled = false;
            return;
        }
        standingHeight = capsule.height;
        standingCenter = capsule.center;
        standingPivotPosition = stancePivot.localPosition;
        ready = true;
    }

    public void SetRequested(bool value) => requested = value;

    private void FixedUpdate()
    {
        if (!ready || requested == IsCrouching) return;
        if (!requested && !HasStandingClearance()) return;
        float height = requested ? Mathf.Clamp(crouchHeight, capsule.radius * 2f, standingHeight) : standingHeight;
        // Keep the capsule bottom at its original local height.
        Vector3 center = standingCenter + Vector3.up * ((height - standingHeight) * 0.5f);
        if (requested)
        {
            capsule.height = height;
            capsule.center = center;
        }
        else
        {
            capsule.center = center;
            capsule.height = height;
        }
        IsCrouching = requested;
    }

    private bool HasStandingClearance()
    {
        // Upright, unit-scale player root. Test the expanded upper portion only.
        float radius = Mathf.Max(0.001f, capsule.radius - clearanceSkin);
        Vector3 currentTop = transform.TransformPoint(capsule.center + Vector3.up * Mathf.Max(0f, capsule.height * 0.5f - capsule.radius));
        Vector3 standingTop = transform.TransformPoint(standingCenter + Vector3.up * Mathf.Max(0f, standingHeight * 0.5f - capsule.radius));
        foreach (Collider hit in Physics.OverlapCapsule(currentTop, standingTop, radius, obstructionMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
            return false;
        }
        return true;
    }

    private void LateUpdate()
    {
        if (!ready) return;
        float drop = standingHeight - capsule.height;
        Vector3 target = standingPivotPosition - Vector3.up * drop;
        stancePivot.localPosition = Vector3.MoveTowards(stancePivot.localPosition, target, cameraSpeed * Time.deltaTime);
    }
}
