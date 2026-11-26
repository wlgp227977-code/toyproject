using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One registered inventory entry, or the separate barricade stock.
public sealed class EquipmentHUDItemView : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text amountText;
    [SerializeField] private GameObject selectedIndicator;
    [SerializeField] private Color availableColor = Color.white;
    [SerializeField] private Color depletedColor = new Color(0.45f, 0.45f, 0.45f, 1f);

    public void Show(IEquipmentStock stock, IEquipmentStock current)
    {
        if (stock == null || stock.Equipment == null)
        {
            Hide();
            return;
        }
        var data = stock.Equipment;
        bool available = stock.Count > 0;
        Color tint = available ? availableColor : depletedColor;
        if (iconImage != null)
        {
            iconImage.sprite = data.Icon;
            iconImage.enabled = iconImage.sprite != null;
            iconImage.preserveAspect = true;
            iconImage.color = tint;
        }
        if (nameText != null)
        {
            nameText.text = data.DisplayName;
            nameText.color = tint;
        }
        if (amountText != null)
        {
            if (stock is InventoryEntry entry && entry.IsWeapon)
                amountText.text = $"{entry.CurrentAmmo} / {entry.ReserveAmmo}";
            else
                amountText.text = $"×{stock.Count}";
            amountText.color = tint;
        }
        if (CanToggleIndicator())
            selectedIndicator.SetActive(available && ReferenceEquals(stock, current));
        if (!gameObject.activeSelf) gameObject.SetActive(true);
    }

    private bool CanToggleIndicator() => selectedIndicator != null &&
        selectedIndicator != gameObject && selectedIndicator.transform.IsChildOf(transform);

    public void Hide()
    {
        if (iconImage != null) { iconImage.sprite = null; iconImage.enabled = false; }
        if (nameText != null) nameText.text = string.Empty;
        if (amountText != null)
        {
            amountText.text = "--";
            amountText.color = depletedColor;
        }
        if (CanToggleIndicator())
            selectedIndicator.SetActive(false);
        // Fixed slots stay active even when no stock is assigned.
        if (!gameObject.activeSelf) gameObject.SetActive(true);
    }
}
