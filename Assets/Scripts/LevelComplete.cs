using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelComplete : MonoBehaviour
{
    [SerializeField] int finish_level_delay = 2;
    [SerializeField]GameObject winText;
    GameController gameController;
    void Start()
    {
        gameController = FindFirstObjectByType<GameController>();
    }
    
    void OnTriggerEnter2D(Collider2D other) {
        winText.SetActive(true);
        StartCoroutine(StartNextLevel());
    }
    
    IEnumerator StartNextLevel()
    {
        yield return new WaitForSecondsRealtime(finish_level_delay);
        var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        var nextSceneIndex = currentSceneIndex + 1;
        if(nextSceneIndex == SceneManager.sceneCountInBuildSettings)
        {
            nextSceneIndex = 0;
        }
        gameController.LevelComplete();
        winText.SetActive(false);
        SceneManager.LoadScene(nextSceneIndex);
    }
}
