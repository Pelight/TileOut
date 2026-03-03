using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float playerSpeed = 10f;
    [SerializeField] float jumpSpeed = 5f;
    [SerializeField] float coyoteTime = 0.15f;
    [SerializeField] float climbingSpeed = 5f;
    [SerializeField] float gravityScale = 4f;
    Vector2 _moveInput;
    Rigidbody2D _playerRigidBody;
    SpriteRenderer _playerSprite;
    Animator _playerAnimator;
    CapsuleCollider2D _playerCollider;
    bool isGrounded = true;
    float _groundTimer = 0f;

    

    void Awake() {
        _playerRigidBody = GetComponent<Rigidbody2D>();
        _playerSprite = GetComponent<SpriteRenderer>();
        _playerAnimator = GetComponent<Animator>();
        _playerCollider = GetComponent<CapsuleCollider2D>();
    }
    void Start()
    {
        _playerRigidBody.gravityScale = gravityScale;
    }
    void Update()
    {
        Run();
        OnGround();
        OnClimbing();
    }
    void OnMove(InputValue value)
    {
        _moveInput = value.Get<Vector2>();
        PlayerSpriteFlip(_moveInput);
        if(_moveInput.x != 0)
        {
           _playerAnimator.SetBool("isRunning",true); 
        }
        else
        {
           _playerAnimator.SetBool("isRunning",false); 
        }
        
    }
    void Run()
    {
        Vector2 playerVelocity = new(_moveInput.x * playerSpeed,_playerRigidBody.linearVelocityY);
        _playerRigidBody.linearVelocity = playerVelocity;
    }
    void OnJump(InputValue value)
    {
        if(value.isPressed && isGrounded)
        {
            _playerRigidBody.linearVelocity += new Vector2(0f , jumpSpeed);
        }
        
              
        
    }
    
    void OnGround()
    {
        if ( IsTouching("Ground") || IsTouching("Climbing") )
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
    bool IsTouching(string layerName)
    {
        return _playerCollider.IsTouchingLayers(LayerMask.GetMask(layerName));
    }
    void OnClimbing()
    {
        if (!_playerCollider.IsTouchingLayers(LayerMask.GetMask("Climbing")))
        {
            _playerAnimator.SetBool("isClimbing",false);
            _playerRigidBody.gravityScale = gravityScale;
            return;
        }
        if(!Mathf.Approximately(_moveInput.y,0f))
        {bool playerHasVerticalSpeed = Mathf.Abs(_playerRigidBody.linearVelocityY)> Mathf.Epsilon;
        Vector2 climbingVelocity = new(_playerRigidBody.linearVelocityX, _moveInput.y * climbingSpeed);
        _playerRigidBody.linearVelocity = climbingVelocity;    
        _playerRigidBody.gravityScale=0f;
        _playerAnimator.SetBool("isClimbing",playerHasVerticalSpeed);}
        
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
}
