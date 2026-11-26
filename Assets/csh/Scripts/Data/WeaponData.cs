using UnityEngine;

public enum WeaponSlot { Primary, Secondary }

[CreateAssetMenu(menuName = "Game/Loadout/Weapon", fileName = "NewWeapon")]
public sealed class WeaponData : ItemData
{
    public WeaponSlot weaponSlot;
    [Min(0)] public float damage = 30;
    [Min(1)] public float fireRate = 750;
    [Min(0)] public float range = 100;
    public bool isAutomatic = true;
    public bool isOneHanded;
    [Min(1)] public int magazineSize = 30;
    [Min(0)] public int maxReserveAmmo = 120;
    [Min(0)] public float reloadTime = 2.5f;
    [Range(1,179)] public float adsFOV = 30;
    [Min(0)] public float adsSpeed = 10;
    // Retained for serialization compatibility; the new profiles drive recoil.
    [HideInInspector] public Vector3 recoilPosition;
    [HideInInspector] public Vector3 recoilRotation;
    [HideInInspector] public float recoilRecoverySpeed = 10;
    [Header("First Person")]
    public GameplayRecoilProfile gameplayRecoil = new GameplayRecoilProfile();
    public VisualRecoilProfile visualRecoil = new VisualRecoilProfile();
    public WeaponSpreadProfile spread = new WeaponSpreadProfile();
    public WeaponAimProfile aimProfile = new WeaponAimProfile();
    public WeaponMotionProfile motionProfile = new WeaponMotionProfile();
    public float FireInterval => 60f / Mathf.Max(1, fireRate);
    public override ItemSlot Slot => weaponSlot == WeaponSlot.Primary ? ItemSlot.Primary : ItemSlot.Secondary;
    public override int MaxStack => 1;
}
