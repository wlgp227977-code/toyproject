using UnityEngine;
using UnityEngine.UI;

public class MissionDiscUI : MonoBehaviour
{
    // Keep original serialized field names for existing scene / prefab references.
    [SerializeField] private GameObject missionDiscUI;
    [SerializeField] private Button startButton;
    [SerializeField] private Button backButton;
    [SerializeField] private MissionSessionController session;

    private void Awake()
    {
        if (session == null) session = FindFirstObjectByType<MissionSessionController>();
        if (missionDiscUI == null || transform == missionDiscUI.transform || transform.IsChildOf(missionDiscUI.transform) ||
            (session != null && (session.transform == missionDiscUI.transform || session.transform.IsChildOf(missionDiscUI.transform))))
        { Debug.LogError("MissionDiscUI: assign a panel child; controller and session must remain outside it.", this); enabled = false; return; }
        if (session == null) { Debug.LogError("MissionDiscUI: assign MissionSessionController.", this); enabled = false; }
    }
    private void OnEnable()
    {
        if (session == null) return;
        if (startButton != null) startButton.onClick.AddListener(OnStart);
        if (backButton != null) backButton.onClick.AddListener(OnBack);
        session.StateChanged += Refresh;
        Refresh(session.State);
    }
    private void OnDisable()
    {
        if (startButton != null) startButton.onClick.RemoveListener(OnStart);
        if (backButton != null) backButton.onClick.RemoveListener(OnBack);
        if (session != null) session.StateChanged -= Refresh;
    }
    private void Refresh(MissionSessionState state)
    {
        if (missionDiscUI != null) missionDiscUI.SetActive(state == MissionSessionState.Briefing);
    }
    public void OnStart() { if (session != null) session.BeginMission(); }
    public void OnBack() { if (session != null) session.BackToEquipment(); }
}
