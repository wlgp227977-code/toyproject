using System;
using UnityEngine;

public sealed class WeaponAmmoAction : MonoBehaviour, IEquipmentAction
{
    [SerializeField] private MonoBehaviour shotResolver;
    private WeaponActionConstraint constraint;
    private float nextShotTime;
    private InventoryEntry reloading;
    private float reloadEnds;
    public bool IsReloading => reloading != null;
    public float ReloadRemaining => IsReloading ? Mathf.Max(0f, reloadEnds - Time.time) : 0f;
    public event Action<WeaponData, EquipmentRigReferences> ShotRequested;
    public event Action<WeaponShot> ShotResolved;
    public event Action<WeaponData, bool> ReloadStarted;
    public event Action ReloadFinished;
    public event Action ReloadCancelled;

    private void Awake()
    {
        constraint = GetComponent<WeaponActionConstraint>();
        if (!(shotResolver is IWeaponShotResolver))
            Debug.LogWarning("Assign an IWeaponShotResolver to WeaponAmmoAction. Firing is disabled until configured.", this);
    }

    public bool Supports(EquipmentData data) => data is WeaponData;

    public void Tick(PlayerEquipment equipment, EquipmentInput input)
    {
        var entry = equipment.CurrentWeapon;
        if (entry == null) { Cancel(); return; }
        var data = entry.Weapon;
        if (reloading != null)
        {
            if (reloading != entry) { Cancel(); return; }
            if (Time.time >= reloadEnds)
            {
                reloading = null;
                if (entry.CompleteReload()) ReloadFinished?.Invoke();
                else ReloadCancelled?.Invoke();
            }
            return;
        }
        if (input.reload && entry.CanReload)
        {
            reloading = entry;
            reloadEnds = Time.time + Mathf.Max(0f, data.reloadTime);
            ReloadStarted?.Invoke(data, entry.CurrentAmmo == 0);
            return;
        }
        bool wantsFire = data.isAutomatic ? input.held : input.pressed;
        if (!wantsFire || Time.time < nextShotTime || entry.CurrentAmmo <= 0) return;
        if (constraint != null && constraint.isActiveAndEnabled && !constraint.CanFire()) return;
        if (shotResolver == null || !shotResolver.isActiveAndEnabled ||
            !(shotResolver is IWeaponShotResolver resolver)) return;
        var rig = equipment.Rig;
        if (!resolver.TryResolve(data, rig, out WeaponShot shot)) return;
        if (!entry.TryConsumeAmmo()) return;
        nextShotTime = Time.time + data.FireInterval;
        ShotResolved?.Invoke(shot);
        // Keep the existing animation/audio event contract; do not attach a second damage system to it.
        ShotRequested?.Invoke(data, rig);
    }

    public void Cancel()
    {
        if (reloading == null) return;
        reloading = null;
        ReloadCancelled?.Invoke();
    }

    private void OnDisable() => Cancel();
}
