using UnityEngine;

// Runtime association between a world object and the inventory item that created it.
[DisallowMultipleComponent]
public sealed class InstallableRecovery : MonoBehaviour, IInteractable, IInteractionBlockReason
{
    private InstallableItem item;
    private EquipmentData data;
    private Transform owner;
    private bool recovering;

    public string InteractionPrompt => data == null ? string.Empty : data.DisplayName + " 회수";

    public static void Bind(InstallableItem item, EquipmentData data, Transform owner)
    {
        if (item == null || data == null || owner == null) return;
        var recovery = item.GetComponent<InstallableRecovery>();
        if (recovery == null) recovery = item.gameObject.AddComponent<InstallableRecovery>();
        recovery.item = item;
        recovery.data = data;
        recovery.owner = owner;
        recovery.recovering = false;
    }

    private bool IsEligible(PlayerInteractor interactor) =>
        interactor != null && isActiveAndEnabled && !recovering && item != null &&
        item.isActiveAndEnabled && item.CanRetrieve && data != null && owner != null &&
        interactor.transform.IsChildOf(owner);

    public bool CanInteract(PlayerInteractor interactor)
    {
        if (!IsEligible(interactor)) return false;
        if (data is BarricadeData wall)
        {
            var inventory = owner.GetComponent<PlayerBarricadeInventory>();
            return inventory != null && inventory.CanAdd(wall);
        }
        if (data is ItemData entry && !(entry is WeaponData))
        {
            var inventory = owner.GetComponent<PlayerInventory>();
            return inventory != null && inventory.CanAddItem(entry);
        }
        return false;
    }

    public string GetBlockReason(PlayerInteractor interactor)
    {
        if (!IsEligible(interactor)) return string.Empty;
        if (data is BarricadeData wall)
        {
            var inventory = owner.GetComponent<PlayerBarricadeInventory>();
            if (inventory == null) return string.Empty;
            if (inventory.Data != wall) return "해당 방벽을 보관할 수 없습니다";
            return inventory.CanAdd(wall) ? string.Empty : "방벽 보유 한도를 초과합니다";
        }
        if (data is ItemData entry && !(entry is WeaponData))
        {
            var inventory = owner.GetComponent<PlayerInventory>();
            if (inventory != null && !inventory.CanAddItem(entry)) return "인벤토리 공간이 부족합니다";
        }
        return string.Empty;
    }

    public void Interact(PlayerInteractor interactor)
    {
        if (!CanInteract(interactor)) return;
        recovering = true;
        // Capture references before any inventory events are raised.
        var installed = item;
        var equipmentData = data;
        var player = owner;
        bool added = equipmentData is BarricadeData wall
            ? player.GetComponent<PlayerBarricadeInventory>().Add(wall)
            : player.GetComponent<PlayerInventory>().AddItem((ItemData)equipmentData) != null;
        if (added) installed.Retrieve();
        else recovering = false;
    }

    // Expiry, destruction and pool return never grant inventory stock.
    private void OnDisable()
    {
        item = null;
        data = null;
        owner = null;
        recovering = false;
    }
}
