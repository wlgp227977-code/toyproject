using TMPro;
using UnityEngine;

public sealed class WaveUI : MissionHUDView
{
    [SerializeField] private TMP_Text waveText;
    protected override void Subscribe(GameManager source) => source.onWaveChanged?.AddListener(Render);
    protected override void Unsubscribe(GameManager source) => source.onWaveChanged?.RemoveListener(Render);
    protected override void Refresh(GameManager source) => Render(source.WaveIndex, source.TotalWaves);

    private void Render(int current, int total)
    {
        if (waveText != null) waveText.SetText("WAVE {0:0} / {1:0}", (float)current, (float)total);
    }
}
