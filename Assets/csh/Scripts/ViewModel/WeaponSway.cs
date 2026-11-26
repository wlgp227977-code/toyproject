using UnityEngine;

[DisallowMultipleComponent, DefaultExecutionOrder(-10)]
[RequireComponent(typeof(PlayerMotionState), typeof(PlayerEquipment))]
public sealed class WeaponSway : MonoBehaviour
{
    [SerializeField] private Transform swayPivot;
    [SerializeField] private WeaponADS ads;
    [SerializeField, Min(.01f)] private float maxMouseDelta = 3f;
    private PlayerMotionState state;
    private PlayerEquipment equipment;
    private MotionPivot pose;
    private Vector3 position, rotation;
    private void Awake()
    {
        state = GetComponent<PlayerMotionState>(); equipment = GetComponent<PlayerEquipment>();
        if (ads == null) ads = GetComponent<WeaponADS>(); pose = new MotionPivot(swayPivot);
        if (swayPivot == null) { Debug.LogWarning("Assign SwayPivot", this); enabled = false; }
    }
    private void OnEnable() { if (equipment != null) equipment.Changed += ResetPose; }
    private void OnDisable() { if (equipment != null) equipment.Changed -= ResetPose; ResetPose(); }
    private void ResetPose() { position = rotation = Vector3.zero; pose?.Reset(); }
    private void LateUpdate()
    {
        if (Time.deltaTime <= 0) return;
        if (!(equipment.CurrentData is WeaponData data) || data.motionProfile == null) { ResetPose(); return; }
        var p = data.motionProfile;
        // Normalize mouse displacement to a reference 60 Hz frame (bounded on hitches).
        Vector2 mouse = Vector2.ClampMagnitude(state.MouseDelta / Mathf.Max(.25f, Time.deltaTime * 60f), maxMouseDelta);
        float scale = Mathf.Lerp(1, p.adsSwayMultiplier, ads != null ? ads.Blend : 0);
        Vector3 targetPosition = new Vector3(-mouse.x, -mouse.y, 0) * p.swayAmount * scale;
        Vector3 targetRotation = new Vector3(mouse.y, -mouse.x, mouse.x * .5f) * p.swayRotation * scale;
        float t = MotionPivot.Factor(p.swaySmooth);
        position = Vector3.Lerp(position, targetPosition, t); rotation = Vector3.Lerp(rotation, targetRotation, t);
        pose.Apply(position, rotation);
    }
}
