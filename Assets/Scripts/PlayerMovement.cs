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
    [SerializeField] Vector2 deathKnockback = new Vector2(3f, 5f);
    Vector2 _moveInput;
    Rigidbody2D _playerRigidBody;
    SpriteRenderer _playerSprite;
    Animator _playerAnimator;
    CapsuleCollider2D _playerCollider;
    BoxCollider2D _playerFeetCollider;
    bool isGrounded = true;
    float _groundTimer = 0f;
    bool isAlive = true;

    

    void Awake() {
        _playerRigidBody = GetComponent<Rigidbody2D>();
        _playerSprite = GetComponent<SpriteRenderer>();
        _playerAnimator = GetComponent<Animator>();
        _playerCollider = GetComponent<CapsuleCollider2D>();
        _playerFeetCollider = GetComponent<BoxCollider2D>();
    }
    void Start()
    {
        _playerRigidBody.gravityScale = gravityScale;
    }
    void Update()
    {
        if (!isAlive) return;
        Run();
        OnGround();
        OnClimbing();
        Die();
    }
    void OnMove(InputValue value)
    {
        if (!isAlive) return;
        _moveInput = value.Get<Vector2>();
        if(_moveInput.x != 0)
        {
           _playerAnimator.SetBool("isRunning",true); 
        }
        else
        {
           _playerAnimator.SetBool("isRunning",false); 
        }
        if(!_playerAnimator.GetBool("isClimbing"))
        {
            PlayerSpriteFlip(_moveInput);
        }
    }
    void Run()
    {
        Vector2 playerVelocity = new(_moveInput.x * playerSpeed,_playerRigidBody.linearVelocityY);
        _playerRigidBody.linearVelocity = playerVelocity;
    }
    void OnJump(InputValue value)
    {
        if (!isAlive) return;
        if(value.isPressed && isGrounded)
        {
            _playerRigidBody.linearVelocity += new Vector2(0f , jumpSpeed);
        }
    }

    void OnGround()
    {
        if ( IsTouching("Ground"))
        {
            isGrounded = true;
            _groundTimer = 0f;
        }
        else
        {
            _groundTimer+=Time.deltaTime;
            if(_groundTimer>coyoteTime){isGrounded = false;}
        }
    }
    
    void OnClimbing()
    {
        if (!IsTouching("Climbing"))
        {
            _playerAnimator.SetBool("isClimbing",false);
            _playerRigidBody.gravityScale = gravityScale;
            return;
        }
        bool playerHasVerticalSpeed = Mathf.Abs(_playerRigidBody.linearVelocityY)> 0.01f;
        Vector2 climbingVelocity = new(_playerRigidBody.linearVelocityX, _moveInput.y * climbingSpeed);
        _playerRigidBody.linearVelocity = climbingVelocity;    
        _playerRigidBody.gravityScale=0f;
        _playerAnimator.SetBool("isClimbing",playerHasVerticalSpeed);
        _playerAnimator.SetBool("isRunning",!playerHasVerticalSpeed && _moveInput.x != 0);
    }
    void PlayerSpriteFlip(Vector2 moveInput)
    {
        if (moveInput.x < 0)
        {
            _playerSprite.flipX = true;
        }
        else if (moveInput.x > 0)
        {
            _playerSprite.flipX = false;
        }
    }
    bool IsTouching(string layerName) 
    {
        return _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(layerName));
    }
    public void Die()
    {
        if(IsTouching("Enemy"))
        {
        isAlive = false;
        _playerAnimator.SetTrigger("Death");
        _playerRigidBody.linearVelocity = deathKnockback;
        }
    }
}
