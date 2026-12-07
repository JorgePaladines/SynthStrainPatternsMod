using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class DashAbility : MonoBehaviour
{
    #region Player Components
    PlayerController player;
    Rigidbody2D rigidBody;
    PlayerAttack playerAttack;
    [SerializeField] LayerMask evasionLayers;
    #endregion

    #region Dash Properties
    private AudioSource audioSource;
    [SerializeField] private AudioClip dashSound;
    [field: SerializeField] public bool canDash { get; private set; }
    [field: SerializeField] public bool isDashing { get; private set; }
    [field: SerializeField] public bool isSprinting { get; private set; }
    [field: SerializeField] public bool keepSprintingState { get; private set; }
    #endregion

    #region Dash Settings
    [field: SerializeField] public float dashSpeed { get; private set; } = 15f;
    private float dashTime = 0.15f;
    private float dashCooldownTime = 0.25f;
    private float _dashTimer;
    #endregion
    
    #region events
    public event EventHandler OnStartDash;
    public event EventHandler OnEndDash;
    #endregion

    void Awake() {
        player = GetComponentInParent<PlayerController>();
        rigidBody = GetComponentInParent<Rigidbody2D>();
        playerAttack = GetComponent<PlayerAttack>();

        if(dashSound != null) {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = dashSound;
            audioSource.playOnAwake = false;
        }
    }

    void Start()
    {
        canDash = true;
        isDashing = false;
        player.Landed += EnableDash;
        player.EnterCrouch += OnPlayerCrouch;
        InputController.Instance.DashEvent += OnDashInput;
    }

    private void OnDestroy()
    {
        if (InputController.Instance != null)
        {
            InputController.Instance.DashEvent -= OnDashInput;
        }
    }

    void Update()
    {
        ConsumeDashTime();
        UpdateSprintingState();
    }

    /// <summary>
    /// Consumes dash time for cooldown management
    /// </summary>
    private void ConsumeDashTime() {
        if (_dashTimer > 0) _dashTimer -= Time.deltaTime;
    }

    /// <summary>
    /// Enables the dash ability
    /// </summary>
    public void EnableDash(object sender = null, EventArgs e = null) {
        canDash = true;
    }

    /// <summary>
    /// Disables the dash ability
    /// </summary>
    public void DisableDash(object sender = null, EventArgs e = null) {
        canDash = false;
    }

    /// <summary>
    /// Input action for dashing
    /// </summary>
    private void OnDashInput (object sender = null, EventArgs e = null) {
        if(!canDash) return;
        TriggerDash();
    }

    /// <summary>
    /// Triggers the dash ability if conditions are met
    /// </summary>
    public void TriggerDash() {
        if (player == null) return;

        bool airDash = canDash && !player.isGrounded && !player.isCrouching && InputController.Instance.move.y >= 0;
        bool groundDash = canDash && player.isGrounded && !player.isCrouching && InputController.Instance.move.y >= 0;
        bool crouchDash = canDash && player.isGrounded && player.isCrouching;
        bool ableToDash = airDash || (groundDash && !crouchDash) || (!groundDash && crouchDash);

        if (ableToDash && _dashTimer <= 0) {
            StartCoroutine(Dash());
        }
    }

    /// <summary>
    /// Handles the dash coroutine
    /// </summary>
    private IEnumerator Dash() {
        // Avoid multiple air dashes
        if (!player.isGrounded) canDash = false;

        // Keep crouching during dash
        if(player.isGrounded && player.isCrouching) player.ForceKeepCrouching(true);

        if(dashSound != null) audioSource.PlayOneShot(dashSound);
        OnStartDash?.Invoke(this, EventArgs.Empty);
        player.DisableGravity();
        isDashing = true;
        SetEvasionCollisions(true); // Enable evasion
        _dashTimer = dashCooldownTime + dashTime; // Set cooldown immediately

        if(playerAttack != null) playerAttack.DisableAttack();
        player.DisableMovement();
        player.DisableCrouch();
        
        // Enable sprinting after dash ends
        keepSprintingState = true;
        player.ForceTurning(false);
        player.SetExternalSpeed(dashSpeed);

        // Apply dash velocity
        int directionToDash = player.playerDirection == 0 ? player.facingDirection : player.playerDirection;
        player.LockFacingDirection(directionToDash);
        float newVelocity = dashSpeed * directionToDash;
        player.SetHorizontalVelocity(newVelocity);
        rigidBody.linearVelocity = new Vector2(newVelocity, 0f);

        yield return new WaitForSeconds(dashTime);

        OnEndDash?.Invoke(this, EventArgs.Empty);
        player.EnableGravity();
        isDashing = false;
        player.UnlockFacingDirection();
        SetEvasionCollisions(false); // Disable evasion
        player.ForceKeepCrouching(false);

        // Check if ducking or not moving when dash ends and stop immediately
        if (player.isCrouching || InputController.Instance.move.x == 0 || player.facingDirection == InputController.Instance.move.x * -1) {
            player.SetHorizontalVelocity(0f); // Stop immediately
            rigidBody.linearVelocity = new Vector2(0f, rigidBody.linearVelocity.y);
            keepSprintingState = false; // Prevent sprinting from resuming
            player.SetExternalSpeed(0f);
        }

        player.EnableMovement();
        player.EnableCrouch();
        if(playerAttack != null) playerAttack.EnableAttack();

        yield return new WaitForSeconds(dashCooldownTime); // Wait for cooldown
    }

    /// <summary>
    /// Updates the sprinting state based on player input and conditions
    /// </summary>
    private void UpdateSprintingState() {
        isSprinting = keepSprintingState && !player.isCrouching && player.currentHorizontalVelocity > player.runSpeed;

        if (keepSprintingState && !isDashing && player.tryingToTurn) {
            keepSprintingState = false;
            player.SetExternalSpeed(0f); // Reset sprinting when trying to turn
        }
        else if (keepSprintingState && InputController.Instance.move.x == 0) {
            keepSprintingState = false;
            player.SetExternalSpeed(0f); // Reset sprinting when input stops
        }
    }

    /// <summary>
    /// Handles when the player enters crouch state
    /// </summary>
    private void OnPlayerCrouch(object sender = null, EventArgs e = null) {
        if (keepSprintingState) {
            keepSprintingState = false;
            player.SetExternalSpeed(0f); // Interrupt sprinting and trigger deceleration to crouch speed
        }
    }

    /// <summary>
    /// Abrupt dash stop
    /// </summary>
    public void StopDashing() {
        if (isDashing) {
            StopAllCoroutines();
            isDashing = false;
            keepSprintingState = false;
            player.EnableGravity();
            player.UnlockFacingDirection();
            player.SetExternalSpeed(0f);
            SetEvasionCollisions(false);
            player.EnableMovement();
            player.EnableCrouch();
        }
    }

    /// <summary>
    /// Sets the sprinting state
    /// </summary>
    public void SetSprintingState(bool state) {
        keepSprintingState = state;
    }

    /// <summary>
    /// Enables or disables collision evasion with specified layers
    /// </summary>
    private void SetEvasionCollisions(bool ignore) {
        int playerLayer = gameObject.layer;
        
        // Iterate through all possible layers (0-31)
        for (int i = 0; i < 32; i++) {
            // Check if this layer is included in the evasionLayers mask
            if ((evasionLayers & (1 << i)) != 0) {
                Physics2D.IgnoreLayerCollision(playerLayer, i, ignore);
            }
        }
    }
}
