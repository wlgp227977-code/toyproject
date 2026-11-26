using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerEquipment), typeof(PlayerMotionState))]
public sealed class WeaponActionConstraint : MonoBehaviour
{
    [SerializeField] private Transform gameplayAim;
    [SerializeField] private LayerMask obstructionMask;
    [SerializeField] private bool blockFireWhileSprinting = true;
    [SerializeField] private bool blockADSWhileSprinting = true;
    [SerializeField, Range(0,1)] private float readyPoseThreshold = .15f;
    [SerializeField] private bool blockFireAtWall = true;
    [SerializeField, Min(.001f)] private float muzzleRadius = .035f;
    [SerializeField, Min(0)] private float maxFireRetraction = .15f;
    [SerializeField] private string lastFireStatus = "Ready";
    private PlayerMotionState state;
    private PlayerEquipment equipment;
    private WeaponSprintPose sprintPose;
    private WeaponWallRetract wallRetract;
    private PlayerHealth health;
    private EquipmentRaisePose raisePose;
    public bool CanAim => (health == null || !health.IsDead) &&
        (!blockADSWhileSprinting || !SprintBlocked) &&
        (wallRetract == null || !wallRetract.BlocksADS) &&
        (raisePose == null || !raisePose.IsRaising);
    private bool SprintBlocked => state.Sprinting || (sprintPose != null && sprintPose.isActiveAndEnabled && sprintPose.Blend > readyPoseThreshold);
    private void Awake()
    {
        state = GetComponent<PlayerMotionState>(); equipment = GetComponent<PlayerEquipment>();
        sprintPose = GetComponent<WeaponSprintPose>(); wallRetract = GetComponent<WeaponWallRetract>(); health = GetComponent<PlayerHealth>();
        raisePose = GetComponent<EquipmentRaisePose>();
        if (blockFireAtWall && (gameplayAim == null || obstructionMask.value == 0))
            Debug.LogWarning("WeaponActionConstraint: assign MainCamera and solid Obstruction Mask for muzzle blocking.", this);
    }
    public bool CanFire()
    {
        if (health != null && health.IsDead) return Deny("Dead");
        if (raisePose != null && raisePose.BlocksActions) return Deny("Equipping");
        if (blockFireWhileSprinting && SprintBlocked) return Deny("Sprint / raise weapon");
        if (blockFireAtWall)
        {
            if (wallRetract != null && wallRetract.isActiveAndEnabled && wallRetract.Retraction > maxFireRetraction)
                return Deny("Weapon retracted");
            Transform muzzle = equipment.Rig != null ? equipment.Rig.muzzle : null;
            if (gameplayAim != null && muzzle != null && obstructionMask.value != 0)
            {
                Vector3 end = muzzle.position, start = gameplayAim.position, delta = end - start;
                if (Physics.CheckSphere(end, muzzleRadius, obstructionMask, QueryTriggerInteraction.Ignore) ||
                    Physics.CheckSphere(start, muzzleRadius, obstructionMask, QueryTriggerInteraction.Ignore) ||
                    (delta.sqrMagnitude > .000001f && Physics.SphereCast(start, muzzleRadius, delta.normalized,
                         out _, delta.magnitude, obstructionMask, QueryTriggerInteraction.Ignore))) return Deny("Muzzle path blocked");
            }
        }
        lastFireStatus = "Ready"; return true;
    }
    private bool Deny(string reason) { lastFireStatus = reason; return false; }
}
