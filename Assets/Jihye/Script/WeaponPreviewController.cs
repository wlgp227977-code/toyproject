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

    void Awake() => Instance = this;

    void Start()
    {
        if (defaultPrefab != null) Show(defaultPrefab, "", "");
    }

    public void Show(GameObject prefab, string displayName, string description)
    {
        if (prefab == null)
        {
            Debug.LogWarning("WeaponPreviewController: 프리팹이 비어 있습니다.");
            return;
        }

        if (current != null) Destroy(current);

        pivot.localRotation = Quaternion.identity;    // 회전 초기화 (모델 생성 전에 먼저)

        current = Instantiate(prefab, pivot);
        current.transform.localPosition = Vector3.zero;
        current.transform.localRotation = Quaternion.identity;
        SetLayer(current, LayerMask.NameToLayer(previewLayerName));

        // 프리뷰용으로 불필요한 동작 끄기 (터렛 조준/발사 스크립트 등)
        DisableBehaviours(current);

        Physics.SyncTransforms();                     // 바운드 갱신 보장
        FitToPivot(current);

        if (nameText) nameText.text = displayName;
        if (descText) descText.text = description;
    }

    static void SetLayer(GameObject go, int layer)
    {
        foreach (var t in go.GetComponentsInChildren<Transform>(true))
            t.gameObject.layer = layer;
    }

    // 프리뷰에서 게임 로직 스크립트가 돌지 않도록 비활성화
    static void DisableBehaviours(GameObject go)
    {
        foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>(true))
            mb.enabled = false;
        foreach (var rb in go.GetComponentsInChildren<Rigidbody>(true))
            rb.isKinematic = true;
        foreach (var col in go.GetComponentsInChildren<Collider>(true))
            col.enabled = false;
    }

    // 모델의 크기를 targetSize에 맞추고, 모델 중심을 pivot 원점으로 옮김
    void FitToPivot(GameObject model)
    {
        // 프리팹에 박힌 스케일 영향 제거 후 측정
        model.transform.localScale = Vector3.one;

        var b = CalcBounds(model);
        if (b.size.sqrMagnitude < 1e-8f)
        {
            Debug.LogWarning($"WeaponPreviewController: {model.name} 바운드를 계산할 수 없습니다.");
            return;
        }

        float longest = Mathf.Max(b.size.x, b.size.y, b.size.z);

        // pivot 스케일까지 감안 (b는 월드 기준이므로)
        float pivotScale = Mathf.Max(pivot.lossyScale.x, 1e-6f);
        model.transform.localScale = Vector3.one * (targetSize / longest) / pivotScale;

        b = CalcBounds(model);                        // 크기를 바꿨으니 다시 계산
        model.transform.position += pivot.position - b.center;

        // Debug.Log($"[Preview] size={b.size}, center={b.center}, longest={longest}");
    }

    static Bounds CalcBounds(GameObject go)
    {
        Bounds b = default;
        bool has = false;

        foreach (var r in go.GetComponentsInChildren<Renderer>())
        {
            // 이펙트/보조 렌더러는 바운드에서 제외
            if (r is ParticleSystemRenderer || r is TrailRenderer || r is LineRenderer) continue;
            if (!r.enabled || !r.gameObject.activeInHierarchy) continue;

            if (!has) { b = r.bounds; has = true; }
            else b.Encapsulate(r.bounds);
        }

        return has ? b : new Bounds(go.transform.position, Vector3.zero);
    }
}