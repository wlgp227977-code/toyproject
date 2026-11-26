using UnityEngine;

[DisallowMultipleComponent, DefaultExecutionOrder(-9)]
[RequireComponent(typeof(PlayerMotionState), typeof(PlayerEquipment))]
public sealed class WeaponBob : MonoBehaviour
{
    [SerializeField] private Transform bobPivot;
    [SerializeField] private WeaponADS ads;
    private PlayerMotionState state;
    private PlayerEquipment equipment;
    private MotionPivot pose;
    private float phase, weight;
    private void Awake()
    {
        state = GetComponent<PlayerMotionState>(); equipment = GetComponent<PlayerEquipment>();
        if (ads == null) ads = GetComponent<WeaponADS>(); pose = new MotionPivot(bobPivot);
        if (bobPivot == null) { Debug.LogWarning("Assign BobPivot", this); enabled = false; }
    }
    private void OnEnable() { if (equipment != null) equipment.Changed += ResetPose; }
    private void OnDisable() { if (equipment != null) equipment.Changed -= ResetPose; ResetPose(); }
    private void ResetPose() { phase = weight = 0; pose?.Reset(); }
    private void LateUpdate()
    {
        if (Time.deltaTime <= 0) return;
        if (!(equipment.CurrentData is WeaponData data) || data.motionProfile == null) { ResetPose(); return; }
        var p = data.motionProfile;
        phase = MotionPivot.Advance(phase, p.bobFrequency * state.SpeedRatio);
        float scale = (state.Sprinting ? p.sprintBobMultiplier : 1) * (state.Crouching ? p.crouchBobMultiplier : 1);
        scale *= Mathf.Lerp(1, p.adsBobMultiplier, ads != null ? ads.Blend : 0);
        weight = Mathf.Lerp(weight, state.MoveWeight * scale, MotionPivot.Factor(p.bobSmooth));
        float x = Mathf.Sin(phase), y = Mathf.Cos(phase * 2);
        pose.Apply(new Vector3(x * .7f, y, x * .25f) * (p.bobAmplitude * weight),
            new Vector3(y, x * .35f, -x) * (p.bobRotation * weight));
    }
}
