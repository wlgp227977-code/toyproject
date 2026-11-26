using UnityEngine;

public sealed class WorldBarricadePickup : MonoBehaviour, IInteractable, IInteractionBlockReason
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
    public string GetBlockReason(PlayerInteractor interactor)
    {
        if (interactor == null || !isActiveAndEnabled || picked || barricadeData == null) return string.Empty;
        var inv = interactor.GetComponentInParent<PlayerBarricadeInventory>();
        if (inv == null || quantity <= 0) return string.Empty;
        if (inv.Data != barricadeData) return "해당 방벽을 보관할 수 없습니다";
        return inv.CanAdd(barricadeData, quantity) ? string.Empty : "방벽 보유 한도를 초과합니다";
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
