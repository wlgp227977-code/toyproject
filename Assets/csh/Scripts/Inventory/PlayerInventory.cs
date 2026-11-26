using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class PlayerInventory : MonoBehaviour
{
    [Serializable] private struct StartingItem
    {
        public ItemData data;
        [Min(0)] public int quantity;
        [Min(0)] public int loadedAmmo;
        [Min(0)] public int reserveAmmo;
    }
    [SerializeField, Range(2, 3)] private int throwableTypeCapacity = 3;
    [SerializeField] private StartingItem[] startingItems = Array.Empty<StartingItem>();
    private readonly List<InventoryEntry> items = new List<InventoryEntry>(8);
    public int ThrowableTypeCapacity => Mathf.Clamp(throwableTypeCapacity, 2, 3);
    public IReadOnlyList<InventoryEntry> Items => items.AsReadOnly();
    public event Action OnInventoryChanged;
    private void Awake()
    {
        var loadout = LoadoutSelection.Committed;
        if (loadout != null)
        {
            if (LoadoutValidator.TryValidateForPlayer(loadout, this, GetComponent<PlayerBarricadeInventory>(), out string reason))
            {
                foreach (var grant in loadout.Items)
                    if (AddItem(grant.data, grant.quantity, grant.LoadedAmmo, grant.ReserveAmmo) == null)
                        Debug.LogError("Loadout grant failed: " + grant.data.DisplayName, this);
                return;
            }
            Debug.LogError("Committed loadout invalid for this player: " + reason + ". Using Starting Items.", this);
        }
        foreach (var item in startingItems)
        {
            bool success = item.quantity == 0
                ? TryRegisterEmpty(item.data)
                : AddItem(item.data, item.quantity, item.loadedAmmo, item.reserveAmmo) != null;
            if (!success)
                Debug.LogWarning("Invalid starting item / capacity exceeded", this);
        }
    }
    private int Capacity(ItemSlot slot)
    {
        switch (slot)
        {
            case ItemSlot.Primary: case ItemSlot.Secondary: return 1;
            case ItemSlot.Throwable: return Mathf.Clamp(throwableTypeCapacity, 2, 3);
            case ItemSlot.Turret: case ItemSlot.Consumable: return 2;
            default: return 0;
        }
    }
    public InventoryEntry GetEntry(ItemData data) => items.Find(x => x.Data == data);
    public InventoryEntry GetSlotEntry(ItemSlot slot, int index = 0)
    {
        if (index < 0) return null;
        foreach (var item in items)
            if (item.Data.Slot == slot && index-- == 0) return item;
        return null;
    }
    public int GetSlotCount(ItemSlot slot)
    {
        int count = 0;
        foreach (var item in items) if (item.Data.Slot == slot) count++;
        return count;
    }
    // Registered entries include depleted items; available entries do not.
    public int GetAvailableSlotCount(ItemSlot slot)
    {
        int count = 0;
        foreach (var item in items)
            if (item.Data.Slot == slot && item.HasStock) count++;
        return count;
    }
    public InventoryEntry GetAvailableSlotEntry(ItemSlot slot, int index = 0)
    {
        if (index < 0) return null;
        foreach (var item in items)
            if (item.Data.Slot == slot && item.HasStock && index-- == 0)
                return item;
        return null;
    }
    // Optional: reserve a slot for a known non-weapon item without granting stock.
    public bool TryRegisterEmpty(ItemData data)
    {
        if (data == null || data is WeaponData) return false;
        if (GetEntry(data) != null) return true;
        if (GetSlotCount(data.Slot) >= Capacity(data.Slot)) return false;
        items.Add(new InventoryEntry(data, 0, 0, 0, EntryChanged));
        OnInventoryChanged?.Invoke();
        return true;
    }
    // Explicit removal only. Consumption never unregisters a slot.
    public bool TryRemoveEmptyEntry(ItemData data)
    {
        var entry = GetEntry(data);
        if (entry == null || entry.HasStock) return false;
        items.Remove(entry);
        OnInventoryChanged?.Invoke();
        return true;
    }
    public bool CanAddItem(ItemData data, int quantity = 1)
    {
        if (data == null || quantity <= 0 || quantity > data.MaxStack) return false;
        var existing = GetEntry(data);
        return existing != null ? quantity <= data.MaxStack - existing.Count : GetSlotCount(data.Slot) < Capacity(data.Slot);
    }
    public InventoryEntry AddItem(ItemData data, int quantity = 1, int loadedAmmo = 0, int reserveAmmo = 0)
    {
        if (!CanAddItem(data, quantity)) return null;
        var entry = GetEntry(data);
        if (entry != null) entry.Add(quantity);
        else
        {
            entry = new InventoryEntry(data, quantity, loadedAmmo, reserveAmmo, EntryChanged);
            items.Add(entry); OnInventoryChanged?.Invoke();
        }
        return entry;
    }
    private void EntryChanged(InventoryEntry entry)
    {
        // Keep registered entries at zero for UI and subsequent refills.
        if (items.Contains(entry)) OnInventoryChanged?.Invoke();
    }
    public bool Contains(InventoryEntry entry) => items.Contains(entry);
    public int GetItemCount(ItemData data) => GetEntry(data)?.Count ?? 0;
}
