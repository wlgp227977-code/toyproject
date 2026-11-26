using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class WeaponSlotButton : MonoBehaviour
{
    // Original field names kept for existing Inspector references.
    [SerializeField] GameObject weaponPrefab;
    [SerializeField] string displayName;
    [SerializeField, TextArea] string description;
    [SerializeField] EquipmentData equipmentData;
    [SerializeField] LoadoutUIController loadout;
    [SerializeField, Min(1)] int quantity = 1;
    [SerializeField, Min(-1)] int loadedAmmo = -1;
    [SerializeField, Min(-1)] int reserveAmmo = -1;
    public EquipmentData Data => equipmentData;
    public int Quantity => quantity;
    public int LoadedAmmo => loadedAmmo;
    public int ReserveAmmo => reserveAmmo;
    void Awake() => GetComponent<Button>().onClick.AddListener(OnClick);
    void OnDestroy() => GetComponent<Button>().onClick.RemoveListener(OnClick);
    void OnClick()
    {
        if (loadout == null) loadout = FindFirstObjectByType<LoadoutUIController>();
        if (loadout != null) loadout.SetPreview(this);
        else Debug.LogWarning("LoadoutUIController missing", this);
        var controller = WeaponPreviewController.Instance;
        if (controller != null)
            controller.Show(weaponPrefab, equipmentData != null ? equipmentData.DisplayName : displayName, description);
    }
}
