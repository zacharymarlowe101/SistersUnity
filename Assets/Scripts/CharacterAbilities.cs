using UnityEngine;
using UnityEngine.InputSystem;

public enum CharacterClass { Warrior, Mage, Rogue }

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerController))]
public class CharacterAbilities : MonoBehaviour
{
    [Header("Class")]
    [SerializeField] private CharacterClass characterClass = CharacterClass.Warrior;

    [Header("Warrior — Dash")]
    [SerializeField] private float dashSpeed = 22f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float dashCooldown = 0.6f;

    [Header("Mage — Double Jump")]
    [SerializeField] private float doubleJumpHeight = 3f;

    [Header("Rogue — Wall Jump")]
    [SerializeField] private float wallSlideSpeed = 3f;
    [SerializeField] private float wallJumpHeight = 3.2f;
    [SerializeField] private float wallJumpPushX = 7f;
    [SerializeField] private float wallJumpLockTime = 0.15f;
    [SerializeField] private LayerMask wallLayer;

    private Rigidbody2D rb;
    private PlayerController player;

    private float dashTimer;
    private float dashCooldownTimer;
    private float dashDir;

    private bool hasDoubleJumped;
    private bool isTouchingWall;
    private int wallSide; // -1 left, +1 right
    private float wallJumpLockTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GetComponent<PlayerController>();

        if (CharacterSelection.HasSelection)
            characterClass = CharacterSelection.Selected;
    }

    private void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        bool jumpPressed = kb.spaceKey.wasPressedThisFrame
                        || kb.wKey.wasPressedThisFrame
                        || kb.upArrowKey.wasPressedThisFrame;
        bool abilityPressed = kb.leftShiftKey.wasPressedThisFrame
                           || kb.eKey.wasPressedThisFrame;

        // Reset double jump when grounded
        if (player.IsGrounded) hasDoubleJumped = false;

        switch (characterClass)
        {
            case CharacterClass.Warrior:
                if (abilityPressed) TryStartDash(kb);
                break;

            case CharacterClass.Mage:
                if (jumpPressed && !player.IsGrounded && !hasDoubleJumped)
                {
                    DoDoubleJump();
                    hasDoubleJumped = true;
                }
                break;

            case CharacterClass.Rogue:
                if (jumpPressed && !player.IsGrounded && isTouchingWall)
                    DoWallJump();
                break;
        }
    }

    private void FixedUpdate()
    {
        dashCooldownTimer -= Time.fixedDeltaTime;
        if (wallJumpLockTimer > 0f) wallJumpLockTimer -= Time.fixedDeltaTime;

        if (dashTimer > 0f)
        {
            dashTimer -= Time.fixedDeltaTime;
            rb.linearVelocity = new Vector2(dashDir * dashSpeed, 0f);
            player.LockHorizontalControl = true;
            return;
        }
        player.LockHorizontalControl = false;

        if (characterClass == CharacterClass.Rogue)
            HandleWallSlide();
    }

    // ---------------------------------------------------------------- Warrior

    private void TryStartDash(Keyboard kb)
    {
        if (dashTimer > 0f || dashCooldownTimer > 0f) return;

        float input = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) input -= 1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input += 1f;

        dashDir = input != 0f ? Mathf.Sign(input) : Mathf.Sign(transform.localScale.x);
        dashTimer = dashDuration;
        dashCooldownTimer = dashCooldown;
    }

    // ------------------------------------------------------------------- Mage

    private void DoDoubleJump()
    {
        float v = Mathf.Sqrt(2f * Mathf.Abs(player.Gravity) * doubleJumpHeight);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, v);
    }

    // ------------------------------------------------------------------ Rogue

    private void HandleWallSlide()
    {
        isTouchingWall = false;

        // Probe left and right for a wall
        if (Physics2D.Raycast(transform.position, Vector2.left, 0.6f, wallLayer))
        {
            isTouchingWall = true;
            wallSide = -1;
        }
        else if (Physics2D.Raycast(transform.position, Vector2.right, 0.6f, wallLayer))
        {
            isTouchingWall = true;
            wallSide = 1;
        }

        // Slide: cap fall speed while pressing into the wall
        if (isTouchingWall && !player.IsGrounded && rb.linearVelocity.y < -wallSlideSpeed)
        {
            float input = player.MoveInput;
            if (Mathf.Sign(input) == wallSide || input == 0f)
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, -wallSlideSpeed);
        }
    }

    private void DoWallJump()
    {
        float v = Mathf.Sqrt(2f * Mathf.Abs(player.Gravity) * wallJumpHeight);
        rb.linearVelocity = new Vector2(-wallSide * wallJumpPushX, v);
        wallJumpLockTimer = wallJumpLockTime;
        player.SuppressHorizontalInput(wallJumpLockTime);
    }
}