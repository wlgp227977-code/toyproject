using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("CheckpointRelay");
    }
    public void ExitGame()
    {
        Application.Quit();
    }
}
    
