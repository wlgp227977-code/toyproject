using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class CaptureProgressUI : MissionHUDView
{
    [SerializeField] private Image progressBar;
    [SerializeField] private TMP_Text percentText;
    private int displayed = -1;

    protected override void Subscribe(GameManager source) => source.onCaptureProgress?.AddListener(Render);
    protected override void Unsubscribe(GameManager source) => source.onCaptureProgress?.RemoveListener(Render);
    protected override void Refresh(GameManager source) => Render(source.CaptureProgress);

    private void Render(float value)
    {
        float progress = float.IsNaN(value) ? 0f : Mathf.Clamp01(value);
        if (progressBar != null) progressBar.fillAmount = progress;
        int percent = Mathf.FloorToInt(progress * 100f);
        if (percentText != null && displayed != percent)
        {
            displayed = percent;
            percentText.SetText("{0:0}%", (float)percent);
        }
    }
}
