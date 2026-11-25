using UnityEngine;

[RequireComponent(typeof(PlayerEquipment))]
public sealed class PlayerEquipmentActions : MonoBehaviour
{
    [SerializeField] private MonoBehaviour[] handlers;
    [Header("Runtime Debug")]
    [SerializeField] private string lastActionStatus = "Ready";
    private PlayerEquipment equipment;
    private IEquipmentAction active;
    private PlacementAction placementFallback;
    private void Awake()
    {
        equipment = GetComponent<PlayerEquipment>();
        placementFallback = GetComponent<PlacementAction>();
    }
    private void OnEnable() { equipment.Changed += Cancel; }
    private void OnDisable() { equipment.Changed -= Cancel; Cancel(); }
    public void Tick(EquipmentInput input)
    {
        if (!isActiveAndEnabled || equipment.Current == null || equipment.Current.Count <= 0)
        { Cancel(); lastActionStatus = "No active equipment / stock"; return; }
        IEquipmentAction next = null;
        if (handlers != null)
            foreach (var component in handlers)
                if (component != null && component.isActiveAndEnabled && component is IEquipmentAction handler && handler.Supports(equipment.CurrentData)) { next = handler; break; }
        bool fallback = false;
        if (next == null && equipment.CurrentData is IPlaceableData)
        {
            if (placementFallback == null) placementFallback = GetComponent<PlacementAction>();
            if (placementFallback != null && placementFallback.isActiveAndEnabled && placementFallback.Supports(equipment.CurrentData))
            { next = placementFallback; fallback = true; }
        }
        if (!ReferenceEquals(active, next)) { Cancel(); active = next; }
        lastActionStatus = next == null ? "No handler for " + equipment.CurrentData.name : next.GetType().Name + (fallback ? " (auto fallback)" : " (registered)");
        active?.Tick(equipment, input);
    }
    public void Cancel() { active?.Cancel(); active = null; lastActionStatus = "Cancelled / idle"; }
}
