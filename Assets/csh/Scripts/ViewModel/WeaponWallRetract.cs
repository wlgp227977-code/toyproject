using System;
using UnityEngine;

[DisallowMultipleComponent]
[DefaultExecutionOrder(100)]
[RequireComponent(typeof(PlayerEquipment))]
public sealed class WeaponWallRetract : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform gameplayAim;
    [SerializeField] private Transform collisionPivot;
    [SerializeField] private LayerMask obstructionMask;

    [Header("Collision")]
    [SerializeField, Min(0.001f)] private float probeRadius = 0.04f;
    [SerializeField, Min(0f)] private float wallClearance = 0.03f;
    [SerializeField, Min(0f)] private float anticipation = 0.08f;
    [SerializeField, Min(0f)] private float maxRetraction = 0.55f;
    [SerializeField, Min(0.01f)] private float retractSpeed = 4f;
    [SerializeField, Min(0.01f)] private float returnSpeed = 2f;

    [Header("ADS obstruction")]
    [SerializeField, Min(0f)] private float adsRetractionThreshold = .005f;

    [Header("Temporary test fallback (metres from aim plane)")]
    [SerializeField] private bool allowMuzzleFallback = true;
    [SerializeField, Min(0.05f)] private float primaryFallbackReach = 0.65f;
    [SerializeField, Min(0.05f)] private float secondaryFallbackReach = 0.35f;
    [SerializeField] private Vector2 fallbackProbeOffset = new Vector2(0.15f, -0.15f);

    [Header("Runtime debug (updated automatically)")]
    [SerializeField] private string status = "Not initialized";
    [SerializeField] private Transform activeAim;
    [SerializeField] private Transform activeMuzzle;
    [SerializeField] private string obstacleName;
    [SerializeField] private bool usingFallback;
    [SerializeField] private float muzzleDepth;
    [SerializeField] private float obstacleDistance = -1f;
    [SerializeField] private float currentRetraction;
    [SerializeField] private float targetRetraction;

    private PlayerEquipment equipment;
    private Transform boundPivot;
    private Vector3 restPosition;
    private Vector3 probeOrigin, probeDirection;
    private float probeDistance;
    private bool hasProbe;

    public float Retraction => currentRetraction;
    public float TargetRetraction => targetRetraction;
    public bool BlocksADS => isActiveAndEnabled &&
        Mathf.Max(currentRetraction, targetRetraction) > Mathf.Max(0f, adsRetractionThreshold);
    public event Action ADSObstructed;
    private bool wasBlockingADS;

    private void PublishADSObstruction()
    {
        bool blocked = BlocksADS;
        bool newlyBlocked = blocked && !wasBlockingADS;
        wasBlockingADS = blocked;
        if (newlyBlocked) ADSObstructed?.Invoke();
    }
    // Compatible with the previously delivered ADS integration.
    public Vector3 WorldOffset => boundPivot != null && boundPivot.parent != null
        ? boundPivot.parent.TransformVector(boundPivot.localPosition - restPosition)
        : Vector3.zero;

    private void Awake()
    {
        equipment = GetComponent<PlayerEquipment>();
        BindPivot();
    }

    private void BindPivot()
    {
        if (boundPivot == collisionPivot) return;
        ResetPose();
        boundPivot = collisionPivot;
        if (boundPivot != null) restPosition = boundPivot.localPosition;
    }

    private Transform ResolveAim()
    {
        if (gameplayAim != null) return gameplayAim;
        Camera cam = GetComponentInChildren<Camera>(true);
        return cam != null ? cam.transform : null;
    }

    private void LateUpdate()
    {
        BindPivot();
        activeAim = ResolveAim();
        activeMuzzle = equipment.Rig != null ? equipment.Rig.muzzle : null;
        obstacleName = string.Empty;
        obstacleDistance = -1f;
        muzzleDepth = 0f;
        usingFallback = false;
        hasProbe = false;

        if (boundPivot == null || boundPivot.parent == null || !boundPivot.IsChildOf(transform))
        { Fail("Assign Collision Pivot under PlayerRoot"); return; }
        if (activeAim == null || activeAim == boundPivot || activeAim.IsChildOf(boundPivot))
        { Fail("Assign LookPivot or camera outside CollisionPivot"); return; }
        if (obstructionMask.value == 0)
        { Fail("Obstruction Mask is Nothing"); return; }
        if (!(equipment.CurrentData is WeaponData data) || equipment.Instance == null)
        { Fail("No equipped weapon"); return; }
        if (!equipment.Instance.transform.IsChildOf(boundPivot))
        { Fail("WeaponMount / equipped instance must be under CollisionPivot"); return; }
        if (Time.deltaTime <= 0f) { status = "Paused"; return; }

        Vector3 forward = activeAim.forward;
        Vector3 origin;
        string fallbackReason = "";
        if (activeMuzzle == null)
        {
            fallbackReason = "Muzzle not assigned";
            origin = activeAim.position;
        }
        else if (!activeMuzzle.IsChildOf(equipment.Instance.transform))
        {
            fallbackReason = "Muzzle is not under equipped instance";
            origin = activeAim.position;
        }
        else
        {
            Vector3 neutralMuzzle = activeMuzzle.position - WorldOffset;
            muzzleDepth = Vector3.Dot(neutralMuzzle - activeAim.position, forward);
            origin = neutralMuzzle - forward * muzzleDepth;
            if (muzzleDepth <= 0.01f) fallbackReason = "Muzzle not in front of aim";
        }

        if (fallbackReason.Length != 0)
        {
            if (!allowMuzzleFallback) { Fail(fallbackReason); return; }
            usingFallback = true;
            muzzleDepth = Mathf.Max(.05f, data.weaponSlot == WeaponSlot.Primary
                ? primaryFallbackReach : secondaryFallbackReach);
            origin = activeAim.position + activeAim.right * fallbackProbeOffset.x
                + activeAim.up * fallbackProbeOffset.y;
        }

        probeOrigin = origin;
        probeDirection = forward;
        probeDistance = muzzleDepth + wallClearance + anticipation;
        hasProbe = true;
        float radius = Mathf.Max(.001f, probeRadius);
        float required = 0f;
        float desired = 0f;
        if (Physics.CheckSphere(origin, radius, obstructionMask, QueryTriggerInteraction.Ignore))
        {
            required = desired = maxRetraction;
            obstacleName = "Probe starts overlapped (check layers / wall)";
            obstacleDistance = 0f;
        }
        else if (Physics.SphereCast(origin, radius, forward, out RaycastHit hit,
                     probeDistance, obstructionMask, QueryTriggerInteraction.Ignore))
        {
            obstacleName = hit.collider.name;
            obstacleDistance = hit.distance;
            required = Mathf.Max(0f, muzzleDepth + wallClearance - hit.distance);
            desired = Mathf.Max(0f, muzzleDepth + wallClearance + anticipation - hit.distance);
        }

        float cap = Mathf.Max(0f, maxRetraction);
        targetRetraction = Mathf.Clamp(desired, 0f, cap);
        float speed = targetRetraction > currentRetraction ? retractSpeed : returnSpeed;
        currentRetraction = Mathf.MoveTowards(currentRetraction, targetRetraction,
            Mathf.Max(.01f, speed) * Time.deltaTime);
        currentRetraction = Mathf.Max(currentRetraction, Mathf.Min(required, cap));
        boundPivot.localPosition = restPosition + boundPivot.parent.InverseTransformVector(-forward * currentRetraction);
        status = required > cap ? "Retraction limit reached" :
            obstacleDistance >= 0f ? "Wall detected" : "No wall in probe range";
        if (usingFallback) status += " | Fallback: " + fallbackReason;
        PublishADSObstruction();
    }

    private void Fail(string reason)
    {
        status = reason;
        ResetPose();
    }

    private void ResetPose()
    {
        currentRetraction = targetRetraction = 0f;
        if (boundPivot != null) boundPivot.localPosition = restPosition;
        wasBlockingADS = false;
    }

    private void OnDisable()
    {
        ResetPose();
        hasProbe = false;
        status = "Component disabled";
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying || !hasProbe) return;
        Gizmos.color = obstacleDistance >= 0f ? Color.red : Color.green;
        Gizmos.DrawWireSphere(probeOrigin, Mathf.Max(.001f, probeRadius));
        Gizmos.DrawLine(probeOrigin, probeOrigin + probeDirection * probeDistance);
        Gizmos.DrawWireSphere(probeOrigin + probeDirection * probeDistance, Mathf.Max(.001f, probeRadius));
    }
}
