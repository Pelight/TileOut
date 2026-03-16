using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 1f;
    Rigidbody2D _slimeRigidBody;
    void Start()
    {
        _slimeRigidBody = GetComponent<Rigidbody2D>();
    } 

    // Update is called once per frame
    void Update()
    {
        _slimeRigidBody.linearVelocity = new(moveSpeed,0f);
    }
    void OnTriggerExit2D(Collider2D other) 
    {
        if(other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            moveSpeed = - moveSpeed;
            FlipEnemyDirection();
        }
    } 
    void OnTriggerEnter2D(Collider2D other) {
        if(other.gameObject.layer == LayerMask.NameToLayer("Hazard"))
        {
            moveSpeed = - moveSpeed;
            FlipEnemyDirection();
        }
    }
    void FlipEnemyDirection() 
    {
        transform.localScale = new(-Mathf.Sign(_slimeRigidBody.linearVelocityX),1f);
    }
}
