using UnityEngine;
using UnityEngine.UI;

public class ESCMenuController : MonoBehaviour
{
    [SerializeField] private GameObject escMenu;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private MissionSessionController session;

    private void Awake()
    {
        if (session == null) session = FindFirstObjectByType<MissionSessionController>();
        if (escMenu == null || transform == escMenu.transform || transform.IsChildOf(escMenu.transform) ||
            (session != null && (session.transform == escMenu.transform || session.transform.IsChildOf(escMenu.transform))))
        { Debug.LogError("ESCMenuController: assign a panel child; controller and session must remain outside it.", this); enabled = false; return; }
        if (session == null) { Debug.LogError("ESCMenuController: assign MissionSessionController.", this); enabled = false; }
    }
    private void OnEnable()
    {
        if (session == null) return;
        if (resumeButton != null) resumeButton.onClick.AddListener(OnResume);
        if (restartButton != null) restartButton.onClick.AddListener(OnRestart);
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenu);
        if (quitButton != null) quitButton.onClick.AddListener(OnQuit);
        if (settingsButton != null) settingsButton.onClick.AddListener(OnSettings);
        if (session.Settings != null) session.Settings.OpenChanged += OnSettingsChanged;
        session.StateChanged += Refresh;
        Refresh(session.State);
    }
    private void OnDisable()
    {
        if (resumeButton != null) resumeButton.onClick.RemoveListener(OnResume);
        if (restartButton != null) restartButton.onClick.RemoveListener(OnRestart);
        if (mainMenuButton != null) mainMenuButton.onClick.RemoveListener(OnMainMenu);
        if (quitButton != null) quitButton.onClick.RemoveListener(OnQuit);
        if (settingsButton != null) settingsButton.onClick.RemoveListener(OnSettings);
        if (session != null)
        {
            session.StateChanged -= Refresh;
            if (session.Settings != null) session.Settings.OpenChanged -= OnSettingsChanged;
        }
    }
    private void Refresh(MissionSessionState state)
    {
        if (escMenu != null) escMenu.SetActive(state == MissionSessionState.Paused && !session.IsSettingsOpen);
    }
    private void OnSettingsChanged(bool _) => Refresh(session.State);
    public void OnSettings() { if (session != null) session.OpenSettings(); }
    public void OnResume() { if (session != null) session.Resume(); }
    public void OnRestart() { if (session != null) session.RestartMission(); }
    public void OnMainMenu() { if (session != null) session.ReturnToMainMenu(); }
    public void OnQuit() { if (session != null) session.QuitGame(); }
}
