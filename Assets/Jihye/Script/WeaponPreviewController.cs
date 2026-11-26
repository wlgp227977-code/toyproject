using TMPro;
using UnityEngine;

public class WeaponPreviewController : MonoBehaviour
{
    public static WeaponPreviewController Instance { get; private set; }

    [SerializeField] Transform pivot;                 // WeaponPivot
    [SerializeField] TMP_Text nameText;               // 나중에 연결 
    [SerializeField] TMP_Text descText;               // 나중에 연결
    [SerializeField] string previewLayerName = "WeaponPreview";
    [SerializeField] GameObject defaultPrefab;        // 시작할 때 보여줄 총기 (AKM 프리팹)
    [SerializeField] float targetSize = 1f;

    GameObject current;
    private bool hasShown;
    void OnDestroy() { if (Instance == this) Instance = null; }

    void Awake() => Instance = this;

    void Start()
    {
        if (!hasShown && defaultPrefab != null) Show(defaultPrefab, "", "");
    }

    public void Show(GameObject prefab, string displayName, string description)
    {
        hasShown = true;
        if (current != null) { current.SetActive(false); Destroy(current); current = null; }
        if (nameText) nameText.text = displayName;
        if (descText) descText.text = description;
        int layer = LayerMask.NameToLayer(previewLayerName);
        if (prefab == null || pivot == null || layer < 0)
        {
            Debug.LogWarning("Preview prefab, pivot or layer missing", this);
            return;
        }
        pivot.localRotation = Quaternion.identity;
        current = Instantiate(prefab, pivot);
        current.transform.localPosition = Vector3.zero;
        current.transform.localRotation = Quaternion.identity;
        SetLayer(current, layer);
        pivot.localRotation = Quaternion.identity;    // 회전 초기화
        FitToPivot(current);  

        if (nameText) nameText.text = displayName;
        if (descText) descText.text = description;
    }

    static void SetLayer(GameObject go, int layer)
    {
        foreach (var t in go.GetComponentsInChildren<Transform>(true))
            t.gameObject.layer = layer;
    }
    // 모델의 크기를 targetSize에 맞추고, 모델 중심을 pivot 원점으로 옮김
    void FitToPivot(GameObject model)
    {
        var b = CalcBounds(model);
        if (b.size.sqrMagnitude < 1e-8f) return;

        float longest = Mathf.Max(b.size.x, b.size.y, b.size.z);
        model.transform.localScale *= targetSize / longest;

        b = CalcBounds(model);                               // 크기를 바꿨으니 다시 계산
        model.transform.position += pivot.position - b.center;
    }

    static Bounds CalcBounds(GameObject go)
    {
        var renderers = go.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.zero);

        var b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
        return b;
    }
}
