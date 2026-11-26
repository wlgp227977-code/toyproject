using UnityEngine;
using UnityEngine.Serialization;

public abstract class EquipmentData : ScriptableObject
{
    [Header("Identification")]
    [SerializeField]
    private string itemId;

    [Header("Temporary Display Text")]
    [FormerlySerializedAs("itemName")]
    [SerializeField]
    private string fallbackName;

    [FormerlySerializedAs("description")]
    [SerializeField, TextArea]
    private string fallbackDescription;

    [Header("Visual")]
    [SerializeField] private Sprite icon;

    public Sprite Icon => icon;

    [Header("Prefabs")]
    public GameObject worldPrefab;
    public GameObject equippedPrefab;

    [Header("IK Settings")]
    public EquipmentIKProfile ikProfile = new EquipmentIKProfile();

    [Header("Animation Settings")]
    public EquipmentAnimationSet animationSet = new EquipmentAnimationSet();

    // Identification
    public string ItemId => itemId;

    // String Table Keys
    public string NameKey => $"{itemId}.name";

    public string DescriptionKey => $"{itemId}.description";

    // String Table 연동 전 임시 출력
    public string DisplayName => string.IsNullOrWhiteSpace(fallbackName) ? name : fallbackName;

    public string DisplayDescription => fallbackDescription;

    public bool HasValidId => !string.IsNullOrWhiteSpace(itemId);
}