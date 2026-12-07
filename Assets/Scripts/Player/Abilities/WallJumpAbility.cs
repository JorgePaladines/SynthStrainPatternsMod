using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class WallJumpAbility : MonoBehaviour {
    #region Player Components
    private PlayerController player;
    private Rigidbody2D rigidBody;
    private JumpAbility jumpAbility;
    private DashAbility dashAbility;
    private StompAbility stompAbility;
    private PlayerAttack playerAttack;
    #endregion

    #region Wall Jump Properties
    private AudioSource audioSource;
    [SerializeField] private AudioClip wallJumpSound;
    [SerializeField] private float wallJumpHorizontalForce = 18f; // Horizontal force away from wall
    [SerializeField] private float wallJumpVerticalForce = 12f;   // Vertical force for wall jump
    [SerializeField] private float wallSlideSpeed = 2f;          // Downward speed while sliding
    #endregion

    #region State Properties
    [field: SerializeField] public bool canWallJump { get; private set; } = true;
    [field: SerializeField] public bool isWallSliding { get; private set; }
    [field: SerializeField] public bool isWallJumping { get; private set; }
    [field: SerializeField] public int wallDirection { get; private set; } // 1 for right wall, -1 for left wall
    [field: SerializeField] public float wallJumpLockoutTimer { get; private set; } = 0.2f; // Timer to restrict movement after wall jump
    #endregion

    #region Wall Jump Timing
    private float wallCoyoteTime = 0.2f; // Grace period after leaving wall
    private float wallCoyoteTimer; // Timer tracking time since leaving wall
    private int lastWallDirection; // Last wall direction for coyote time
    #endregion

    #region Events
    public event EventHandler EnterWallSliding;
    public event EventHandler ExitWallSliding;
    #endregion

    void Awake() {
        player = GetComponentInParent<PlayerController>();
        rigidBody = GetComponentInParent<Rigidbody2D>();
        
        jumpAbility = GetComponent<JumpAbility>();
        dashAbility = GetComponent<DashAbility>();
        stompAbility = GetComponent<StompAbility>();
        playerAttack = GetComponent<PlayerAttack>();

        if(wallJumpSound != null) {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = wallJumpSound;
            audioSource.playOnAwake = false;
        }
    }

    void Start() {
        player.Landed += ResetWallJump;
        stompAbility.OnStartStomp += DisableWallJump;
    }

    void Update() {
        InputController.Instance.jump.started += ctx => OnWallJumpInput();

        CheckWallSliding();
        UpdateCoyoteTimer();
    }

    /// <summary>
    /// Consume coyote timer
    /// </summary>
    private void UpdateCoyoteTimer() {
        if (wallCoyoteTimer > 0) {
            wallCoyoteTimer -= Time.deltaTime;
        }
    }

    /// <summary>
    /// Enables wall jump ability
    /// </summary>
    private void EnableWallJump() {
        canWallJump = true;
    }

    /// <summary>
    /// Disables wall jump ability
    /// </summary>
    public void DisableWallJump(object sender = null, EventArgs e = null) {
        canWallJump = false;
    }

    /// <summary>
    /// Resets wall jump state
    /// </summary>
    private void ResetWallJump(object sender = null, EventArgs e = null) {
        isWallSliding = false;
        isWallJumping = false;
        wallCoyoteTimer = 0f;
        canWallJump = true;
        player.UnlockFacingDirection(); // Unlock facing direction when landing
    }

    /// <summary>
    /// Input action for wall jumping
    /// </summary>
    public void OnWallJumpInput() {
        if (!canWallJump || player == null) return;

        bool pressingRightWall = player.right && InputController.Instance.move.x > 0;
        bool pressingLeftWall = player.left && InputController.Instance.move.x < 0;
        bool currentlyOnWall = (pressingRightWall || pressingLeftWall) && !player.isGrounded;

        // Check if within coyote time window after leaving wall
        bool withinCoyoteTime = wallCoyoteTimer > 0 && !player.isGrounded;

        if (currentlyOnWall || withinCoyoteTime) {
            WallJump();
        }
    }

    /// <summary>
    /// Checks and updates the wall sliding state
    /// </summary>
    private void CheckWallSliding() {
        if (player.isGrounded || jumpAbility == null || !jumpAbility.canJump) {
            isWallSliding = false;
            return;
        }

        wallDirection = 0;
        if (player.right && InputController.Instance.move.x > 0) {
            wallDirection = 1; // Right wall
        }
        else if (player.left && InputController.Instance.move.x < 0) {
            wallDirection = -1; // Left wall
        }

        bool wasWallSliding = isWallSliding;
        isWallSliding = wallDirection != 0 && rigidBody.linearVelocity.y <= 0;

        if(!wasWallSliding && isWallSliding){
            EnterWallSliding?.Invoke(this, EventArgs.Empty);
            lastWallDirection = wallDirection; // Store wall direction when entering slide
            if(dashAbility != null && dashAbility.isDashing) dashAbility.StopDashing(); // Stop dash while wall sliding
        }
        else if(wasWallSliding && !isWallSliding){
            ExitWallSliding?.Invoke(this, EventArgs.Empty);
            wallCoyoteTimer = wallCoyoteTime; // Start coyote timer when leaving wall
            
            // Unlock from wall slide, then lock again if still in air
            player.UnlockFacingDirection();
            if (!player.isGrounded) {
                player.LockFacingDirection(-lastWallDirection);
            }
        }

        if (isWallSliding) {
            rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, Mathf.Max(-wallSlideSpeed, rigidBody.linearVelocity.y));
            player.SetExternalSpeed(0f); // Prevent horizontal movement overriding slide
            player.SetHorizontalVelocity(0f); // Prevent horizontal movement overriding slide
            
            // Only lock facing direction once when entering wall slide
            if (!wasWallSliding) {
                player.LockFacingDirection(-wallDirection); // Face away from wall
            }
            
            if(dashAbility != null) {
                dashAbility.DisableDash(); // Disable dash while wall sliding
            }
        }
    }

    /// <summary>
    /// Sets the player to be wall jumping, disables other movement abilities, and applies wall jump force
    /// </summary>
    private void WallJump() {
        if(wallJumpSound != null) audioSource.PlayOneShot(wallJumpSound);
        
        isWallJumping = true;
        jumpAbility?.DisableJump(); // Disable regular jump to prevent interference
        player.ForceTurning(false); // Reset turning state

        // Use current wall direction if on wall, otherwise use last wall direction from coyote time
        int jumpDirection = isWallSliding ? wallDirection : lastWallDirection;

        // Apply wall jump force (opposite direction of wall)
        Vector2 jumpForce = new Vector2(-jumpDirection * wallJumpHorizontalForce, wallJumpVerticalForce);
        
        // Set player's internal horizontal velocity to match wall jump force
        player.SetHorizontalVelocity(jumpForce.x);
        rigidBody.linearVelocity = jumpForce;

        // Consume coyote timer
        wallCoyoteTimer = 0f;

        player.DisableMovement();
        playerAttack?.DisableAttack();
        jumpAbility?.DisableDoubleJump();
        dashAbility?.DisableDash();
        stompAbility?.DisableStomp();

        EnableWallJump();
        StartCoroutine(UpdateWallJumpLockout());
    }

    /// <summary>
    /// Updates the wall jump lockout state after a wall jump
    /// </summary>
    IEnumerator UpdateWallJumpLockout() {
        // Use the direction of the wall we jumped from
        int jumpedFromWallDirection = isWallSliding ? wallDirection : lastWallDirection;
        
        // Restrict movement toward the wall
        float inputDirection = InputController.Instance.move.x;
        if ((jumpedFromWallDirection == 1 && inputDirection > 0) || (jumpedFromWallDirection == -1 && inputDirection < 0)) {
            player.SetHorizontalVelocity(rigidBody.linearVelocity.x); // Maintain current velocity, ignore input toward wall
        }

        yield return new WaitForSeconds(wallJumpLockoutTimer);

        isWallJumping = false;
        player.EnableMovement();
        player.UnlockFacingDirection();
        playerAttack?.EnableAttack();
        jumpAbility?.EnableJump();
        jumpAbility?.EnableDoubleJump();
        stompAbility?.EnableStomp();
        if(dashAbility != null) {
            dashAbility.EnableDash();
            dashAbility.SetSprintingState(true); // Enable sprinting after wall jump
            player.SetExternalSpeed(dashAbility.dashSpeed); // Maintain dash speed
        }
    }
}