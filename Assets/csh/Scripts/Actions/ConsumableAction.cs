using UnityEngine;

[RequireComponent(typeof(PlayerInventory))]
public sealed class ConsumableAction : MonoBehaviour, IEquipmentAction
{
    [SerializeField] private MonoBehaviour healthReceiver;
    private PlayerInventory inventory;
    private void Awake() => inventory = GetComponent<PlayerInventory>();
    public bool Supports(EquipmentData data) => data is ConsumableData;
    public void Tick(PlayerEquipment equipment, EquipmentInput input)
    {
        if (!input.pressed || equipment.Current.Count <= 0 || !(equipment.CurrentData is ConsumableData data)) return;
        bool success;
        if (data.consumableType == ConsumableType.AmmoPack)
        {
            int added = inventory.GetSlotEntry(ItemSlot.Primary)?.AddReserve(data.primaryAmmoAmount) ?? 0;
            added += inventory.GetSlotEntry(ItemSlot.Secondary)?.AddReserve(data.secondaryAmmoAmount) ?? 0;
            success = added > 0;
        }
        else success = healthReceiver != null && healthReceiver.isActiveAndEnabled && healthReceiver is IHealthReceiver receiver && receiver.TryHeal(data.healAmount);
        if (success) equipment.Current.TryConsume();
    }
    public void Cancel() { }
}
