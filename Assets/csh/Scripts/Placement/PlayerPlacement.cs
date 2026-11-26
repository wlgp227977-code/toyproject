using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerPlacement : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [Header("Placement fallback")]
    [SerializeField] private bool useGroundFallback = true;
    [SerializeField, Min(.1f)] private float groundFallbackDistance = 2f;
    [Header("Runtime Debug")]
    [SerializeField] private string lastEvaluation = "Ready";
    [SerializeField] private string lastHit = "None";
    [SerializeField] private string lastBlocker = "None";
    public string LastEvaluation => lastEvaluation;
    private PlayerEquipment equipment;
    private readonly RaycastHit[] rayHits = new RaycastHit[32];
    private readonly Collider[] overlaps = new Collider[32];

    private void Awake()
    {
        equipment = GetComponent<PlayerEquipment>();
        ResolveCamera();
    }

    private void ResolveCamera()
    {
        if (playerCamera != null) return;
        playerCamera = GetComponentInChildren<Camera>(true);
        if (playerCamera == null) playerCamera = Camera.main;
    }

    private bool IsHeldCollider(Collider c)
    {
        return equipment != null && equipment.Instance != null &&
               c.transform.IsChildOf(equipment.Instance.transform);
    }

    private bool TryRay(Ray ray, float distance, int mask, out RaycastHit nearest)
    {
        nearest = default;
        int count = Physics.RaycastNonAlloc(ray, rayHits, distance, mask, QueryTriggerInteraction.Ignore);
        RaycastHit[] hits = rayHits;
        // NonAlloc results may be truncated when the buffer fills.
        if (count == rayHits.Length)
        {
            hits = Physics.RaycastAll(ray, distance, mask, QueryTriggerInteraction.Ignore);
            count = hits.Length;
        }
        float best = float.PositiveInfinity;
        for (int i = 0; i < count; i++)
        {
            var h = hits[i];
            if (h.collider == null || h.collider.transform.IsChildOf(transform) || IsHeldCollider(h.collider)) continue;
            if (h.distance >= best) continue;
            nearest = h;
            best = h.distance;
        }
        return nearest.collider != null;
    }

    public bool Evaluate(PlacementSettings settings, float yawOffset, out Pose pose, out bool valid)
    {
        pose = default;
        valid = false;
        lastHit = lastBlocker = "None";
        ResolveCamera();
        if (playerCamera == null) { lastEvaluation = "No player camera"; return false; }
        if (settings == null) { lastEvaluation = "No Placement settings"; return false; }
        if (settings.rayMask.value == 0) { lastEvaluation = "Ray Mask is Nothing"; return false; }
        float range = Mathf.Max(.1f, settings.distance);
        var ray = playerCamera.ViewportPointToRay(new Vector3(.5f,.5f,0));
        bool fallback = false;
        if (!TryRay(ray, range, settings.rayMask.value, out var hit))
        {
            if (!useGroundFallback) { lastEvaluation = "No surface in aim ray"; return false; }
            Vector3 forward = Quaternion.Euler(0, playerCamera.transform.eulerAngles.y, 0) * Vector3.forward;
            float ahead = Mathf.Min(groundFallbackDistance, range * .8f);
            Vector3 start = playerCamera.transform.position;
            // Do not project a ground preview through an intervening wall.
            if (TryRay(new Ray(start, forward), ahead, settings.rayMask.value, out var blocked))
            {
                lastHit = blocked.collider.name;
                lastEvaluation = "Ground fallback blocked by " + lastHit;
                return false;
            }
            if (!TryRay(new Ray(start + forward * ahead, Vector3.down), range,
                        settings.rayMask.value, out hit) || Vector3.Distance(start, hit.point) > range)
            {
                lastEvaluation = "No ground within placement distance";
                return false;
            }
            fallback = true;
        }
        lastHit = hit.collider.name + " (" + LayerMask.LayerToName(hit.collider.gameObject.layer) + ")";
        var rotation = Quaternion.Euler(0, playerCamera.transform.eulerAngles.y + yawOffset, 0);
        pose = new Pose(hit.point + rotation * settings.deployedLocalOffset, rotation);
        if ((settings.surfaceMask.value & (1 << hit.collider.gameObject.layer)) == 0)
        { lastEvaluation = "Surface Mask rejects " + lastHit; return true; }
        if (Vector3.Angle(hit.normal, Vector3.up) > settings.maxGroundAngle)
        { lastEvaluation = "Ground angle too steep"; return true; }
        var half = settings.boundsSize * .5f;
        if (half.x <= 0 || half.y <= 0 || half.z <= 0)
        { lastEvaluation = "Invalid Bounds Size"; return true; }
        var center = pose.position + rotation * settings.boundsCenter;
        int count = Physics.OverlapBoxNonAlloc(center, half, overlaps, rotation, settings.obstacleMask, QueryTriggerInteraction.Ignore);
        Collider[] hits = overlaps;
        if (count == overlaps.Length)
        {
            hits = Physics.OverlapBox(center, half, rotation, settings.obstacleMask, QueryTriggerInteraction.Ignore);
            count = hits.Length;
        }
        for (int i = 0; i < count; i++)
        {
            var c = hits[i];
            if (c == null || IsHeldCollider(c)) continue;
            // Keep the player's body and ground in the overlap check if their layers are configured.
            lastBlocker = c.name + " (" + LayerMask.LayerToName(c.gameObject.layer) + ")";
            lastEvaluation = "Bounds blocked by " + lastBlocker;
            return true;
        }
        valid = true;
        lastEvaluation = fallback ? "Ready (ground fallback)" : "Ready (aim ray)";
        return true;
    }
}
