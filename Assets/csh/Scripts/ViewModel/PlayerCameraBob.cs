using UnityEngine;

[DisallowMultipleComponent, DefaultExecutionOrder(-30)]
[RequireComponent(typeof(PlayerMotionState))]
public sealed class PlayerCameraBob : MonoBehaviour
{
    [SerializeField] private Transform cameraBobPivot;
    [SerializeField] private WeaponADS ads;
    [SerializeField, Min(0)] private float frequency = 7f; // radians/s per walk-speed ratio
    [SerializeField] private Vector3 positionAmplitude = new Vector3(.008f, .012f, .003f);
    [SerializeField] private Vector3 rotationAmplitude = new Vector3(.35f, .2f, .55f);
    [SerializeField, Min(0)] private float idleBreathingAmplitude = .0015f;
    [SerializeField, Min(0)] private float idleBreathingFrequency = 1f;
    [SerializeField, Min(0)] private float sprintMultiplier = 1.6f;
    [SerializeField, Range(0,1)] private float crouchMultiplier = .55f;
    [SerializeField, Range(0,1)] private float adsMultiplier = .25f;
    [SerializeField, Min(.01f)] private float smooth = 10f;
    private PlayerMotionState state;
    private MotionPivot pose;
    private float phase, weight, idlePhase, idleWeight;
    private void Awake()
    {
        state = GetComponent<PlayerMotionState>(); if (ads == null) ads = GetComponent<WeaponADS>();
        pose = new MotionPivot(cameraBobPivot);
        if (cameraBobPivot == null) { Debug.LogWarning("Assign CameraBobPivot", this); enabled = false; }
    }
    private void LateUpdate()
    {
        if (Time.deltaTime <= 0) return;
        phase = MotionPivot.Advance(phase, frequency * state.SpeedRatio);
        float scale = (state.Sprinting ? sprintMultiplier : 1f) * (state.Crouching ? crouchMultiplier : 1f);
        scale *= Mathf.Lerp(1, adsMultiplier, ads != null ? ads.Blend : 0);
        weight = Mathf.Lerp(weight, state.MoveWeight * scale, MotionPivot.Factor(smooth));
        Vector3 wave = new Vector3(Mathf.Sin(phase), Mathf.Cos(phase * 2), Mathf.Sin(phase * 2));
        Vector3 tilt = new Vector3(wave.y, wave.x, -wave.x);
        idlePhase = MotionPivot.Advance(idlePhase, idleBreathingFrequency);
        float idleTarget = state.InputEnabled ? (1f - state.MoveWeight) * Mathf.Lerp(1, adsMultiplier, ads != null ? ads.Blend : 0) : 0;
        idleWeight = Mathf.Lerp(idleWeight, idleTarget, MotionPivot.Factor(smooth));
        Vector3 breathing = Vector3.up * (Mathf.Sin(idlePhase) * idleBreathingAmplitude * idleWeight);
        pose.Apply(Vector3.Scale(positionAmplitude, wave) * weight + breathing, Vector3.Scale(rotationAmplitude, tilt) * weight);
    }
    private void OnDisable() { phase = weight = idlePhase = idleWeight = 0; pose?.Reset(); }
}
