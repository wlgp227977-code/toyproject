using UnityEngine;

[DisallowMultipleComponent]
[DefaultExecutionOrder(-40)]
[RequireComponent(typeof(PlayerEquipment), typeof(WeaponAmmoAction))]
public sealed class WeaponVisualRecoil : MonoBehaviour
{
    [SerializeField] private Transform visualRecoilPivot;
    [SerializeField] private Transform cameraVisualPivot;
    [SerializeField] private WeaponADS ads;
    private PlayerEquipment equipment;
    private WeaponAmmoAction ammo;
    private Vector3 restPosition;
    private Quaternion restRotation, restCamera;
    private bool initialized;
    private readonly DampedVectorSpring position = new DampedVectorSpring();
    private readonly DampedVectorSpring rotation = new DampedVectorSpring();
    private readonly DampedVectorSpring camera = new DampedVectorSpring();
    public Vector3 PositionOffset => position.Value;
    public Vector3 RotationOffset => rotation.Value;
    private void Awake()
    {
        equipment = GetComponent<PlayerEquipment>(); ammo = GetComponent<WeaponAmmoAction>();
        if (ads == null) ads = GetComponent<WeaponADS>();
        if (visualRecoilPivot == null) { Debug.LogWarning("Assign VisualRecoilPivot", this); enabled = false; return; }
        restPosition = visualRecoilPivot.localPosition; restRotation = visualRecoilPivot.localRotation;
        if (cameraVisualPivot != null) restCamera = cameraVisualPivot.localRotation;
        initialized = true;
    }
    private void OnEnable() { equipment.Changed += ResetState; ammo.ShotRequested += Kick; ResetState(); }
    private void OnDisable() { if (equipment != null) equipment.Changed -= ResetState; if (ammo != null) ammo.ShotRequested -= Kick; ResetState(); }
    private void Kick(WeaponData data, EquipmentRigReferences rig)
    {
        if (equipment.CurrentData != data || data.visualRecoil == null) return;
        var p = data.visualRecoil;
        float scale = ads != null && ads.IsAiming ? p.adsMultiplier : 1;
        position.Impulse(p.positionImpulse * scale);
        rotation.Impulse(p.rotationImpulse * scale);
        camera.Impulse(p.cameraRotationImpulse * scale);
    }
    private void LateUpdate()
    {
        if (!(equipment.CurrentData is WeaponData data) || data.visualRecoil == null || Time.deltaTime <= 0f) return;
        var p = data.visualRecoil;
        position.Step(Time.deltaTime, p.stiffness, p.damping, p.maxPosition);
        rotation.Step(Time.deltaTime, p.stiffness, p.damping, p.maxRotation);
        camera.Step(Time.deltaTime, p.stiffness, p.damping, p.maxCameraRotation);
        Apply();
    }
    private void Apply()
    {
        if (!initialized) return;
        if (visualRecoilPivot != null)
        {
            visualRecoilPivot.localPosition = restPosition + position.Value;
            visualRecoilPivot.localRotation = restRotation * Quaternion.Euler(rotation.Value);
        }
        if (cameraVisualPivot != null) cameraVisualPivot.localRotation = restCamera * Quaternion.Euler(camera.Value);
    }
    private void ResetState() { position.Reset(); rotation.Reset(); camera.Reset(); Apply(); }
}
