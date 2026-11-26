using UnityEngine;

[DisallowMultipleComponent, DefaultExecutionOrder(20)]
[RequireComponent(typeof(PlayerMotionState), typeof(PlayerEquipment))]
public sealed class WeaponSprintPose : MonoBehaviour
{
    [SerializeField] private Transform sprintPosePivot;
    private PlayerMotionState state;
    private PlayerEquipment equipment;
    private MotionPivot pose;
    public float Blend { get; private set; }
    private void Awake()
    {
        state = GetComponent<PlayerMotionState>(); equipment = GetComponent<PlayerEquipment>(); pose = new MotionPivot(sprintPosePivot);
        if (sprintPosePivot == null) { Debug.LogWarning("Assign SprintPosePivot", this); enabled = false; }
    }
    private void OnEnable() { if (equipment != null) equipment.Changed += ResetPose; }
    private void OnDisable() { if (equipment != null) equipment.Changed -= ResetPose; ResetPose(); }
    private void ResetPose() { Blend = 0; pose?.Reset(); }
    private void Update()
    {
        if (!(equipment.CurrentData is WeaponData data) || data.motionProfile == null) { ResetPose(); return; }
        Blend = Mathf.MoveTowards(Blend, state.Sprinting ? 1 : 0, Mathf.Max(.01f, data.motionProfile.sprintTransitionSpeed) * Time.deltaTime);
    }
    private void LateUpdate()
    {
        if (!(equipment.CurrentData is WeaponData data) || data.motionProfile == null) return;
        var p = data.motionProfile;
        float t = Blend * Blend * (3f - 2f * Blend);
        pose.Apply(p.sprintPosition * t, p.sprintRotation * t);
    }
}
