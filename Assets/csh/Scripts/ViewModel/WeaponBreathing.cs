using UnityEngine;

[DisallowMultipleComponent, DefaultExecutionOrder(-8)]
[RequireComponent(typeof(PlayerMotionState), typeof(PlayerEquipment))]
public sealed class WeaponBreathing : MonoBehaviour
{
    [SerializeField] private Transform breathingPivot;
    [SerializeField] private WeaponADS ads;
    private PlayerMotionState state;
    private PlayerEquipment equipment;
    private MotionPivot pose;
    private float phase, weight;
    private void Awake()
    {
        state = GetComponent<PlayerMotionState>(); equipment = GetComponent<PlayerEquipment>();
        if (ads == null) ads = GetComponent<WeaponADS>(); pose = new MotionPivot(breathingPivot);
        if (breathingPivot == null) { Debug.LogWarning("Assign BreathingPivot", this); enabled = false; }
    }
    private void OnEnable() { if (equipment != null) equipment.Changed += ResetPose; }
    private void OnDisable() { if (equipment != null) equipment.Changed -= ResetPose; ResetPose(); }
    private void ResetPose() { phase = weight = 0; pose?.Reset(); }
    private void LateUpdate()
    {
        if (Time.deltaTime <= 0) return;
        if (!(equipment.CurrentData is WeaponData data) || data.motionProfile == null) { ResetPose(); return; }
        var p = data.motionProfile;
        phase = MotionPivot.Advance(phase, p.breathingFrequency);
        float scale = (1 - .8f * state.MoveWeight) * Mathf.Lerp(1, p.adsBreathingMultiplier, ads != null ? ads.Blend : 0);
        weight = Mathf.Lerp(weight, scale, MotionPivot.Factor(5));
        float s = Mathf.Sin(phase), c = Mathf.Cos(phase);
        pose.Apply(new Vector3(c * .3f, s, s * .2f) * (p.breathingAmplitude * weight), new Vector3(s, c * .2f, 0) * (p.breathingRotation * weight));
    }
}
