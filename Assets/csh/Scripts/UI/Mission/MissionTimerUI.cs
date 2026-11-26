using TMPro;
using UnityEngine;

public sealed class MissionTimerUI : MonoBehaviour
{
    [SerializeField] private MissionTimer timer;
    [SerializeField] private TMP_Text timerText;
    private void OnEnable()
    {
        if (timer == null) return;
        timer.SecondsChanged += Render;
        Render(timer.WholeSeconds);
    }
    private void OnDisable()
    {
        if (timer != null) timer.SecondsChanged -= Render;
    }
    private void Render(int seconds)
    {
        if (timerText != null) timerText.text = $"{seconds / 60:00}:{seconds % 60:00}";
    }
}
