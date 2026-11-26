using UnityEngine;

public enum ItemSlot { Primary = 1, Secondary = 2, Throwable = 3, Turret = 4, Consumable = 5 }

public abstract class ItemData : EquipmentData
{
    [Min(1)] public int maxStack = 1;
    public abstract ItemSlot Slot { get; }
    public virtual int MaxStack => Mathf.Max(1, maxStack);
}
