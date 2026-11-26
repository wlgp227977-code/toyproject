using System;
using UnityEngine;

[Serializable]
public struct LoadoutGrant
{
    public ItemData data;
    [Min(1)] public int quantity;
    [Tooltip("-1 = full magazine")] public int loadedAmmo;
    [Tooltip("-1 = maximum reserve")] public int reserveAmmo;
    public int LoadedAmmo => data is WeaponData w ? (loadedAmmo < 0 ? w.magazineSize : loadedAmmo) : 0;
    public int ReserveAmmo => data is WeaponData w ? (reserveAmmo < 0 ? w.maxReserveAmmo : reserveAmmo) : 0;
}

[CreateAssetMenu(menuName = "Game/Loadout/Starting Profile", fileName = "DefaultLoadout")]
public sealed class LoadoutProfile : ScriptableObject
{
    public LoadoutGrant[] items = Array.Empty<LoadoutGrant>();
    public BarricadeData barricade;
    [Range(0,3)] public int barricadeCount = 3;
}
