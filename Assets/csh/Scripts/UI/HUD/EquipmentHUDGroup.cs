using System;
using UnityEngine;

public enum EquipmentHUDCategory
{
    Primary = 1, Secondary = 2, Throwable = 3, Turret = 4, Consumable = 5, Barricade = 6
}

// Exactly one visible item per category. The last successfully equipped entry
// remains displayed until another entry in this category is equipped.
public sealed class EquipmentHUDGroup : MonoBehaviour
{
    [SerializeField] private EquipmentHUDCategory category;
    [SerializeField] private RectTransform rowsRoot;
    [SerializeField] private EquipmentHUDItemView rowPrefab;
    [SerializeField] private EquipmentHUDItemView[] existingRows = Array.Empty<EquipmentHUDItemView>();
    [SerializeField] private GameObject emptyIndicator;
    [SerializeField] private bool showDepleted = true;

    private EquipmentHUDItemView row;
    private InventoryEntry remembered;
    private bool initialized;
    private bool warned;

    private void Initialize()
    {
        if (initialized) return;
        initialized = true;
        if (existingRows == null) return;
        foreach (var candidate in existingRows)
        {
            if (candidate == null) continue;
            if (row == null) row = candidate;
            else if (candidate != row && candidate.gameObject != gameObject &&
                candidate.transform.IsChildOf(transform) &&
                !row.transform.IsChildOf(candidate.transform))
                candidate.gameObject.SetActive(false);
        }
    }

    public void Refresh(PlayerInventory inventory, PlayerBarricadeInventory barricades,
        IEquipmentStock current)
    {
        Initialize();
        IEquipmentStock display = null;
        if (category == EquipmentHUDCategory.Barricade)
        {
            if (barricades != null && barricades.Data != null && (showDepleted || barricades.Count > 0))
                display = barricades;
        }
        else if (inventory != null)
        {
            ItemSlot slot = (ItemSlot)category;
            // The actual equipped stock is authoritative, not the last key pressed.
            if (current is InventoryEntry equipped && equipped.Data != null &&
                equipped.Data.Slot == slot && inventory.Contains(equipped))
                remembered = equipped;

            if (remembered != null && (!inventory.Contains(remembered) ||
                remembered.Data == null || remembered.Data.Slot != slot))
                remembered = null;

            // A category never equipped yet displays its first available item.
            if (remembered == null)
                remembered = inventory.GetAvailableSlotEntry(slot);

            if (remembered != null && (showDepleted || remembered.Count > 0))
                display = remembered;
            else if (!showDepleted)
                display = inventory.GetAvailableSlotEntry(slot);
            else
                display = inventory.GetSlotEntry(slot);
        }
        else remembered = null;

        bool hasRow = EnsureRow();
        bool visible = hasRow && display != null && display.Equipment != null;
        if (visible) row.Show(display, current);
        else if (row != null) row.Hide();

        if (emptyIndicator != null && emptyIndicator != gameObject &&
            emptyIndicator.transform.IsChildOf(transform) &&
            (row == null || (emptyIndicator != row.gameObject &&
                !row.transform.IsChildOf(emptyIndicator.transform))))
            emptyIndicator.SetActive(!visible);
    }

    private bool EnsureRow()
    {
        if (row != null) return true;
        if (rowPrefab != null)
        {
            Transform parent = rowsRoot != null ? rowsRoot : transform;
            row = Instantiate(rowPrefab, parent, false);
            return true;
        }
        if (!warned)
        {
            warned = true;
            Debug.LogWarning($"EquipmentHUDGroup ({category}): assign one Existing Row or a Row Prefab.", this);
        }
        return false;
    }
}
