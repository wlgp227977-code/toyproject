using System;
using UnityEngine;

public sealed class PlayerBarricadeInventory : MonoBehaviour, IEquipmentStock
{
    [SerializeField] private BarricadeData barricadeData;
    [SerializeField, Min(1)] private int maxCount = 3;
    [SerializeField, Min(0)] private int startingCount;
    public BarricadeData Data => barricadeData;
    public EquipmentData Equipment => barricadeData;
    public int Count { get; private set; }
    public int MaxCount => Mathf.Max(1, maxCount);
    public event Action OnInventoryChanged;
    private void Awake()
    {
        var loadout = LoadoutSelection.Committed;
        if (loadout != null && LoadoutValidator.TryValidateForPlayer(loadout, GetComponent<PlayerInventory>(), this, out _))
        {
            barricadeData = loadout.Barricade;
            Count = barricadeData == null ? 0 : Mathf.Clamp(loadout.BarricadeCount, 0, MaxCount);
            if (Count != loadout.BarricadeCount) Debug.LogError("Loadout barricade count exceeds player capacity", this);
            return;
        }
        Count = barricadeData == null ? 0 : Mathf.Clamp(startingCount, 0, MaxCount);
    }
    public bool CanAdd(BarricadeData data, int amount = 1) => data != null && data == barricadeData && amount > 0 && amount <= MaxCount - Count;
    public bool Add(BarricadeData data, int amount = 1)
    {
        if (!CanAdd(data, amount)) return false;
        Count += amount; OnInventoryChanged?.Invoke(); return true;
    }
    public bool TryConsume(int amount = 1)
    {
        if (amount <= 0 || Count < amount || barricadeData == null) return false;
        Count -= amount; OnInventoryChanged?.Invoke(); return true;
    }
}
