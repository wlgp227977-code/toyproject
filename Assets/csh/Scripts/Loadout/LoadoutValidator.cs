using System.Collections.Generic;

public static class LoadoutValidator
{
    public static int Capacity(ItemSlot slot, int throwableCapacity = 3)
    {
        switch (slot)
        {
            case ItemSlot.Primary: case ItemSlot.Secondary: return 1;
            case ItemSlot.Throwable: return throwableCapacity;
            case ItemSlot.Turret: case ItemSlot.Consumable: return 2;
            default: return 0;
        }
    }

    public static bool TryValidateForPlayer(LoadoutSelection.Snapshot snapshot,
        PlayerInventory inventory, PlayerBarricadeInventory barricades, out string reason)
    {
        if (inventory == null || barricades == null)
        { reason = "Player inventory components missing"; return false; }
        if (snapshot.BarricadeCount > barricades.MaxCount)
        { reason = "Player barricade capacity exceeded"; return false; }
        return TryValidate(snapshot.Items, snapshot.Barricade, snapshot.BarricadeCount,
            out reason, true, inventory.ThrowableTypeCapacity);
    }

    public static bool TryValidate(IReadOnlyList<LoadoutGrant> items, BarricadeData barricade,
        int barricadeCount, out string reason, bool requirePrimary = true, int throwableCapacity = 3)
    {
        var seen = new HashSet<ItemData>();
        var counts = new Dictionary<ItemSlot, int>();
        foreach (var grant in items)
        {
            var data = grant.data;
            if (data == null || !seen.Add(data)) { reason = "Missing or duplicate item"; return false; }
            if (data.equippedPrefab == null) { reason = data.DisplayName + ": missing equipped prefab"; return false; }
            if (grant.quantity < 1 || grant.quantity > data.MaxStack) { reason = data.DisplayName + ": invalid quantity"; return false; }
            if (data is WeaponData w && (grant.loadedAmmo < -1 || grant.reserveAmmo < -1 ||
                grant.LoadedAmmo > w.magazineSize || grant.ReserveAmmo > w.maxReserveAmmo))
            { reason = data.DisplayName + ": invalid ammunition"; return false; }
            counts.TryGetValue(data.Slot, out int count);
            if (++count > Capacity(data.Slot, throwableCapacity)) { reason = data.Slot + ": capacity exceeded"; return false; }
            counts[data.Slot] = count;
        }
        if (requirePrimary && !counts.ContainsKey(ItemSlot.Primary)) { reason = "Select a primary weapon"; return false; }
        if (barricadeCount < 0 || barricadeCount > 3 || (barricadeCount > 0 && (barricade == null || barricade.equippedPrefab == null)))
        { reason = "Invalid barricade configuration"; return false; }
        reason = string.Empty;
        return true;
    }
}
