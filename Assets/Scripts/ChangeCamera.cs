using Unity.Cinemachine;
using UnityEngine;

public class ChangeCamera : MonoBehaviour
{
    [SerializeField]CinemachineCamera spikeCamera;
    BoxCollider2D cameraChangeCollider;
    void Awake()
    {
        cameraChangeCollider = GetComponent<BoxCollider2D>();
    }
    void OnTriggerEnter2D(Collider2D other) {
        if(other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            spikeCamera.gameObject.SetActive(true);
        }
    }
    void OnTriggerExit2D(Collider2D other){
        if(other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            spikeCamera.gameObject.SetActive(false);
        }
    }

    
}
