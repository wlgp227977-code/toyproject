using UnityEngine;
using UnityEngine.EventSystems;

// RawImage(WeaponPreview)에 붙입니다. Raycast Target이 켜져 있어야 합니다.
public class WeaponPreviewDrag : MonoBehaviour, IBeginDragHandler, IDragHandler
{
    [SerializeField] Transform pivot;                 // WeaponPivot
    [SerializeField] Camera previewCamera;            // 미리보기 카메라
    [SerializeField] float sensitivity = 0.15f;       // 도/픽셀 (빠르면 낮추기)
    [SerializeField] float maxDeltaPerFrame = 20f;    // 한 프레임 최대 회전각 (급발진 방지)
    [SerializeField] bool allowVertical = true;

    Vector3 centerLocal;   // 총기 중심 (pivot 로컬 좌표)

    public void OnBeginDrag(PointerEventData e)
    {
        centerLocal = CalcCenterLocal();
    }

    public void OnDrag(PointerEventData e)
    {
        if (pivot == null) return;

        Transform cam = previewCamera != null ? previewCamera.transform : null;
        Vector3 up    = cam != null ? cam.up    : Vector3.up;
        Vector3 right = cam != null ? cam.right : Vector3.right;

        Vector3 center = pivot.TransformPoint(centerLocal);   // 총기 중심의 현재 월드 위치

        float yaw   = Mathf.Clamp(-e.delta.x * sensitivity, -maxDeltaPerFrame, maxDeltaPerFrame);
        float pitch = Mathf.Clamp( e.delta.y * sensitivity, -maxDeltaPerFrame, maxDeltaPerFrame);

        pivot.RotateAround(center, up, yaw);
        if (allowVertical)
            pivot.RotateAround(center, right, pitch);
    }

    // 총기 렌더러들의 로컬 바운드를 모아 중심을 구함 (회전 상태와 무관하게 항상 같은 값)
    Vector3 CalcCenterLocal()
    {
        var renderers = pivot.GetComponentsInChildren<Renderer>();

        bool first = true;
        Bounds b = new Bounds();
        foreach (var r in renderers)
        {
            // 이펙트/보조 렌더러는 중심 계산에서 제외 (WeaponPreviewController와 동일 기준)
            if (r is ParticleSystemRenderer || r is TrailRenderer || r is LineRenderer) continue;
            if (!r.enabled || !r.gameObject.activeInHierarchy) continue;

            Bounds lb = r.localBounds;
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = lb.center + Vector3.Scale(lb.extents, new Vector3(
                    (i & 1) == 0 ? -1 : 1,
                    (i & 2) == 0 ? -1 : 1,
                    (i & 4) == 0 ? -1 : 1));
                Vector3 p = pivot.InverseTransformPoint(r.transform.TransformPoint(corner));
                if (first) { b = new Bounds(p, Vector3.zero); first = false; }
                else b.Encapsulate(p);
            }
        }
        return first ? Vector3.zero : b.center;
    }

    public void ResetRotation() => pivot.localRotation = Quaternion.identity;
}