public interface IWeaponShotResolver
{
    // Query the game world only. No ammo changes, damage or effects here.
    // False: invalid configuration or blocked firing origin, not a miss.
    bool TryResolve(WeaponData data, EquipmentRigReferences rig,
        out WeaponShot shot);
}
