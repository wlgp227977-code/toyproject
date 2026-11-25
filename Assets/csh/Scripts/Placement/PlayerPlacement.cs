using UnityEngine;

public sealed class PlayerPlacement : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    private void Awake() { if (playerCamera == null) playerCamera = Camera.main; }
    public bool Evaluate(PlacementSettings settings, float yawOffset, out Pose pose, out bool valid)
    {
        pose = default; valid = false;
        if (playerCamera == null || settings == null) return false;
        var ray = playerCamera.ViewportPointToRay(new Vector3(.5f,.5f,0));
        if (!Physics.Raycast(ray, out RaycastHit hit, settings.distance, settings.rayMask, QueryTriggerInteraction.Ignore)) return false;
        var rotation = Quaternion.Euler(0, playerCamera.transform.eulerAngles.y + yawOffset, 0);
        pose = new Pose(hit.point, rotation);
        if ((settings.surfaceMask.value & (1 << hit.collider.gameObject.layer)) == 0) return true;
        if (Vector3.Angle(hit.normal, Vector3.up) > settings.maxGroundAngle) return true;
        var half = settings.boundsSize * .5f;
        if (half.x <= 0 || half.y <= 0 || half.z <= 0) return true;
        valid = !Physics.CheckBox(pose.position + rotation * settings.boundsCenter, half, rotation, settings.obstacleMask, QueryTriggerInteraction.Ignore);
        return true;
    }
}
