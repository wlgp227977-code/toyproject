using TMPro;
using UnityEngine;

public sealed class MissionObjectiveUI : MissionHUDView
{
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private string briefing = "임무 시작 대기";
    [SerializeField] private string capture = "목표 지역을 점령하십시오";
    [SerializeField] private string extract = "탈출 지점으로 이동하십시오";
    [SerializeField] private string success = "미션 성공";
    [SerializeField] private string failed = "미션 실패";

    protected override void Subscribe(GameManager source) => source.onStateChanged?.AddListener(Render);
    protected override void Unsubscribe(GameManager source) => source.onStateChanged?.RemoveListener(Render);
    protected override void Refresh(GameManager source) => Render(source.State);

    private void Render(GameManager.MissionState state)
    {
        if (objectiveText == null) return;
        switch (state)
        {
            case GameManager.MissionState.Briefing: objectiveText.text = briefing; break;
            case GameManager.MissionState.Capture: objectiveText.text = capture; break;
            case GameManager.MissionState.Extract: objectiveText.text = extract; break;
            case GameManager.MissionState.Success: objectiveText.text = success; break;
            case GameManager.MissionState.Failed: objectiveText.text = failed; break;
        }
    }
}
