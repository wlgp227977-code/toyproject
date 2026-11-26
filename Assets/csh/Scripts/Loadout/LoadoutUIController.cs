using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class LoadoutUIController : MonoBehaviour
{
    [SerializeField] private LoadoutProfile defaultProfile;
    [SerializeField] private Button selectButton;
    [SerializeField] private TMP_Text selectionText;
    [SerializeField] private TMP_Text statusText;
    private LoadoutSelection selection;
    private WeaponSlotButton preview;
    private void Awake()
    {
        selection = new LoadoutSelection(defaultProfile);
        if (selectButton != null) selectButton.onClick.AddListener(SelectCurrent);
        else Debug.LogError("Loadout: SELECT button missing", this);
        Refresh();
    }
    private void OnDestroy() { if (selectButton != null) selectButton.onClick.RemoveListener(SelectCurrent); }
    public void SetPreview(WeaponSlotButton button)
    {
        preview = button;
        SetStatus(string.Empty);
        Refresh();
    }
    public void SelectCurrent()
    {
        if (preview == null || preview.Data == null) { SetStatus("Select an item first"); return; }
        if (!selection.TryToggle(preview.Data, preview.Quantity, preview.LoadedAmmo, preview.ReserveAmmo, out string reason))
        { SetStatus(reason); return; }
        SetStatus(selection.Contains(preview.Data) ? "Selected: " + preview.Data.DisplayName : "Removed: " + preview.Data.DisplayName);
        Refresh();
    }
    public bool TryCommit()
    {
        bool result = selection.TryCommit(out string reason);
        SetStatus(result ? string.Empty : reason);
        return result;
    }
    private void SetStatus(string text)
    {
        if (statusText != null) statusText.text = text;
        else if (!string.IsNullOrEmpty(text)) Debug.Log("Loadout: " + text, this);
    }
    private void Refresh()
    {
        if (selectButton != null) selectButton.interactable = preview != null && preview.Data != null;
        if (selectionText == null) return;
        var sb = new StringBuilder();
        foreach (var grant in selection.Items)
            if (grant.data != null) sb.AppendLine(grant.data.Slot + ": " + grant.data.DisplayName + " x" + grant.quantity);
        if (selection.Barricade != null && selection.BarricadeCount > 0)
            sb.AppendLine("B: " + selection.Barricade.DisplayName + " x" + selection.BarricadeCount);
        selectionText.text = sb.ToString();
    }
}
