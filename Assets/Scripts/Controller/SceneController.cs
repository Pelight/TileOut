using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    CanvasController canvasController;

    void Start()
    {
        canvasController = FindFirstObjectByType<CanvasController>();
    }

    public void StartPlay()
    {
        SceneManager.LoadScene("Level 1");
    }
    public void ExitGame()
    {
        Application.Quit();
    }
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        canvasController.UnfreezeTime();
    }
}
