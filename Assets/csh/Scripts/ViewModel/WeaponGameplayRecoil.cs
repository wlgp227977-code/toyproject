using UnityEngine;

[DisallowMultipleComponent]
[DefaultExecutionOrder(-60)]
[RequireComponent(typeof(PlayerEquipment), typeof(WeaponAmmoAction))]
public sealed class WeaponGameplayRecoil : MonoBehaviour
{
    [SerializeField] private Transform gameplayRecoilPivot;
    [SerializeField] private WeaponADS ads;
    private PlayerEquipment equipment;
    private WeaponAmmoAction ammo;
    private Quaternion rest;
    private float lastShot;
    public Vector2 Offset { get; private set; } // x = upward pitch, y = yaw

    private void Awake()
    {
        equipment = GetComponent<PlayerEquipment>();
        ammo = GetComponent<WeaponAmmoAction>();
        if (ads == null) ads = GetComponent<WeaponADS>();
        if (gameplayRecoilPivot != null) rest = gameplayRecoilPivot.localRotation;
        else { Debug.LogWarning("Assign GameplayRecoilPivot", this); enabled = false; }
    }
    private void OnEnable()
    {
        equipment.Changed += ResetState;
        ammo.ShotRequested += Kick;
        ResetState();
    }
    private void OnDisable()
    {
        if (equipment != null) equipment.Changed -= ResetState;
        if (ammo != null) ammo.ShotRequested -= Kick;
        ResetState();
    }
    private void Kick(WeaponData data, EquipmentRigReferences rig)
    {
        if (equipment.CurrentData != data || data.gameplayRecoil == null) return;
        var p = data.gameplayRecoil;
        float scale = ads != null && ads.IsAiming ? p.adsMultiplier : 1f;
        Offset = new Vector2(
            Mathf.Clamp(Offset.x + p.pitchPerShot * scale, 0, Mathf.Max(0, p.maxPitch)),
            Mathf.Clamp(Offset.y + Random.Range(-p.yawPerShot, p.yawPerShot) * scale,
                -Mathf.Max(0, p.maxYaw), Mathf.Max(0, p.maxYaw)));
        lastShot = Time.time;
        Apply(); // next shot uses the new aim direction
    }
    private void Update()
    {
        if (!(equipment.CurrentData is WeaponData data) || data.gameplayRecoil == null) return;
        var p = data.gameplayRecoil;
        if (Time.time >= lastShot + p.recoveryDelay)
        {
            Offset = Vector2.MoveTowards(Offset, Vector2.zero,
                Mathf.Max(0, p.recoveryDegreesPerSecond) * Time.deltaTime);
            Apply();
        }
    }
    private void Apply()
    {
        if (gameplayRecoilPivot != null)
            gameplayRecoilPivot.localRotation = rest * Quaternion.Euler(-Offset.x, Offset.y, 0);
    }
    private void ResetState() { Offset = Vector2.zero; lastShot = float.NegativeInfinity; Apply(); }
}
