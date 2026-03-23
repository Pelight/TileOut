using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] AudioClip coinPickupSFX;
    [SerializeField] float volume = 1f;
    [SerializeField] int coinValue = 1;
    GameController gameController;
    bool isCollected = false;
    void Start()
    {
        gameController = FindFirstObjectByType<GameController>();
    }
    void OnTriggerEnter2D(Collider2D other){
        if(isCollected) return;
        AudioSource.PlayClipAtPoint(coinPickupSFX,Camera.main.transform.position, volume);
        gameController.CoinPickup(coinValue);
        Destroy(gameObject);
        isCollected = true;
    }
}
