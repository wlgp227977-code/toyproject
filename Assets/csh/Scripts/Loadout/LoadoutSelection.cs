using System.Collections.Generic;
using UnityEngine;

// Draft belongs to the lobby. Only a validated immutable snapshot crosses scenes.
public sealed class LoadoutSelection
{
    public sealed class Snapshot
    {
        public IReadOnlyList<LoadoutGrant> Items { get; }
        public BarricadeData Barricade { get; }
        public int BarricadeCount { get; }
        internal Snapshot(List<LoadoutGrant> items, BarricadeData barricade, int count)
        { Items = new List<LoadoutGrant>(items).AsReadOnly(); Barricade = barricade; BarricadeCount = count; }
    }
    public static Snapshot Committed { get; private set; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void ClearSession() => Committed = null;

    private List<LoadoutGrant> items;
    private BarricadeData barricade;
    private int barricadeCount;
    public IReadOnlyList<LoadoutGrant> Items => items.AsReadOnly();
    public BarricadeData Barricade => barricade;
    public int BarricadeCount => barricadeCount;

    public LoadoutSelection(LoadoutProfile profile)
    {
        if (Committed != null)
        {
            items = new List<LoadoutGrant>(Committed.Items);
            barricade = Committed.Barricade;
            barricadeCount = Committed.BarricadeCount;
        }
        else
        {
            items = profile != null && profile.items != null ? new List<LoadoutGrant>(profile.items) : new List<LoadoutGrant>();
            barricade = profile != null ? profile.barricade : null;
            barricadeCount = profile != null && barricade != null ? profile.barricadeCount : 0;
        }
    }
    public bool Contains(EquipmentData data) => data != null && (data == barricade && barricadeCount > 0 || items.Exists(x => x.data == data));
    public bool TryToggle(EquipmentData data, int quantity, int loaded, int reserve, out string reason)
    {
        var next = new List<LoadoutGrant>(items);
        var nextBarricade = barricade;
        int nextCount = barricadeCount;
        if (data is ItemData item)
        {
            int index = next.FindIndex(x => x.data == item);
            if (item is WeaponData)
            {
                next.RemoveAll(x => x.data != null && x.data.Slot == item.Slot);
                next.Add(new LoadoutGrant { data = item, quantity = 1, loadedAmmo = loaded, reserveAmmo = reserve });
            }
            else if (index >= 0) next.RemoveAt(index);
            else next.Add(new LoadoutGrant { data = item, quantity = quantity, loadedAmmo = 0, reserveAmmo = 0 });
        }
        else if (data is BarricadeData wall)
        {
            if (wall == barricade && barricadeCount > 0) { nextBarricade = null; nextCount = 0; }
            else { nextBarricade = wall; nextCount = quantity; }
        }
        else { reason = "Select equipment first"; return false; }
        if (!LoadoutValidator.TryValidate(next, nextBarricade, nextCount, out reason, false)) return false;
        items = next; barricade = nextBarricade; barricadeCount = nextCount;
        return true;
    }
    public bool TryCommit(out string reason)
    {
        if (!LoadoutValidator.TryValidate(items, barricade, barricadeCount, out reason)) return false;
        Committed = new Snapshot(items, barricade, barricadeCount);
        return true;
    }
}
