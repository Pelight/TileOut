using UnityEngine;

public class CanvasController : MonoBehaviour
{
    [SerializeField] Canvas uiCanvas;
    [SerializeField] Canvas settingsCanvas;
    PlayerMovement playerMovement;
    void Start()
    {
        playerMovement = FindFirstObjectByType<PlayerMovement>();
        uiCanvas.gameObject.SetActive(true);
        settingsCanvas.gameObject.SetActive(false);
    }
    public void OnClickSettings()
    {
        uiCanvas.gameObject.SetActive(false);
        settingsCanvas.gameObject.SetActive(true);
        FreezeTime();
    }
    public void OnClickContinue()
    {
        uiCanvas.gameObject.SetActive(true);
        settingsCanvas.gameObject.SetActive(false);
        UnfreezeTime();
    }
    public void FreezeTime()
    {
        Time.timeScale = 0f;
        playerMovement.SetControl(false);
    }
    public void UnfreezeTime()
    {
        Time.timeScale = 1f;
        playerMovement.SetControl(true);
    }
}
