using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("Equipment Scene");
    }
    public void ExitGame()
    {
        Application.Quit();
    }
}
    
