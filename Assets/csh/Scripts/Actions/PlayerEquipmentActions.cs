using UnityEngine;

[RequireComponent(typeof(PlayerEquipment))]
public sealed class PlayerEquipmentActions : MonoBehaviour
{
    [SerializeField] private MonoBehaviour[] handlers;
    private PlayerEquipment equipment;
    private IEquipmentAction active;
    private void Awake() => equipment = GetComponent<PlayerEquipment>();
    private void OnEnable() { equipment.Changed += Cancel; }
    private void OnDisable() { equipment.Changed -= Cancel; Cancel(); }
    public void Tick(EquipmentInput input)
    {
        if (!isActiveAndEnabled || equipment.Current == null || equipment.Current.Count <= 0) { Cancel(); return; }
        IEquipmentAction next = null;
        if (handlers != null)
            foreach (var component in handlers)
                if (component != null && component.isActiveAndEnabled && component is IEquipmentAction handler && handler.Supports(equipment.CurrentData)) { next = handler; break; }
        if (!ReferenceEquals(active, next)) { Cancel(); active = next; }
        active?.Tick(equipment, input);
    }
    public void Cancel() { active?.Cancel(); active = null; }
}
