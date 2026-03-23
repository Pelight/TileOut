using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class GameController : MonoBehaviour
{
    [SerializeField] float death_delay = 1.5f;
    [SerializeField] TextMeshProUGUI livesCountText;
    [SerializeField] TextMeshProUGUI coinsCountText;
    Count count;

    void Start() {
        count = FindFirstObjectByType<Count>();
        StartGame();
    }
    void ResetLevel(){
        count.SetPlayerLives(count.GetPlayerLives() - 1);
        ChangeText(livesCountText, count.GetPlayerLives());
        count.SetCoinsCollected(0);
        ChangeText(coinsCountText, count.GetCoinSaved());
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void TakeDamage()
    {
        StartCoroutine(ProcessPlayerDeath());
    }
    IEnumerator ProcessPlayerDeath()
    {
        yield return new WaitForSecondsRealtime(death_delay);
        if (count.GetPlayerLives() > 1)
        {   
            ResetLevel();
        }
        else
        {
            ResetGame();
        }
    }
    void ResetGame()
    {
        count.ResetCoin();
        Destroy(count.gameObject);
        SceneManager.LoadScene("StartMenu");
    }
    public void CoinPickup(int coinValue)
    {
        count.SetCoinsCollected(count.GetCoinsCollected() + coinValue);
        ChangeText(coinsCountText, count.GetCoinSaved() + count.GetCoinsCollected());
    }    
    public void LevelComplete()
    {
        count.SaveCoin();
        ChangeText(coinsCountText, count.GetCoinSaved());
    }    
    void ChangeText(TextMeshProUGUI text,int value)
    {
        text.text = $"{value}";
    }
    void StartGame()
    {
        ChangeText(livesCountText, count.GetPlayerLives());
        ChangeText(coinsCountText, count.GetCoinSaved());
    }
}
