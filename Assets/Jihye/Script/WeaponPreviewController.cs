using TMPro;
using UnityEngine;

// 빈 오브젝트(예: WeaponPreviewStage)에 붙입니다.
public class WeaponPreviewController : MonoBehaviour
{
    public static WeaponPreviewController Instance { get; private set; }

    [SerializeField] Transform pivot;       // WeaponPivot
    [SerializeField] TMP_Text nameText;     // Name
    [SerializeField] TMP_Text descText;     // DISC
    [SerializeField] string previewLayerName = "WeaponPreview";

    GameObject current;

    void Awake() => Instance = this;

    public void Show(GameObject prefab, string displayName, string description)
    {
        if (current != null) Destroy(current);

        current = Instantiate(prefab, pivot);
        current.transform.localPosition = Vector3.zero;
        current.transform.localRotation = Quaternion.identity;
        SetLayer(current, LayerMask.NameToLayer(previewLayerName));
        pivot.localRotation = Quaternion.identity;   // 회전 초기화

        if (nameText) nameText.text = displayName;
        if (descText) descText.text = description;
    }

    static void SetLayer(GameObject go, int layer)
    {
        foreach (var t in go.GetComponentsInChildren<Transform>(true))
            t.gameObject.layer = layer;
    }
}