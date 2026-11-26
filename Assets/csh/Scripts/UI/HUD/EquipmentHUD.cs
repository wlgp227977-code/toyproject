using System;
using System.Collections;
using System.Text;
using UnityEngine;

// HUD composition root. Never changes gameplay state.
public sealed class EquipmentHUD : MonoBehaviour
{
    [SerializeField] private Transform playerRoot;
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private PlayerEquipment equipment;
    [SerializeField] private PlayerBarricadeInventory barricades;
    [SerializeField] private EquipmentHUDGroup[] groups = Array.Empty<EquipmentHUDGroup>();
    [SerializeField] private EquipmentHUDItemView currentEquipmentView;
    [SerializeField] private bool logInitialState = true;

    private void Awake()
    {
        ResolveReferences();
        if (groups == null || groups.Length == 0)
            groups = GetComponentsInChildren<EquipmentHUDGroup>(true);
    }

    private void ResolveReferences()
    {
        if (playerRoot != null)
        {
            if (inventory == null) inventory = playerRoot.GetComponent<PlayerInventory>();
            if (equipment == null) equipment = playerRoot.GetComponent<PlayerEquipment>();
            if (barricades == null) barricades = playerRoot.GetComponent<PlayerBarricadeInventory>();
        }
        if (inventory == null || equipment == null)
            Debug.LogWarning("EquipmentHUD: assign Player Root or Inventory and Equipment.", this);
    }

    private void OnEnable()
    {
        if (inventory != null) inventory.OnInventoryChanged += Refresh;
        if (equipment != null) equipment.Changed += Refresh;
        if (barricades != null) barricades.OnInventoryChanged += Refresh;
        Refresh();
    }

    // All scene Awake calls have completed, including starting inventory grants.
    private IEnumerator Start()
    {
        Refresh();
        // Wait for all player Start methods (including initial equip).
        yield return null;
        Refresh();
        if (logInitialState) LogInitialState();
    }

    private void LogInitialState()
    {
        var sb = new StringBuilder("[EquipmentHUD] Scene: ");
        sb.Append(gameObject.scene.name);
        sb.Append(" | Inventory: ").Append(inventory != null ? inventory.name : "MISSING");
        sb.Append(" | Equipment: ").Append(equipment != null ? equipment.name : "MISSING");
        sb.Append(" | Current: ").Append(equipment != null && equipment.CurrentData != null
            ? equipment.CurrentData.DisplayName : "NONE");
        sb.Append(" | Groups: ").Append(groups != null ? groups.Length : 0);
        sb.Append(" | Entries: ").Append(inventory != null ? inventory.Items.Count : 0);
        if (inventory != null)
            foreach (var entry in inventory.Items)
                if (entry != null && entry.Data != null)
                    sb.Append("\n  ").Append(entry.Data.Slot).Append(": ")
                      .Append(entry.Data.DisplayName).Append(" x").Append(entry.Count)
                      .Append(entry.IsWeapon ? $" ({entry.CurrentAmmo}/{entry.ReserveAmmo})" : "");
        if (barricades != null)
            sb.Append("\n  Barricade: ").Append(barricades.Count);
        Debug.Log(sb.ToString(), this);
    }

    private void OnDisable()
    {
        if (inventory != null) inventory.OnInventoryChanged -= Refresh;
        if (equipment != null) equipment.Changed -= Refresh;
        if (barricades != null) barricades.OnInventoryChanged -= Refresh;
    }

    public void Refresh()
    {
        var current = equipment != null ? equipment.Current : null;
        if (groups != null)
            foreach (var group in groups)
                if (group != null) group.Refresh(inventory, barricades, current);
        if (currentEquipmentView != null) currentEquipmentView.Show(current, current);
    }
}
