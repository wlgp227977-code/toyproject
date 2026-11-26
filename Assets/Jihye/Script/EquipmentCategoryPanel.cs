using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class EquipmentCategoryPanel : MonoBehaviour
{
    [SerializeField] Button mainWeaponButton;
    [SerializeField] Button throwableButton;
    [SerializeField] Button turretButton;
    [SerializeField] GameObject mainWeaponList;
    [SerializeField] GameObject throwableList;
    [SerializeField] GameObject turretList;
    [SerializeField] bool autoSelectFirst = true;
    [Header("Optional categories")]
    [SerializeField] Button subWeaponButton;
    [SerializeField] Button consumableButton;
    [SerializeField] Button barricadeButton;
    [SerializeField] GameObject subWeaponList;
    [SerializeField] GameObject consumableList;
    [SerializeField] GameObject barricadeList;
    private Button[] buttons;
    private GameObject[] lists;
    private UnityAction[] listeners;
    void Awake()
    {
        buttons = new[] { mainWeaponButton, throwableButton, turretButton, subWeaponButton, consumableButton, barricadeButton };
        lists = new[] { mainWeaponList, throwableList, turretList, subWeaponList, consumableList, barricadeList };
        listeners = new UnityAction[buttons.Length];
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] == null || lists[i] == null) continue;
            GameObject target = lists[i];
            listeners[i] = () => Show(target);
            buttons[i].onClick.AddListener(listeners[i]);
        }
    }
    void Start() => Show(mainWeaponList);
    void OnDestroy()
    {
        if (buttons == null) return;
        for (int i = 0; i < buttons.Length; i++)
            if (buttons[i] != null && listeners[i] != null) buttons[i].onClick.RemoveListener(listeners[i]);
    }
    void Show(GameObject target)
    {
        if (target == null) return;
        foreach (var list in lists) if (list != null) list.SetActive(list == target);
        var loadout = FindFirstObjectByType<LoadoutUIController>();
        if (loadout != null) loadout.SetPreview(null);
        if (!autoSelectFirst) return;
        foreach (var slot in target.GetComponentsInChildren<WeaponSlotButton>(false))
        {
            var button = slot.GetComponent<Button>();
            if (button != null && button.isActiveAndEnabled && button.interactable) { button.onClick.Invoke(); break; }
        }
    }
}
