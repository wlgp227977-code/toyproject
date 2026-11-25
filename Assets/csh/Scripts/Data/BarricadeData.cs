using UnityEngine;

[CreateAssetMenu(menuName = "Game/Construction/Barricade", fileName = "NewBarricade")]
public sealed class BarricadeData : EquipmentData, IPlaceableData
{
    [Min(1)] public float maxHealth = 300;
    public PlacementSettings placement = new PlacementSettings();
    public PlacementSettings Placement => placement;
}
