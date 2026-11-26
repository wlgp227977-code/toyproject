using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EquipmentSelectButtons : MonoBehaviour
{
    [SerializeField] Button backButton;
    [SerializeField] Button nextButton;
    [SerializeField] string startSceneName = "Edit Scene";
    [SerializeField] string playSceneName = "CheckpointRelay 1";
    [SerializeField] LoadoutUIController loadout;
    private void Awake()
    {
        if (backButton != null) backButton.onClick.AddListener(OnBack);
        if (nextButton != null) nextButton.onClick.AddListener(OnNext);
    }
    private void OnDestroy()
    {
        if (backButton != null) backButton.onClick.RemoveListener(OnBack);
        if (nextButton != null) nextButton.onClick.RemoveListener(OnNext);
    }
    private void OnBack()
    {
        if (!Application.CanStreamedLevelBeLoaded(startSceneName)) { Debug.LogError("Scene not in build: " + startSceneName, this); return; }
        Time.timeScale = 1f;
        SceneManager.LoadScene(startSceneName);
    }
    private void OnNext()
    {
        Debug.Log($"Load Scene: [{playSceneName}]", this);

        Debug.Log(
            $"Can Load Scene: " +
            Application.CanStreamedLevelBeLoaded(playSceneName),
            this
        );
        if (!Application.CanStreamedLevelBeLoaded(playSceneName)) { Debug.LogError("Scene not in build: " + playSceneName, this); return; }
        if (loadout == null) loadout = FindFirstObjectByType<LoadoutUIController>();
        if (loadout == null) { Debug.LogError("LoadoutUIController missing", this); return; }
        if (!loadout.TryCommit()) return;
        Time.timeScale = 1f;
        SceneManager.LoadScene(playSceneName);
    }
}
