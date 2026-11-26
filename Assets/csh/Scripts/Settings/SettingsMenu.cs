using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// Same prefab in lobby and mission. Only the visual child is hidden.
[DisallowMultipleComponent]
public sealed class SettingsMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Text sensitivityText;
    [SerializeField] private TMP_Text volumeText;
    [SerializeField] private Button backButton;
    [SerializeField] private Button resetButton;
    [Tooltip("Enable in lobby only. MissionSessionController owns ESC in mission.")]
    [SerializeField] private bool closeWithEscape;
    [Tooltip("Optional lobby menu visual panel; must not contain this controller.")]
    [SerializeField] private GameObject coveredPanel;
    public bool IsOpen { get; private set; }
    public event Action<bool> OpenChanged;
    private bool coveredWasActive;

    private void Awake()
    {
        if (panel == null || transform == panel.transform || transform.IsChildOf(panel.transform) ||
            sensitivitySlider == null || volumeSlider == null || backButton == null ||
            (coveredPanel != null && (coveredPanel == panel || transform == coveredPanel.transform || transform.IsChildOf(coveredPanel.transform))))
        {
            Debug.LogError("SettingsMenu: assign child panel, sliders and Back; keep controller outside hidden panels.", this);
            enabled = false;
            return;
        }
        sensitivitySlider.wholeNumbers = true;
        sensitivitySlider.minValue = GameSettings.MinSensitivity * 100f;
        sensitivitySlider.maxValue = GameSettings.MaxSensitivity * 100f;
        volumeSlider.wholeNumbers = true;
        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 100f;
        panel.SetActive(false);
    }
    private void OnEnable()
    {
        sensitivitySlider.onValueChanged.AddListener(OnSensitivity);
        volumeSlider.onValueChanged.AddListener(OnVolume);
        backButton.onClick.AddListener(Close);
        if (resetButton != null) resetButton.onClick.AddListener(ResetDefaults);
    }
    private void OnDisable()
    {
        if (sensitivitySlider != null) sensitivitySlider.onValueChanged.RemoveListener(OnSensitivity);
        if (volumeSlider != null) volumeSlider.onValueChanged.RemoveListener(OnVolume);
        if (backButton != null) backButton.onClick.RemoveListener(Close);
        if (resetButton != null) resetButton.onClick.RemoveListener(ResetDefaults);
        if (IsOpen) Close();
    }
    private void Update()
    {
        if (closeWithEscape && IsOpen && Input.GetKeyDown(KeyCode.Escape)) Close();
    }
    public void Open()
    {
        if (!isActiveAndEnabled || IsOpen) return;
        Refresh();
        IsOpen = true;
        if (coveredPanel != null) { coveredWasActive = coveredPanel.activeSelf; coveredPanel.SetActive(false); }
        panel.SetActive(true);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(backButton.gameObject);
        OpenChanged?.Invoke(true);
    }
    public void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        GameSettings.Save();
        if (panel != null) panel.SetActive(false);
        if (coveredPanel != null) coveredPanel.SetActive(coveredWasActive);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        OpenChanged?.Invoke(false);
    }
    public void ResetDefaults()
    {
        GameSettings.ResetDefaults();
        Refresh();
    }
    private void OnSensitivity(float percent)
    {
        GameSettings.SetSensitivity(percent / 100f);
        RefreshLabels();
    }
    private void OnVolume(float percent)
    {
        GameSettings.SetVolume(percent / 100f);
        RefreshLabels();
    }
    private void Refresh()
    {
        sensitivitySlider.SetValueWithoutNotify(Mathf.Round(GameSettings.SensitivityMultiplier * 100f));
        volumeSlider.SetValueWithoutNotify(Mathf.Round(GameSettings.MasterVolume * 100f));
        RefreshLabels();
    }
    private void RefreshLabels()
    {
        if (sensitivityText != null) sensitivityText.text = Mathf.RoundToInt(GameSettings.SensitivityMultiplier * 100f) + "%";
        if (volumeText != null) volumeText.text = Mathf.RoundToInt(GameSettings.MasterVolume * 100f) + "%";
    }
    private void OnApplicationPause(bool paused) { if (paused) GameSettings.Save(); }
    private void OnApplicationQuit() => GameSettings.Save();
}
