public struct EquipmentInput
{
    public bool pressed, held, reload;
    public float scroll;
}

public interface IEquipmentAction
{
    bool Supports(EquipmentData data);
    void Tick(PlayerEquipment equipment, EquipmentInput input);
    void Cancel();
}
