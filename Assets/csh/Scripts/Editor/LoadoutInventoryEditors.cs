using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PlayerInventory))]
public sealed class PlayerInventoryEditor : Editor
{
    private static readonly ItemSlot[] Slots =
    {
        ItemSlot.Primary, ItemSlot.Secondary, ItemSlot.Throwable,
        ItemSlot.Turret, ItemSlot.Consumable
    };

    public override bool RequiresConstantRepaint() => EditorApplication.isPlaying;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Runtime Inventory (Read Only)", EditorStyles.boldLabel);
        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox("Enter Play Mode to inspect live inventory.", MessageType.Info);
            return;
        }

        var inventory = (PlayerInventory)target;
        var equipment = inventory.GetComponent<PlayerEquipment>();
        EditorGUILayout.LabelField("Current Equipment", equipment != null && equipment.CurrentData != null
            ? equipment.CurrentData.name : "None");
        foreach (ItemSlot slot in Slots)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField($"{(int)slot}. {slot}", EditorStyles.boldLabel);
            int count = inventory.GetSlotCount(slot);
            if (count == 0)
            {
                EditorGUILayout.LabelField("Not registered", EditorStyles.miniLabel);
                continue;
            }
            for (int i = 0; i < count; i++)
            {
                var entry = inventory.GetSlotEntry(slot, i);
                if (entry == null || entry.Data == null) continue;
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    bool equipped = equipment != null && ReferenceEquals(equipment.Current, entry);
                    EditorGUILayout.LabelField(entry.Data.name, equipped ? "EQUIPPED" : entry.HasStock ? "Available" : "Depleted");
                    EditorGUILayout.LabelField("Display Name", entry.Data.DisplayName);
                    EditorGUILayout.LabelField("Count", $"{entry.Count} / {entry.Data.MaxStack}");
                    if (entry.IsWeapon)
                    {
                        EditorGUILayout.LabelField("Loaded Ammo", $"{entry.CurrentAmmo} / {entry.Weapon.magazineSize}");
                        EditorGUILayout.LabelField("Reserve Ammo", $"{entry.ReserveAmmo} / {entry.Weapon.maxReserveAmmo}");
                    }
                }
            }
        }
    }
}

[CustomEditor(typeof(PlayerBarricadeInventory))]
public sealed class PlayerBarricadeInventoryEditor : Editor
{
    public override bool RequiresConstantRepaint() => EditorApplication.isPlaying;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Runtime Inventory (Read Only)", EditorStyles.boldLabel);
        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox("Enter Play Mode to inspect live barricade stock.", MessageType.Info);
            return;
        }
        var inventory = (PlayerBarricadeInventory)target;
        var equipment = inventory.GetComponent<PlayerEquipment>();
        EditorGUILayout.LabelField("Data", inventory.Data != null ? inventory.Data.name : "Not registered");
        EditorGUILayout.LabelField("Count", $"{inventory.Count} / {inventory.MaxCount}");
        EditorGUILayout.LabelField("Equipped", equipment != null && ReferenceEquals(equipment.Current, inventory) ? "Yes" : "No");
        EditorGUILayout.LabelField("Status", inventory.Data == null ? "Not registered" : inventory.Count > 0 ? "Available" : "Depleted");
    }
}
