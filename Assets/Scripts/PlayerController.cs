using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public enum FacingDirection
    {
        left, right
    }

    [Header("References")]
    public Rigidbody2D body2D;

    [Header("Horizontal")]
    public float maxSpeed = 5f;
    public float accelerationTime = 0.25f;
    public float decelerationTime = 0.15f;

    [Header("Vertical")]
    public float apexHeight = 3f;
    public float apexTime = 0.5f;
    
    [Header("Air Control & Limits")]
    public float terminalHorizontal = 5f;
    public float terminalVertical = 15f;
    
    [Header("Jump Feel")]
    public float coyoteTime = 0.2f;
    public float jumpBufferTime = 0.1f;
    public float jumpCutMultiplier = 1.5f;

    [Header("Ground Checking")]
    public Vector2 groundCheckOffset = new (0f, -0.65f);
    public Vector2 groundCheckSize = new(0.5f, 0.1f);
    public LayerMask groundCheckMask;

    private float acceleration;
    private float deceleration;
    private Vector2 velocity;

    private float gravity;
    private float jumpVelocity;

    private FacingDirection facingDirection = FacingDirection.right;
    private bool isGrounded = false;
    
    // New Jump Mechanics
    private bool canJump = false;
    private float lastGroundedTime = -999f;
    private float lastJumpInputTime = -999f;
    private bool isJumpHeld = false;

    private Keyboard keyboard;

    void Start()
    {
        body2D.gravityScale = 0;

        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;

        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2);
        jumpVelocity = 2 * apexHeight / apexTime;
        
        keyboard = Keyboard.current;
    }

    void Update()
    {
        CheckForGround();

        Vector2 playerInput = new ();

        if (keyboard.aKey.isPressed)
        {
            playerInput.x += -1;
            facingDirection = FacingDirection.left;
        }

        if (keyboard.dKey.isPressed)
        {
            playerInput.x += 1;
            facingDirection = FacingDirection.right;
        }

        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            lastJumpInputTime = Time.time;
        }

        // Track if jump is held for variable height
        isJumpHeld = keyboard.spaceKey.isPressed;

        MovementUpdate(playerInput);
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        if (playerInput.x != 0)
        {
            velocity.x += acceleration * playerInput.x * Time.deltaTime;
            
            velocity.x = Mathf.Clamp(velocity.x, -terminalHorizontal, terminalHorizontal);
        }
        else
        {
            velocity.x = Mathf.MoveTowards(velocity.x, 0, deceleration * Time.deltaTime);
        }
    }

    private void FixedUpdate()
    {
        // Check if grounded AND for coyote time
        if (isGrounded || (Time.time - lastGroundedTime) < coyoteTime)
        {
            canJump = true;
        }
        else
        {
            canJump = false;
        }

        // If last jump is within buffer, can jump
        if ((Time.time - lastJumpInputTime) < jumpBufferTime && canJump)
        {
            velocity.y = jumpVelocity;
            canJump = false;
            lastJumpInputTime = -9999f; // Clear buffer using subtraction :P
            isGrounded = false;
        }

        if (!isGrounded)
        {
            velocity.y += gravity * Time.fixedDeltaTime;
            
            // If the player releases the jump button while moving up, increase gravity
            if (velocity.y > 0 && !isJumpHeld)
            {
                velocity.y += gravity * jumpCutMultiplier * Time.fixedDeltaTime;
            }
            
            velocity.y = Mathf.Clamp(velocity.y, -terminalVertical, float.MaxValue);
        }
        else
        {
            velocity.y = 0;
            lastGroundedTime = Time.time;
        }

        body2D.linearVelocity = velocity;
    }

    private void CheckForGround()
    {
        isGrounded = Physics2D.OverlapBox(
            transform.position + (Vector3)groundCheckOffset,
            groundCheckSize,
            0,
            groundCheckMask);
    }

    public bool IsWalking()
    {
        return velocity.x != 0;
    }

    public bool IsGrounded()
    {
        return isGrounded;
    }

    public FacingDirection GetFacingDirection()
    {
        return facingDirection;
    }

    public void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + (Vector3)groundCheckOffset, groundCheckSize);
    }
}