using UnityEngine;

public class Count : MonoBehaviour
{
    
    [SerializeField] int playerLives = 3;
    private int coinsCollected = 0;
    private int coinSaved = 0;
    private void Awake() {
        int numCounts = FindObjectsByType<Count>(FindObjectsSortMode.None).Length;
        print(numCounts);
        if (numCounts > 1)
        {
            print("Destroyed");
            Destroy(gameObject);
        }
        else
        {
            print("Dont Destroyed");
            DontDestroyOnLoad(gameObject);
        }
    }
    public int GetPlayerLives()
    {
        return playerLives;
    }
    public int GetCoinsCollected()
    {
        return coinsCollected;
    }
    public int GetCoinSaved()
    {
        return coinSaved;
    }
    public void SetPlayerLives(int lives)
    {
        playerLives = lives;
    }
    public void SetCoinsCollected(int coins)
    {
        coinsCollected = coins;
    }
    public void SaveCoin()
    {
        coinSaved += coinsCollected;
        coinsCollected = 0;
        print("Saved coins " + coinSaved);
    }
    public void ResetCoin()
    {
        coinsCollected = 0;
        coinSaved = 0;
    }
}
