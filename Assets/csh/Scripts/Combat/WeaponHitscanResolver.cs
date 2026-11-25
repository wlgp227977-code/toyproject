using UnityEngine;

public sealed class WeaponHitscanResolver : MonoBehaviour, IWeaponShotResolver
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private LayerMask hitMask = ~0;
    [SerializeField] private bool allowCameraFallback = true;

    private void Awake()
    {
        if (playerCamera == null) playerCamera = Camera.main;
    }

    public bool TryResolve(WeaponData data, EquipmentRigReferences rig,
        out WeaponShot shot)
    {
        shot = default;
        if (data == null || playerCamera == null || data.range <= 0f)
            return false;

        Transform muzzle = rig != null ? rig.muzzle : null;
        if (muzzle == null && !allowCameraFallback) return false;

        Ray aim = playerCamera.ViewportPointToRay(new Vector3(.5f, .5f, 0));
        Vector3 aimPoint = aim.GetPoint(data.range);
        if (Physics.Raycast(aim, out RaycastHit aimHit, data.range,
            hitMask, QueryTriggerInteraction.Ignore))
            aimPoint = aimHit.point;

        Vector3 origin = muzzle != null ? muzzle.position : aim.origin;
        Vector3 delta = aimPoint - origin;
        // Prevent backward shots when the crosshair's obstruction is behind the muzzle.
        if (delta.sqrMagnitude < .000001f || Vector3.Dot(delta, aim.direction) <= 0f)
            return false;

        Vector3 direction = delta.normalized;
        float distance = Mathf.Min(data.range, delta.magnitude + .01f);
        bool hit = Physics.Raycast(origin, direction, out RaycastHit impact,
            distance, hitMask, QueryTriggerInteraction.Ignore);
        Vector3 end = hit ? impact.point : origin + direction * Mathf.Min(data.range, delta.magnitude);
        shot = new WeaponShot(origin, end, hit, impact, Mathf.Max(0f, data.damage));
        return true;
    }
}
