using UnityEngine;
using UnityEngine.EventSystems;

// RawImage(WeaponPreview)에 붙입니다. Raycast Target이 켜져 있어야 합니다.
public class WeaponPreviewDrag : MonoBehaviour, IBeginDragHandler, IDragHandler
{
    [SerializeField] Transform pivot;          // WeaponPivot
    [SerializeField] Camera previewCamera;     // 미리보기 카메라
    [SerializeField] float sensitivity = 0.4f;
    [SerializeField] bool allowVertical = true;

    Vector3 centerLocal;   // 총기 중심 (pivot 로컬 좌표)

    public void OnBeginDrag(PointerEventData e)
    {
        centerLocal = CalcCenterLocal();
    }

    public void OnDrag(PointerEventData e)
    {
        Transform cam = previewCamera != null ? previewCamera.transform : null;
        Vector3 up    = cam != null ? cam.up    : Vector3.up;
        Vector3 right = cam != null ? cam.right : Vector3.right;

        Vector3 center = pivot.TransformPoint(centerLocal);   // 총기 중심의 현재 월드 위치

        pivot.RotateAround(center, up, -e.delta.x * sensitivity);
        if (allowVertical)
            pivot.RotateAround(center, right, e.delta.y * sensitivity);
    }

    // 총기 렌더러들의 로컬 바운드를 모아 중심을 구함 (회전 상태와 무관하게 항상 같은 값)
    Vector3 CalcCenterLocal()
    {
        var renderers = pivot.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return Vector3.zero;

        bool first = true;
        Bounds b = new Bounds();
        foreach (var r in renderers)
        {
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
        return b.center;
    }

    public void ResetRotation() => pivot.localRotation = Quaternion.identity;
}