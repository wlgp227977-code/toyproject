using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class MissionResultUI : MonoBehaviour
{
    [SerializeField] private MissionSessionController session;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private string successText = "MISSION SUCCESS";
    [SerializeField] private string failedText = "MISSION FAILED";

    private void Awake()
    {
        if (session == null) session = FindFirstObjectByType<MissionSessionController>();
        if (session == null || resultPanel == null ||
            transform == resultPanel.transform || transform.IsChildOf(resultPanel.transform) ||
            session.transform == resultPanel.transform || session.transform.IsChildOf(resultPanel.transform))
        {
            Debug.LogError("MissionResultUI: assign session and visual panel; keep controllers outside hidden panel.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (session == null) return;
        session.StateChanged += Refresh;
        if (restartButton != null) restartButton.onClick.AddListener(Restart);
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(MainMenu);
        Refresh(session.State);
    }

    private void OnDisable()
    {
        if (session != null) session.StateChanged -= Refresh;
        if (restartButton != null) restartButton.onClick.RemoveListener(Restart);
        if (mainMenuButton != null) mainMenuButton.onClick.RemoveListener(MainMenu);
    }

    private void Refresh(MissionSessionState state)
    {
        bool success = state == MissionSessionState.Success;
        bool finished = success || state == MissionSessionState.Failed;
        if (titleText != null && finished) titleText.text = success ? successText : failedText;
        if (resultPanel != null) resultPanel.SetActive(finished);
    }

    private void Restart() => session.RestartMission();
    private void MainMenu() => session.ReturnToMainMenu();
}
