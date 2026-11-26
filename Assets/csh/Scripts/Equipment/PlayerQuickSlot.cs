using UnityEngine;

[DefaultExecutionOrder(50)]
[RequireComponent(typeof(PlayerInventory), typeof(PlayerEquipment), typeof(PlayerBarricadeInventory))]
[RequireComponent(typeof(PlayerEquipmentActions))]
public sealed class PlayerQuickSlot : MonoBehaviour
{
    [SerializeField] private KeyCode barricadeKey = KeyCode.B;
    private PlayerInventory inventory;
    private PlayerBarricadeInventory barricades;
    private PlayerEquipment equipment;
    private PlayerEquipmentActions actions;
    private EquipmentRaisePose raisePose;
    private readonly InventoryEntry[] remembered = new InventoryEntry[5];
    private InventoryEntry lastWeapon;
    private bool inputEnabled = true;
    // A press that selected/used one item must never fire a newly equipped weapon.
    private bool blockFireUntilRelease;
    public bool FireBlockedUntilRelease => blockFireUntilRelease;
    public bool IsInputEnabled => inputEnabled && isActiveAndEnabled && Time.timeScale > 0f;
    private void Awake()
    {
        inventory = GetComponent<PlayerInventory>(); barricades = GetComponent<PlayerBarricadeInventory>();
        equipment = GetComponent<PlayerEquipment>(); actions = GetComponent<PlayerEquipmentActions>();
        raisePose = GetComponent<EquipmentRaisePose>();
    }
    private void Start() => RestoreWeapon();
    private void OnEnable()
    {
        equipment.Changed += OnEquipmentChanged;
        blockFireUntilRelease = Input.GetMouseButton(0);
    }
    private void OnEquipmentChanged()
    {
        if (Input.GetMouseButton(0)) blockFireUntilRelease = true;
    }
    public void SetInputEnabled(bool value)
    {
        inputEnabled = value;
        if (!value)
        {
            if (Input.GetMouseButton(0)) blockFireUntilRelease = true;
            if (actions != null) actions.Cancel();
        }
    }
    private void OnDisable()
    {
        if (equipment != null) equipment.Changed -= OnEquipmentChanged;
        if (actions != null) actions.Cancel();
    }
    private void Update()
    {
        bool mouseHeld = Input.GetMouseButton(0);
        if (!mouseHeld) blockFireUntilRelease = false;
        if (!inputEnabled || Time.timeScale <= 0)
        {
            if (mouseHeld) blockFireUntilRelease = true;
            actions.Cancel();
            return;
        }
        if (equipment.Current == null || equipment.Current.Count <= 0) RestoreWeapon();
        bool switched = false;
        for (int i = 0; i < 5; i++)
            if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i))) { SelectSlot((ItemSlot)(i+1)); switched = true; break; }
        if (Input.GetKeyDown(barricadeKey))
        {
            if (ReferenceEquals(equipment.Current, barricades)) RestoreWeapon();
            else if (barricades.Count > 0) equipment.TryEquip(barricades);
            switched = true;
        }
        if (Input.GetMouseButtonDown(1) && equipment.CurrentData is IPlaceableData placeable && placeable.Placement != null)
        { RestoreWeapon(); switched = true; }
        bool ready = raisePose == null || !raisePose.BlocksActions;
        bool allowFireInput = ready && !switched && !blockFireUntilRelease;
        actions.Tick(new EquipmentInput
        {
            pressed = allowFireInput && Input.GetMouseButtonDown(0),
            held = allowFireInput && mouseHeld,
            reload = ready && !switched && Input.GetKeyDown(KeyCode.R),
            scroll = Input.mouseScrollDelta.y
        });
        if (equipment.Current != null && equipment.Current.Count <= 0) RestoreWeapon();
    }
    public void SelectSlot(ItemSlot slot)
    {
        int index = (int)slot - 1;
        if (index < 0 || index >= remembered.Length) return;
        int count = inventory.GetAvailableSlotCount(slot);
        if (count == 0) return;
        var chosen = remembered[index];
        if (chosen == null || !inventory.Contains(chosen) || !chosen.HasStock)
        {
            chosen = inventory.GetAvailableSlotEntry(slot);
        }
        else if (ReferenceEquals(equipment.Current, chosen) && count > 1)
        {
            for (int i = 0; i < count; i++)
            {
                if (!ReferenceEquals(chosen, inventory.GetAvailableSlotEntry(slot, i))) continue;
                chosen = inventory.GetAvailableSlotEntry(slot, (i + 1) % count);
                break;
            }
        }
        if (!equipment.TryEquip(chosen)) return;
        remembered[index] = chosen;
        if (chosen.IsWeapon) lastWeapon = chosen;
    }
    private void RestoreWeapon()
    {
        if (lastWeapon != null && inventory.Contains(lastWeapon) && equipment.TryEquip(lastWeapon)) return;
        var primary = inventory.GetAvailableSlotEntry(ItemSlot.Primary);
        var secondary = inventory.GetAvailableSlotEntry(ItemSlot.Secondary);
        if (equipment.TryEquip(primary)) { lastWeapon = primary; return; }
        if (equipment.TryEquip(secondary)) { lastWeapon = secondary; return; }
        equipment.Unequip();
    }
}
