using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float acceleration = 80f;
    [SerializeField] private float deceleration = 60f;

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 3.5f;
    [SerializeField] private float gravity = -40f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.1f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private float moveInput;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private bool isGrounded;

    // Exposed for CharacterAbilities
    public bool IsGrounded => isGrounded;
    public float Gravity => gravity;
    public float MoveInput => moveInput;
    public bool LockHorizontalControl { get; set; }

    private float horizontalSuppressTimer;

    public void SuppressHorizontalInput(float seconds)
    {
        horizontalSuppressTimer = seconds;
    }
    // End of Exposed CharacterAbilities

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f; // we apply gravity ourselves
        rb.freezeRotation = true;
    }

    private void Update()
    {
        var kb = Keyboard.current;
        var pad = Gamepad.current;

        // Horizontal input: A/D, arrows, or left stick / d-pad
        moveInput = 0f;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveInput -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInput += 1f;
        }
        if (pad != null)
        {
            float stick = pad.leftStick.ReadValue().x;
            if (Mathf.Abs(stick) > 0.2f) moveInput += stick;   // deadzone
            if (pad.dpad.left.isPressed) moveInput -= 1f;
            if (pad.dpad.right.isPressed) moveInput += 1f;
        }
        moveInput = Mathf.Clamp(moveInput, -1f, 1f);

        if (horizontalSuppressTimer > 0f)
        {
            horizontalSuppressTimer -= Time.deltaTime;
            moveInput = 0f;
        }

        // Ground check
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        coyoteTimer = isGrounded ? coyoteTime : coyoteTimer - Time.deltaTime;

        // Jump buffer
        bool jumpPressed = false;
        if (kb != null)
        {
            jumpPressed |= kb.spaceKey.wasPressedThisFrame
                        || kb.wKey.wasPressedThisFrame
                        || kb.upArrowKey.wasPressedThisFrame;
        }
        if (pad != null)
        {
            jumpPressed |= pad.buttonSouth.wasPressedThisFrame; // A / Cross
        }

        if (jumpPressed)
            jumpBufferTimer = jumpBufferTime;
        else
            jumpBufferTimer -= Time.deltaTime;

        // Jump
        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            Jump();
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
        }
    }

    // Kept as a public entry point for SendMessage / PlayerInput events.
    // It only feeds the buffer; Update() does the actual jump.
    public void OnJump()
    {
        jumpBufferTimer = jumpBufferTime;
    }

    private void FixedUpdate()
    {
        if (!LockHorizontalControl)
        {
            float targetSpeed = moveInput * moveSpeed;
            float rate = Mathf.Abs(targetSpeed) > 0.01f ? acceleration : deceleration;
            float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, rate * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
        }

        // Gravity
        float newY = rb.linearVelocity.y + gravity * Time.fixedDeltaTime;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, newY);
    }

    private void Jump()
    {
        // v = sqrt(2 * |g| * h)  → exact height regardless of gravity value
        float jumpVelocity = Mathf.Sqrt(2f * Mathf.Abs(gravity) * jumpHeight);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpVelocity);
    }

    public void ResetAirState()
    {
        coyoteTimer = 0f;
        jumpBufferTimer = 0f;
    }
}
