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

    public float CurrentAngle =>
        equipment != null &&
        equipment.CurrentData is WeaponData data
            ? Angle(data)
            : 0f;

    private bool IsAiming =>
        ads != null && ads.IsAiming;

    private void Awake()
    {
        equipment = GetComponent<PlayerEquipment>();
        ammo = GetComponent<WeaponAmmoAction>();

        if (ads == null)
            ads = GetComponent<WeaponADS>();
    }

    private void OnEnable()
    {
        equipment.Changed += ResetState;
        ammo.ShotRequested += Accumulate;

        ResetState();
    }

    private void OnDisable()
    {
        if (equipment != null)
            equipment.Changed -= ResetState;

        if (ammo != null)
            ammo.ShotRequested -= Accumulate;

        ResetState();
    }

    private void ResetState()
    {
        Bloom = 0f;
        lastShotTime = float.NegativeInfinity;
    }

    private void Update()
    {
        // ADS 상태에서는 누적 탄퍼짐 제거
        if (IsAiming)
        {
            Bloom = 0f;
            return;
        }

        if (equipment.CurrentData is WeaponData data &&
            data.spread != null &&
            Time.time >= lastShotTime +
                Mathf.Max(0f, data.spread.recoveryDelay))
        {
            Bloom = Mathf.MoveTowards(
                Bloom,
                0f,
                Mathf.Max(0f, data.spread.recoveryPerSecond)
                    * Time.deltaTime
            );
        }
    }

    private void Accumulate(
        WeaponData data,
        EquipmentRigReferences rig)
    {
        if (equipment.CurrentData != data ||
            data.spread == null)
            return;

        // ADS 사격 시 탄퍼짐 누적 금지
        if (IsAiming)
        {
            Bloom = 0f;
            return;
        }

        var p = data.spread;

        lastShotTime = Time.time;

        Bloom = Mathf.Clamp(
            Bloom + Mathf.Max(0f, p.bloomPerShot),
            0f,
            Mathf.Max(0f, p.maxBloom)
        );
    }

    private float Angle(WeaponData data)
    {
        // ADS 상태에서는 무조건 탄퍼짐 0
        if (IsAiming)
            return 0f;

        var p = data.spread;

        if (p == null)
            return 0f;

        return Mathf.Clamp(
            p.hipAngle + Bloom,
            0f,
            45f
        );
    }

    public Vector3 SampleDirection(
        WeaponData data,
        Vector3 forward,
        Vector3 right,
        Vector3 up)
    {
        float angle = Angle(data);

        // 탄퍼짐 없이 정확한 조준 방향 반환
        if (angle <= 0f)
            return forward.normalized;

        float radius =
            Mathf.Tan(angle * Mathf.Deg2Rad);

        Vector2 offset =
            Random.insideUnitCircle * radius;

        return (
            forward +
            right * offset.x +
            up * offset.y
        ).normalized;
    }
}