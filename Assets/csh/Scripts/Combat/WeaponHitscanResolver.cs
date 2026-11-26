using UnityEngine;

public sealed class WeaponHitscanResolver : MonoBehaviour, IWeaponShotResolver
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private LayerMask hitMask = ~0;
    [SerializeField] private bool allowCameraFallback = true;
    [Header("First Person")]
    [SerializeField] private Transform gameplayAim;
    [SerializeField] private WeaponSpread spread;
    [SerializeField, Min(0)] private float originClearance = .015f;

    private void Awake()
    {
        if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>(true);
        if (playerCamera == null) playerCamera = Camera.main;
        if (spread == null) spread = GetComponent<WeaponSpread>();
    }

    public bool TryResolve(WeaponData data, EquipmentRigReferences rig, out WeaponShot shot)
    {
        shot = default;
        if (data == null || data.range <= 0f || (gameplayAim == null && playerCamera == null)) return false;
        Transform muzzle = rig != null ? rig.muzzle : null;
        if (muzzle == null && !allowCameraFallback) return false;
        // In the new hierarchy the aim and logical muzzle never depend on visual recoil.
        Transform basis = gameplayAim != null ? gameplayAim : playerCamera.transform;
        Ray aim = gameplayAim != null ? new Ray(basis.position, basis.forward) : playerCamera.ViewportPointToRay(new Vector3(.5f, .5f, 0));
        Vector3 direction = spread != null && spread.isActiveAndEnabled ? spread.SampleDirection(data, aim.direction, basis.right, basis.up) : aim.direction;
        aim = new Ray(aim.origin, direction);
        Vector3 aimPoint = aim.GetPoint(data.range);
        if (Physics.Raycast(aim, out RaycastHit aimHit, data.range, hitMask, QueryTriggerInteraction.Ignore)) aimPoint = aimHit.point;
        Vector3 origin = gameplayAim != null
            ? basis.TransformPoint(data.aimProfile != null ? data.aimProfile.logicalMuzzleOffset : Vector3.zero)
            : muzzle != null ? muzzle.position : aim.origin;
        Vector3 offset = origin - aim.origin;
        // Reject a logical muzzle embedded in or moved beyond a solid surface.
        if (originClearance > 0 && Physics.CheckSphere(origin, originClearance, hitMask, QueryTriggerInteraction.Ignore)) return false;
        if (offset.sqrMagnitude > .000001f && Physics.Raycast(aim.origin, offset.normalized, offset.magnitude, hitMask, QueryTriggerInteraction.Ignore)) return false;
        Vector3 delta = aimPoint - origin;
        if (delta.sqrMagnitude < .000001f || Vector3.Dot(delta, aim.direction) <= 0) return false;
        float distance = Mathf.Min(data.range, delta.magnitude + .01f);
        bool hit = Physics.Raycast(origin, delta.normalized, out RaycastHit impact, distance, hitMask, QueryTriggerInteraction.Ignore);
        Vector3 end = hit ? impact.point : origin + delta.normalized * Mathf.Min(data.range, delta.magnitude);
        // Origin is presentation-only for the existing tracer; Hit is the authoritative result.
        Vector3 tracerOrigin = muzzle != null ? muzzle.position : origin;
        shot = new WeaponShot(tracerOrigin, end, hit, impact, Mathf.Max(0, data.damage));
        return true;
    }
}
