public interface IEquipmentStock
{
    EquipmentData Equipment { get; }
    int Count { get; }
    bool TryConsume(int amount = 1);
    
}
