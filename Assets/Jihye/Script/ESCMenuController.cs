using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ESCMenuController : MonoBehaviour
{
    [SerializeField] private GameObject escMenu;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;

    private void Awake()
    {
        resumeButton.onClick.AddListener(OnResume);
        restartButton.onClick.AddListener(OnRestart);
        mainMenuButton.onClick.AddListener(OnMainMenu);
        quitButton.onClick.AddListener(OnQuit);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            escMenu.SetActive(!escMenu.activeSelf);
            Time.timeScale = escMenu.activeSelf ? 0f : 1f;
        }
    }

    private void OnResume()
    {
        escMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    private void OnRestart()
    {
        SceneManager.LoadScene("CheckpointRelay");
        Time.timeScale = 1f;
    }

    private void OnMainMenu()
    {
        SceneManager.LoadScene("Edit Scene");
        Time.timeScale = 1f;
    }

    private void OnQuit()
    {
        Application.Quit();
    }
}
