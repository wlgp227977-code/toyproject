using UnityEngine;

// 평소 빨강 / 안에 있으면 파랑 / 점령 완료 후에는 항상 파랑
[RequireComponent(typeof(MissionZone))]
public class MissionZoneVisual : MonoBehaviour
{
    [SerializeField] Renderer visual;   // 빨간 Cube의 Mesh Renderer
    [SerializeField] Color outsideColor = new Color(1f, 0f, 0f, 0.3f);   // 평소: 빨강
    [SerializeField] Color insideColor  = new Color(0f, 0.4f, 1f, 0.3f); // 안에 있을 때 / 점령 완료: 파랑

    MissionZone zone;
    MaterialPropertyBlock block;
    bool captured;
    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");   // URP
    static readonly int ColorId     = Shader.PropertyToID("_Color");       // Built-in

    void Awake()
    {
        zone = GetComponent<MissionZone>();
        block = new MaterialPropertyBlock();
        zone.OnPlayerInsideChanged += Apply;
        Apply(false);
    }

    void OnDestroy()
    {
        if (zone != null) zone.OnPlayerInsideChanged -= Apply;
    }

    // 점령 완료 시 GameManager가 호출 → 이후 항상 파란색
    public void SetCaptured()
    {
        captured = true;
        Apply(true);
    }

    void Apply(bool inside)
    {
        if (visual == null) return;

        Color c = (inside || captured) ? insideColor : outsideColor;
        visual.GetPropertyBlock(block);
        block.SetColor(BaseColorId, c);
        block.SetColor(ColorId, c);
        visual.SetPropertyBlock(block);
    }
}