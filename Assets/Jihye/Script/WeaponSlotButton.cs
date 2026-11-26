using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class WeaponSlotButton : MonoBehaviour
{
    [SerializeField] GameObject weaponPrefab;
    [SerializeField] string displayName;
    [SerializeField, TextArea] string description;
    [SerializeField] float previewScale = 1f;
    [SerializeField] Vector3 previewOffset;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        var controller = WeaponPreviewController.Instance;
        if (controller == null)
        {
            Debug.LogWarning("WeaponSlotButton: WeaponPreviewController를 찾을 수 없습니다. WeaponPreviewStage가 켜져 있는지 확인하세요.");
            return;
        }
        controller.Show(weaponPrefab, displayName, description);
    }
}