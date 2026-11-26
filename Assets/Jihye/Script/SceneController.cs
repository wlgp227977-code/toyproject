using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public void StartGame()
    {
        if (!Application.CanStreamedLevelBeLoaded("Equipment Scene"))
        { Debug.LogError("Equipment Scene not in build", this); return; }
        LoadoutSelection.ClearSession();
        Time.timeScale = 1f;
        SceneManager.LoadScene("Equipment Scene");
    }
    public void ExitGame()
    {
        Application.Quit();
    }
}
