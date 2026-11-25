using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EquipmentSelectButtons : MonoBehaviour
{
    [Header("버튼")]
    [SerializeField] Button backButton;
    [SerializeField] Button nextButton;

    [SerializeField] string startSceneName = "Edit Scene";
    [SerializeField] string playSceneName = "CheckpointRelay 1";

    private void Awake()
    {
        backButton.onClick.AddListener(OnBack);
        nextButton.onClick.AddListener(OnNext);
    }

    private void OnBack()
    {
        SceneManager.LoadScene(startSceneName);
    }
    private void OnNext()
    {
        SceneManager.LoadScene(playSceneName);
    }
}
