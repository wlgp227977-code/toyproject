using System;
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
    private void Start() => Refresh();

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
