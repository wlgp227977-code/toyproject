using System.Text;
using UnityEngine;

[RequireComponent(typeof(PlayerInventory))]
public sealed class InventoryDebugger : MonoBehaviour
{
    private PlayerInventory inventory;

    private void Awake()
    {
        inventory = GetComponent<PlayerInventory>();
    }

    private void OnEnable()
    {
        inventory.OnInventoryChanged += PrintInventory;

        PrintInventory();
    }

    private void OnDisable()
    {
        inventory.OnInventoryChanged -= PrintInventory;
    }

    private void PrintInventory()
    {
        StringBuilder builder = new StringBuilder();

        builder.AppendLine("[Inventory]");

        foreach (InventoryEntry entry in inventory.Items)
        {
            builder.AppendLine(
                $"Slot: {entry.Data.Slot}");

            builder.AppendLine(
                $"ID: {entry.Data.ItemId}");

            builder.AppendLine(
                $"Name: {entry.Data.DisplayName}");

            builder.AppendLine(
                $"Count: {entry.Count}");

            if (entry.IsWeapon)
            {
                builder.AppendLine(
                    $"Ammo: {entry.CurrentAmmo} / " +
                    $"{entry.ReserveAmmo}");
            }

            builder.AppendLine("--------------------");
        }

        Debug.Log(builder.ToString(), this);
    }
}