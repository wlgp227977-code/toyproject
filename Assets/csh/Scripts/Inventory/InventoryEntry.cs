using System;
using UnityEngine;

public sealed class InventoryEntry : IEquipmentStock
{
    private readonly Action<InventoryEntry> changed;
    public ItemData Data { get; }
    public EquipmentData Equipment => Data;
    public int Count { get; private set; }
    public int Quantity => Count;
    public bool HasStock => Count > 0;
    public WeaponData Weapon => Data as WeaponData;
    public bool IsWeapon => Weapon != null;
    public int CurrentAmmo { get; private set; }
    public int ReserveAmmo { get; private set; }

    internal InventoryEntry(ItemData data, int count, int loaded, int reserve, Action<InventoryEntry> onChanged)
    {
        Data = data; Count = count; changed = onChanged;
        if (Weapon != null)
        {
            CurrentAmmo = Mathf.Clamp(loaded, 0, Mathf.Max(1, Weapon.magazineSize));
            ReserveAmmo = Mathf.Clamp(reserve, 0, Mathf.Max(0, Weapon.maxReserveAmmo));
        }
    }

    internal void Add(int amount) { Count += amount; changed?.Invoke(this); }
    public bool TryConsume(int amount = 1)
    {
        if (IsWeapon || amount <= 0 || Count < amount) return false;
        Count -= amount; changed?.Invoke(this); return true;
    }
    public bool TryConsumeAmmo()
    {
        if (!IsWeapon || Count <= 0 || CurrentAmmo <= 0) return false;
        CurrentAmmo--; changed?.Invoke(this); return true;
    }
    public bool CanReload => IsWeapon && Count > 0 && CurrentAmmo < Mathf.Max(1, Weapon.magazineSize) && ReserveAmmo > 0;
    public bool CompleteReload()
    {
        if (!CanReload) return false;
        int amount = Mathf.Min(Mathf.Max(1, Weapon.magazineSize) - CurrentAmmo, ReserveAmmo);
        CurrentAmmo += amount; ReserveAmmo -= amount; changed?.Invoke(this); return true;
    }
    public int AddReserve(int amount)
    {
        if (!IsWeapon || Count <= 0 || amount <= 0) return 0;
        int added = Mathf.Clamp(amount, 0, Mathf.Max(0, Weapon.maxReserveAmmo - ReserveAmmo));
        if (added > 0) { ReserveAmmo += added; changed?.Invoke(this); }
        return added;
    }
}
