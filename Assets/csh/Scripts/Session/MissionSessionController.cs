using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum MissionSessionState { Briefing, Playing, Paused }

// Scene-local authority for mission menu state; never persisted between scenes.
[DisallowMultipleComponent]
[DefaultExecutionOrder(-1000)]
public sealed class MissionSessionController : MonoBehaviour
{
    [Header("Player (scene instance)")]
    [SerializeField] private Transform playerRoot;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerQuickSlot quickSlot;
    [SerializeField] private PlayerInteractor interactor;
    [Header("Shared settings menu (mission instance)")]
    [SerializeField] private SettingsMenu settingsMenu;
    [Header("Scene navigation")]
    [SerializeField] private string equipmentSceneName = "Equipment Scene";
    [SerializeField] private string mainMenuSceneName = "Edit Scene";
    [SerializeField] private KeyCode pauseKey = KeyCode.Escape;

    public MissionSessionState State { get; private set; } = MissionSessionState.Briefing;
    public SettingsMenu Settings => settingsMenu;
    public bool IsSettingsOpen => settingsMenu != null && settingsMenu.IsOpen;
    public bool IsTransitioning { get; private set; }
    public bool IsPlaying => State == MissionSessionState.Playing && !IsTransitioning;
    public event Action<MissionSessionState> StateChanged;
    private int resumeFrame = -1;
    private bool inputReleased;

    private void Awake()
    {
        ResolvePlayer();
        // Freeze before any gameplay Start methods (e.g. enemy spawners).
        ApplyState();
    }
    private void Start()
    {
        // Repeat after all player Awake methods have initialized their dependencies.
        ApplyState();
    }
    private void ResolvePlayer()
    {
        if (playerRoot != null)
        {
            if (playerController == null) playerController = playerRoot.GetComponentInChildren<PlayerController>(true);
            if (quickSlot == null) quickSlot = playerRoot.GetComponentInChildren<PlayerQuickSlot>(true);
            if (interactor == null) interactor = playerRoot.GetComponentInChildren<PlayerInteractor>(true);
        }
        if (playerController == null || quickSlot == null || interactor == null)
            Debug.LogError("MissionSession: assign PlayerRoot / PlayerController / PlayerQuickSlot / PlayerInteractor.", this);
    }
    private void Update()
    {
        if (IsTransitioning) return;
        // Ignore the menu interaction frame; latch any held fire before restoring input.
        if (IsPlaying && !inputReleased && Time.frameCount > resumeFrame)
        {
            SetPlayerInput(false);
            SetPlayerInput(true);
            inputReleased = true;
        }
        if (!Input.GetKeyDown(pauseKey)) return;
        if (State == MissionSessionState.Playing) Pause();
        else if (State == MissionSessionState.Paused)
        {
            if (IsSettingsOpen) settingsMenu.Close();
            else Resume();
        }
        // ESC does not bypass briefing.
    }
    private void LateUpdate()
    {
        // PlayerLook.Start also writes cursor state. Correct it after all Start methods.
        if (!IsTransitioning) ApplyCursor();
    }
    public void BeginMission()
    {
        if (!IsTransitioning && State == MissionSessionState.Briefing) ChangeState(MissionSessionState.Playing);
    }
    public void Pause()
    {
        if (!IsTransitioning && State == MissionSessionState.Playing) ChangeState(MissionSessionState.Paused);
    }
    public void Resume()
    {
        if (!IsTransitioning && State == MissionSessionState.Paused && !IsSettingsOpen) ChangeState(MissionSessionState.Playing);
    }
    public void OpenSettings()
    {
        if (State != MissionSessionState.Paused || IsTransitioning) return;
        if (settingsMenu != null) settingsMenu.Open();
        else Debug.LogError("MissionSession: assign SettingsMenu.", this);
    }
    private void ChangeState(MissionSessionState next)
    {
        State = next;
        ApplyState();
        StateChanged?.Invoke(State);
    }
    private void ApplyState()
    {
        inputReleased = false;
        resumeFrame = Time.frameCount;
        SetPlayerInput(false);
        Time.timeScale = IsPlaying ? 1f : 0f;
        ApplyCursor();
    }
    private void SetPlayerInput(bool value)
    {
        if (playerController != null) playerController.SetInputEnabled(value);
        if (quickSlot != null) quickSlot.SetInputEnabled(value);
        if (interactor != null) interactor.SetInputEnabled(value);
    }
    private void ApplyCursor()
    {
        CursorLockMode desiredLock = IsPlaying ? CursorLockMode.Locked : CursorLockMode.None;
        if (Cursor.lockState != desiredLock) Cursor.lockState = desiredLock;
        if (Cursor.visible == IsPlaying) Cursor.visible = !IsPlaying;
    }
    public void BackToEquipment()
    {
        if (State == MissionSessionState.Briefing && !IsTransitioning) Navigate(equipmentSceneName);
    }
    public void RestartMission()
    {
        if (State != MissionSessionState.Paused || IsTransitioning || IsSettingsOpen) return;
        int index = SceneManager.GetActiveScene().buildIndex;
        if (index < 0 || !Application.CanStreamedLevelBeLoaded(index))
        { Debug.LogError("MissionSession: current scene is not in Build Profiles Scene List.", this); return; }
        Load(() => SceneManager.LoadScene(index));
    }
    public void ReturnToMainMenu()
    {
        if (State == MissionSessionState.Paused && !IsTransitioning && !IsSettingsOpen) Navigate(mainMenuSceneName);
    }
    public void QuitGame()
    {
        if (State == MissionSessionState.Paused && !IsTransitioning && !IsSettingsOpen) { GameSettings.Save(); Application.Quit(); }
    }
    private void Navigate(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
        { Debug.LogError("MissionSession: scene not in build: " + sceneName, this); return; }
        Load(() => SceneManager.LoadScene(sceneName));
    }
    private void Load(Action loadScene)
    {
        GameSettings.Save();
        IsTransitioning = true;
        SetPlayerInput(false);
        ApplyCursor();
        // Global timeScale is not reset automatically by a scene load.
        Time.timeScale = 1f;
        try { loadScene(); }
        catch (Exception ex)
        {
            IsTransitioning = false;
            ApplyState();
            Debug.LogException(ex, this);
        }
    }
}
