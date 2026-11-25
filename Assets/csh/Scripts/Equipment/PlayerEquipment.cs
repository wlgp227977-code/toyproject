using System;
using UnityEngine;

public sealed class PlayerEquipment : MonoBehaviour
{
    [SerializeField] private Transform weaponMount;
    public IEquipmentStock Current { get; private set; }
    public EquipmentData CurrentData => Current?.Equipment;
    public InventoryEntry CurrentWeapon => Current is InventoryEntry e && e.IsWeapon ? e : null;
    public GameObject Instance { get; private set; }
    public EquipmentRigReferences Rig { get; private set; }
    public event Action Changed;
    public bool TryEquip(IEquipmentStock stock)
    {
        if (stock == null || stock.Count <= 0 || stock.Equipment == null) return false;
        if (ReferenceEquals(Current, stock) && Instance != null) return true;
        var data = stock.Equipment;
        if (weaponMount == null || data.equippedPrefab == null) return false;
        var next = Instantiate(data.equippedPrefab, weaponMount);
        var pose = data.ikProfile != null ? data.ikProfile.hipPose : default(EquipmentLocalPose);
        next.transform.localPosition = pose.position;
        next.transform.localRotation = Quaternion.Euler(pose.rotation);
        ReleaseModel();
        Current = stock; Instance = next; Rig = next.GetComponentInChildren<EquipmentRigReferences>(true);
        Changed?.Invoke(); return true;
    }
    public void Unequip()
    {
        if (Current == null && Instance == null) return;
        ReleaseModel(); Current = null; Changed?.Invoke();
    }
    private void ReleaseModel()
    {
        if (Instance != null) { Instance.SetActive(false); Destroy(Instance); }
        Instance = null; Rig = null;
    }
}
