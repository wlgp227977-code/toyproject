using UnityEngine;

public enum ConsumableType { AmmoPack, MedPack }

[CreateAssetMenu(menuName = "Game/Loadout/Consumable", fileName = "NewConsumable")]
public sealed class ConsumableData : ItemData
{
    public ConsumableType consumableType;
    [Min(0)] public float healAmount = 50;
    [Min(0)] public int primaryAmmoAmount = 60;
    [Min(0)] public int secondaryAmmoAmount = 24;
    public override ItemSlot Slot => ItemSlot.Consumable;
}
