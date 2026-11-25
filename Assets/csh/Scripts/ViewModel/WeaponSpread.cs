using UnityEngine;

[DisallowMultipleComponent]
[DefaultExecutionOrder(-50)]
[RequireComponent(typeof(PlayerEquipment), typeof(WeaponAmmoAction))]
public sealed class WeaponSpread : MonoBehaviour
{
    [SerializeField] private WeaponADS ads;
    private PlayerEquipment equipment;
    private WeaponAmmoAction ammo;
    private float lastShotTime = float.NegativeInfinity;
    public float Bloom { get; private set; }
    public float CurrentAngle => equipment != null && equipment.CurrentData is WeaponData data ? Angle(data) : 0f;
    private void Awake()
    {
        equipment = GetComponent<PlayerEquipment>();
        ammo = GetComponent<WeaponAmmoAction>();
        if (ads == null) ads = GetComponent<WeaponADS>();
    }
    private void OnEnable() { equipment.Changed += ResetState; ammo.ShotRequested += Accumulate; ResetState(); }
    private void OnDisable() { if (equipment != null) equipment.Changed -= ResetState; if (ammo != null) ammo.ShotRequested -= Accumulate; ResetState(); }
    private void ResetState() { Bloom = 0; lastShotTime = float.NegativeInfinity; }
    private void Update()
    {
        if (equipment.CurrentData is WeaponData data && data.spread != null &&
            Time.time >= lastShotTime + Mathf.Max(0f, data.spread.recoveryDelay))
            Bloom = Mathf.MoveTowards(Bloom, 0, Mathf.Max(0, data.spread.recoveryPerSecond) * Time.deltaTime);
    }
    private void Accumulate(WeaponData data, EquipmentRigReferences rig)
    {
        if (equipment.CurrentData != data || data.spread == null) return;
        var p = data.spread;
        lastShotTime = Time.time;
        float scale = ads != null && ads.IsAiming ? p.adsBloomMultiplier : 1;
        Bloom = Mathf.Clamp(Bloom + Mathf.Max(0, p.bloomPerShot) * scale, 0, Mathf.Max(0, p.maxBloom));
    }
    private float Angle(WeaponData data)
    {
        var p = data.spread;
        if (p == null) return 0;
        return Mathf.Clamp((ads != null && ads.IsAiming ? p.adsAngle : p.hipAngle) + Bloom, 0, 45);
    }
    public Vector3 SampleDirection(WeaponData data, Vector3 forward, Vector3 right, Vector3 up)
    {
        float radius = Mathf.Tan(Angle(data) * Mathf.Deg2Rad);
        Vector2 offset = Random.insideUnitCircle * radius;
        return (forward + right * offset.x + up * offset.y).normalized;
    }
}
