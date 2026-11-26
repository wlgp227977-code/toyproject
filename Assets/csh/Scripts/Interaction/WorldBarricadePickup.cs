using UnityEngine;

public sealed class WorldBarricadePickup : MonoBehaviour, IInteractable
{
    [SerializeField] private BarricadeData barricadeData;
    [SerializeField, Min(1)] private int quantity = 1;
    private bool picked;
    public string InteractionPrompt => barricadeData == null ? string.Empty : barricadeData.DisplayName + " 획득";
    public bool CanInteract(PlayerInteractor interactor)
    {
        var inv = interactor.GetComponentInParent<PlayerBarricadeInventory>();
        return isActiveAndEnabled && !picked && inv != null && inv.CanAdd(barricadeData, quantity);
    }
    public void Interact(PlayerInteractor interactor)
    {
        if (!CanInteract(interactor)) return;
        picked = true;
        var inv = interactor.GetComponentInParent<PlayerBarricadeInventory>();
        if (!inv.Add(barricadeData, quantity)) { picked = false; return; }
        gameObject.SetActive(false); Destroy(gameObject);
    }
}
