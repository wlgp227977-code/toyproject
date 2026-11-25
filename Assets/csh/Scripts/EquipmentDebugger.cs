using UnityEngine;

public sealed class EquipmentDebugger : MonoBehaviour
{
    [SerializeField]
    private PlayerEquipment equipment;

    private void Awake()
    {
        if (equipment == null)
        {
            equipment =
                GetComponentInParent<PlayerEquipment>();
        }
    }

    private void OnEnable()
    {
        if (equipment == null)
            return;

        equipment.Changed += PrintEquipment;
        PrintEquipment();
    }

    private void OnDisable()
    {
        if (equipment != null)
        {
            equipment.Changed -= PrintEquipment;
        }
    }

    private void PrintEquipment()
    {
        if (equipment.CurrentData == null)
        {
            Debug.Log("[Equipment] 비무장 상태");
            return;
        }

        EquipmentData data = equipment.CurrentData;

        Debug.Log(
            $"[Equipment]\n" +
            $"ID: {data.ItemId}\n" +
            $"Name: {data.DisplayName}\n" +
            $"Type: {data.GetType().Name}\n" +
            $"Count: {equipment.Current.Count}"
        );
    }
}