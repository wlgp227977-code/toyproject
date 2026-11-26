using UnityEngine;

public sealed class ThrowableAction : MonoBehaviour, IEquipmentAction
{
    [SerializeField] private MonoBehaviour launcher;

    public bool Supports(EquipmentData data) =>
        data is ThrowableData;

    public void Tick(PlayerEquipment equipment, EquipmentInput input)
    {
        if (!input.pressed || !(equipment.CurrentData is ThrowableData data) || !Supports(data))
            return;

        IEquipmentStock stock = equipment.Current;
        if (stock == null || stock.Count <= 0)
            return;

        if (launcher == null || !launcher.isActiveAndEnabled ||
            !(launcher is IThrowableLauncher service))
        {
            Debug.LogWarning("Assign an enabled IThrowableLauncher to ThrowableAction.", this);
            return;
        }

        // The launcher must not modify the inventory.
        if (!service.TryLaunch(data, equipment.Rig))
            return;

        if (!stock.TryConsume())
            Debug.LogError("Throwable launched but stock consumption failed.", this);
    }

    public void Cancel() { }
}
