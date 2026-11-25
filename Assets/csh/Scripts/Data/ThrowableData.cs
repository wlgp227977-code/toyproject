using UnityEngine;

public enum ThrowableType { Grenade, Trap }

[CreateAssetMenu(menuName = "Game/Loadout/Throwable", fileName = "NewThrowable")]
public sealed class ThrowableData : ItemData, IPlaceableData
{
    public ThrowableType throwableType;
    [Min(0)] public float damage = 100;
    [Min(0)] public float radius = 5;
    [Min(0)] public float throwForce = 12;
    [Min(0)] public float delayTime = 3;
    public GameObject thrownPrefab;
    public PlacementSettings placement = new PlacementSettings();
    public PlacementSettings Placement => throwableType == ThrowableType.Trap ? placement : null;
    public override ItemSlot Slot => ItemSlot.Throwable;
}
