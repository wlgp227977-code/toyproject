using System;
using UnityEngine;

// Keep this scene-local object active even while the HUD is hidden.
[DisallowMultipleComponent]
public sealed class MissionTimer : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    public float ElapsedSeconds { get; private set; }
    public int WholeSeconds => Mathf.FloorToInt(ElapsedSeconds);
    public event Action<int> SecondsChanged;
    private int lastSeconds = -1;

    private void Start()
    {
        if (gameManager == null) gameManager = GameManager.Instance;
        if (gameManager == null) Debug.LogError("MissionTimer: assign GameManager.", this);
        Publish();
    }
    private void Update()
    {
        if (gameManager == null) return;
        switch (gameManager.State)
        {
            case GameManager.MissionState.Briefing:
                ElapsedSeconds = 0f;
                break;
            case GameManager.MissionState.Capture:
            case GameManager.MissionState.Extract:
                // Session pauses using Time.timeScale = 0. Never use unscaledDeltaTime here.
                ElapsedSeconds += Time.deltaTime;
                break;
        }
        Publish();
    }
    private void Publish()
    {
        int seconds = WholeSeconds;
        if (seconds == lastSeconds) return;
        lastSeconds = seconds;
        SecondsChanged?.Invoke(seconds);
    }
}
