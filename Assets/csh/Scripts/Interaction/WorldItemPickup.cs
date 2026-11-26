using UnityEngine;

public sealed class WorldItemPickup : MonoBehaviour, IInteractable, IInteractionBlockReason
{
    [SerializeField] private ItemData itemData;
    [SerializeField, Min(1)] private int quantity = 1;
    [SerializeField, Min(0)] private int loadedAmmo;
    [SerializeField, Min(0)] private int reserveAmmo;
    private bool picked;
    public string InteractionPrompt => itemData == null ? string.Empty : itemData.DisplayName + " 획득";
    public bool CanInteract(PlayerInteractor interactor)
    {
        var inv = interactor.GetComponentInParent<PlayerInventory>();
        return isActiveAndEnabled && !picked && inv != null && inv.CanAddItem(itemData, quantity);
    }
    public string GetBlockReason(PlayerInteractor interactor)
    {
        if (interactor == null || !isActiveAndEnabled || picked || itemData == null) return string.Empty;
        var inv = interactor.GetComponentInParent<PlayerInventory>();
        if (inv == null || quantity <= 0 || quantity > itemData.MaxStack) return string.Empty;
        return inv.CanAddItem(itemData, quantity) ? string.Empty : "해당 종류 아이템 공간이 부족합니다";
    }
    public void Interact(PlayerInteractor interactor)
    {
        if (!CanInteract(interactor)) return;
        picked = true;
        var inv = interactor.GetComponentInParent<PlayerInventory>();
        if (inv.AddItem(itemData, quantity, loadedAmmo, reserveAmmo) == null) { picked = false; return; }
        gameObject.SetActive(false); Destroy(gameObject);
    }
}
