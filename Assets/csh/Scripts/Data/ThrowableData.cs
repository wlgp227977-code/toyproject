using UnityEngine;

// Keep the original serialized values. Trap is the legacy prefab-driven type.
public enum ThrowableType { Grenade = 0, Trap = 1, SlowTrap = 2, SpikeTrap = 3 }

[CreateAssetMenu(menuName = "Game/Loadout/Throwable", fileName = "NewThrowable")]
public sealed class ThrowableData : ItemData, IPlaceableData
{
    public ThrowableType throwableType;
    [Min(0)] public float damage = 100;
    [Min(0)] public float radius = 5;
    [Min(0)] public float throwForce = 12;
    [Min(0)] public float delayTime = 3;
    public GameObject thrownPrefab;
    [HideInInspector] public PlacementSettings placement = new PlacementSettings();
    // All throwables now deploy via their team projectile scripts.
    public PlacementSettings Placement => null;
    public override ItemSlot Slot => ItemSlot.Throwable;
}
