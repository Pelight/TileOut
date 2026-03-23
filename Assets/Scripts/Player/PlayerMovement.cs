using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float playerSpeed = 10f;
    [SerializeField] float jumpSpeed = 5f;
    [SerializeField] float coyoteTime = 0.15f;
    [SerializeField] float climbingSpeed = 5f;
    [SerializeField] float gravityScale = 4f;
    [SerializeField] Vector2 deathKnockback;
    [SerializeField] GameObject projectile;
    [SerializeField] Transform projectileSpawner;
    [SerializeField] bool isAlive = true;
    CanvasController canvasController;
    Vector2 moveInput;
    float jumpInput;
    Rigidbody2D playerRigidBody;
    Animator playerAnimator;
    CapsuleCollider2D playerCollider;
    BoxCollider2D playerFeetCollider;
    bool isGrounded = true;
    float groundTimer = 0f;
    private bool canControl = true;
    
    void Start() {
        
        canvasController = FindFirstObjectByType<CanvasController>();
        playerRigidBody = GetComponent<Rigidbody2D>();
        playerAnimator = GetComponent<Animator>();
        playerCollider = GetComponent<CapsuleCollider2D>();
        playerFeetCollider = GetComponent<BoxCollider2D>();
        playerRigidBody.gravityScale = gravityScale;
    }
    void Update()
    {
        if (!isAlive || !canControl) return;
        var jumpInputReleaseKB = InputSystem.GetDevice<Keyboard>().spaceKey.wasReleasedThisFrame;
        var jumpInputReleaseGP = InputSystem.GetDevice<Gamepad>().buttonSouth.wasReleasedThisFrame;
        if((jumpInputReleaseGP || jumpInputReleaseKB) && playerRigidBody.linearVelocity.y > 0)
        {
            playerRigidBody.linearVelocity = new Vector2(playerRigidBody.linearVelocityX, playerRigidBody.linearVelocityY * 0.5f);
        }
        Run();
        OnGround();
        OnClimbing();
        Die();
        if(!playerAnimator.GetBool("isClimbing"))
        {
           PlayerSpriteFlip(); 
        }
    }
    void OnMove(InputValue value)
    {
        if (!isAlive || !canControl) return;
        moveInput = value.Get<Vector2>();
        if(moveInput.x != 0)
        {
           playerAnimator.SetBool("isRunning",true); 
        }
        else
        {
           playerAnimator.SetBool("isRunning",false); 
        }
        
    }
    void OnMenu()
    {
        canvasController.OnClickSettings();
    }
    void Run()
    {
        Vector2 playerVelocity = new(moveInput.x * playerSpeed,playerRigidBody.linearVelocityY);
        playerRigidBody.linearVelocity = playerVelocity;
    }
    void OnJump(InputValue value)
    {
        if (!isAlive || !canControl) return;
        jumpInput = value.Get<float>();
        if(value.isPressed && isGrounded)
        {
            playerRigidBody.AddForce(new Vector2(0f, jumpSpeed), ForceMode2D.Impulse);
        }
    }

    void OnGround()
    {
        if (playerFeetCollider.IsTouchingLayers(LayerMask.GetMask("Ground")))
        {
            isGrounded = true;
            groundTimer = 0f;
        }
        else
        {
            groundTimer+=Time.deltaTime;
            if(groundTimer>coyoteTime){isGrounded = false;}
        }
    }
    
    void OnClimbing()
    {
        if (!IsTouchingBody("Climbing"))
        {
            playerAnimator.SetBool("isClimbing",false);
            playerRigidBody.gravityScale = gravityScale;
            return;
        }
        bool playerHasVerticalSpeed = Mathf.Abs(playerRigidBody.linearVelocityY)> 0.01f;
        Vector2 climbingVelocity = new(playerRigidBody.linearVelocityX, moveInput.y * climbingSpeed);
        playerRigidBody.linearVelocity = climbingVelocity;    
        playerRigidBody.gravityScale=0f;
        playerAnimator.SetBool("isClimbing",playerHasVerticalSpeed);
        playerAnimator.SetBool("isRunning",!playerHasVerticalSpeed && moveInput.x != 0);
    }
    void OnAttack(InputValue value)
    {
        if (!isAlive || !canControl) return;
        if(playerAnimator.GetBool("isClimbing")) return;
        playerAnimator.SetTrigger("Attacking");
        Instantiate(projectile, projectileSpawner.position, transform.rotation);
    }
    void PlayerSpriteFlip()
    {
        bool playerHasHorizontalSpeed = Mathf.Abs(playerRigidBody.linearVelocityX) > 0.01;
        if (playerHasHorizontalSpeed)
        {
            transform.localScale = new Vector2 (Mathf.Sign(playerRigidBody.linearVelocityX), 1f);
        }

    }
    bool IsTouchingBody(string layerName) 
    {
        return playerCollider.IsTouchingLayers(LayerMask.GetMask(layerName));
    }
    public void Die()
    {
        if(IsTouchingBody("Enemy") || IsTouchingBody("Hazard"))
        {
            isAlive = false;
            playerAnimator.SetTrigger("Death");
            playerRigidBody.AddForce(deathKnockback, ForceMode2D.Impulse);
            playerRigidBody.linearVelocity = new Vector2(0f, 0f);
            FindFirstObjectByType<GameController>().TakeDamage();
        }
    }
    public void SetControl(bool control)
    {
        canControl = control;
    }
}
