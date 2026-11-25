using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MissionDiscUI : MonoBehaviour
{
    [SerializeField] private GameObject missionDiscUI;
    [SerializeField] private Button startButton;
    [SerializeField] private Button backButton;

    private void Awake()
    {
        startButton.onClick.AddListener(OnStart);
        backButton.onClick.AddListener(OnBack);
    }
    private void OnStart()
    {
        missionDiscUI.SetActive(false);
        Time.timeScale = 1f;
    }
    private void OnBack()
    {
        SceneManager.LoadScene("Equipment Scene");
        Time.timeScale = 1f;
    }
}
