using UnityEngine;

[CreateAssetMenu(menuName = "Game/Loadout/Turret", fileName = "NewTurret")]
public sealed class TurretData : ItemData, IPlaceableData
{
    [Min(1)] public float maxHealth = 100;
    [Min(0)] public float damage = 10;
    [Min(1)] public float fireRate = 300;
    [Min(0)] public float detectionRange = 15;
    [Min(0)] public int ammoCapacity = 100;
    public PlacementSettings placement = new PlacementSettings();
    public PlacementSettings Placement => placement;
    public override ItemSlot Slot => ItemSlot.Turret;
}
