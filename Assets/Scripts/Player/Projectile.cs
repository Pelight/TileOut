using Unity.VisualScripting;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] float projectileSpeedX = 3f;
    [SerializeField] float projectileSpeedY = 0.5f;
    float gravity = 9.81f;                 
    Rigidbody2D projectileRigidBody;
    PlayerMovement player;
    float xSpeed;
    float ySpeed;
    float time = 0f;

    void Awake() 
    {
        player = FindFirstObjectByType<PlayerMovement>();
        projectileRigidBody = GetComponent<Rigidbody2D>();
        xSpeed = player.transform.localScale.x * projectileSpeedX;
        ySpeed = projectileSpeedY;
    }
    
    void Update()
    {
        time += Time.deltaTime;
        CalculateSpeed(time);
        float angle = Mathf.Atan2(projectileRigidBody.linearVelocity.y, projectileRigidBody.linearVelocity.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
        
    }
    void OnTriggerEnter2D(Collider2D other) 
    {
        if(other.tag == "Enemy")
        {
            Destroy(other.gameObject);
        }
        Destroy(this.gameObject);
    }
    void CalculateSpeed(float time)
    {
        ySpeed -= gravity * Time.deltaTime;
        projectileRigidBody.linearVelocity = new(xSpeed , ySpeed);
    }
    

    
}
