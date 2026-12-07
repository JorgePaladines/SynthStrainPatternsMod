using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(HealthBar))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class PlayerController : MonoBehaviour
{
    #region important stuff
    private EntityStats stats;
    private StatsCaretaker statsCaretaker; // For the Memento pattern to save and restore stats
    public Rigidbody2D rigidBody { get; private set; }
    private HealthBar healthBar;
    private CapsuleCollider2D bodyCollider;
    private Vector2 standingColliderSize;
    #endregion

    [Header("Movement Properties")]
    [field: SerializeField] public float runSpeed { get; private set; } = 5f;
    [field: SerializeField] public float crouchSpeed { get; private set; } = 2f;
    [field: SerializeField] public float customGravity { get; private set; } = 4f;
    public float externalSpeed { get; private set; }
    private float speedModifier = 1f; // Modifier for speed boosts or reductions

    [Header("Player Values")]
    [field: SerializeField] public float currentHorizontalVelocity { get; private set; } // Track current velocity separately
    [field: SerializeField] public float currentVerticalVelocity { get; private set; } // Track current vertical velocity separately

    private float raycastDistance = 0.1f;
    [SerializeField] LayerMask groundLayers;

    #region deceleration variables
    [SerializeField] float normalDeceleration = 20f;     // Rate of normal slowing
    [SerializeField] float sharpDeceleration = 40f;      // Rate when changing directions
    [SerializeField] float minVelocityThreshold = 0.1f;  // When to snap to zero
    [SerializeField] public float minTurnThreshold = 2f; // Minimum speed below which turning is allowed
    #endregion

    #region validation properties
    [field: SerializeField] public float horizontalMovementValue { get; private set; }
    [field: SerializeField] public float verticalMovementValue { get; private set; }
    public int facingDirection; // Direction the playable character faces
    [field: SerializeField] public int playerDirection { get; private set; } // Direction the player is trying to go to
    [field: SerializeField] public bool tryingToTurn { get; private set; }
    [field: SerializeField] public bool isFacingLocked { get; private set; }
    [field: SerializeField] private int facingLockCounter = 0; // Counter for how many systems are locking facing direction
    [field: SerializeField] public bool isGrounded { get; private set; }
    [field: SerializeField] public bool isCrouching { get; private set; }
    [field: SerializeField] public bool keepCrouching { get; private set; }
    [field: SerializeField] public bool _inAirLastFrame { get; private set; }
    [field: SerializeField] public bool left { get; private set; }
    [field: SerializeField] public bool right { get; private set; }
    [field: SerializeField] public bool above { get; private set; }
    #endregion

    #region restrictive properties
    [field: SerializeField] public bool canMove { get; set; }
    [field: SerializeField] public bool canCrouch { get; private set; }
    #endregion

    #region events
    public event EventHandler Landed;
    public event EventHandler EnterCrouch;
    public event EventHandler ExitCrouch;
    public event EventHandler EnterWallSliding;
    public event EventHandler ExitWallSliding;
    #endregion

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<CapsuleCollider2D>();
        healthBar = GetComponent<HealthBar>();
        stats = GetComponent<EntityStats>();
        statsCaretaker = new StatsCaretaker();
        rigidBody.gravityScale = customGravity;

        standingColliderSize = new Vector2(bodyCollider.size.x, bodyCollider.size.y);

        canMove = true;
        canCrouch = true;
        isCrouching = false;
        keepCrouching = false;
        externalSpeed = 0f;
        facingDirection = 1;
    }

    void Start()
    {
        healthBar.EntityDeath += (s, e) => StartCoroutine(ReloadLastCheckpoint());
        stats.OnSpeedChanged += (s, e) => SetSpeedModifier(e.NewValue);
    }

    void OnDestroy()
    {
        healthBar.EntityDeath -= (s, e) => StartCoroutine(ReloadLastCheckpoint());
        stats.OnSpeedChanged -= (s, e) => SetSpeedModifier(e.NewValue);
    }

    void Update()
    {
        Move();
        Crouching();
        CheckGrounded();
        CheckDirection();
        CheckAbove();
        CheckSides();

        horizontalMovementValue = rigidBody.linearVelocity.x;
        verticalMovementValue = rigidBody.linearVelocity.y;
        _inAirLastFrame = !isGrounded;
    }

    /// <summary>
    /// Handles player movement logic
    /// </summary>
    private void Move()
    {
        if (!canMove) return;

        // Determine target velocity
        float targetVelocity;
        if (Math.Abs(externalSpeed) > 0)
        {
            targetVelocity = InputController.Instance.move.x * externalSpeed * speedModifier; // Maintain external speed
        }
        else if (isCrouching)
        {
            targetVelocity = InputController.Instance.move.x * crouchSpeed * speedModifier;
        }
        else
        {
            targetVelocity = InputController.Instance.move.x * runSpeed * speedModifier;
        }

        // Calculate deceleration rate
        tryingToTurn = InputController.Instance.move.x != 0 && Mathf.Sign(InputController.Instance.move.x) != Mathf.Sign(currentHorizontalVelocity);
        float decelerationRate = tryingToTurn ? sharpDeceleration : normalDeceleration;

        if (Math.Abs(InputController.Instance.move.x) != 0 || isCrouching)
        {
            currentHorizontalVelocity = Mathf.MoveTowards(currentHorizontalVelocity, targetVelocity, decelerationRate * Time.deltaTime);
        }
        else
        {
            currentHorizontalVelocity = Mathf.MoveTowards(currentHorizontalVelocity, 0f, decelerationRate * Time.deltaTime);
        }

        // Snap to zero when very close and no input
        if (Mathf.Abs(currentHorizontalVelocity) < minVelocityThreshold && targetVelocity == 0)
        {
            currentHorizontalVelocity = 0f;
        }

        // Apply the velocity
        rigidBody.linearVelocity = new Vector2(currentHorizontalVelocity, rigidBody.linearVelocity.y);
    }

    /// <summary>
    /// Sets the player's velocity directly for cutscenes or special movements
    /// </summary>
    public void SetVelocityDirectly(Vector2 newVelocity)
    {
        rigidBody.linearVelocity = newVelocity;
        currentHorizontalVelocity = newVelocity.x;
        currentVerticalVelocity = newVelocity.y;
    }

    /// <summary>
    /// Handles crouching logic
    /// </summary>
    private void Crouching()
    {
        if (!canCrouch) return;

        if (!isGrounded)
        {
            if (!_inAirLastFrame)
            {
                ExitCrouch?.Invoke(this, EventArgs.Empty);
            }
            isCrouching = false;
            if (bodyCollider.size != standingColliderSize)
            {
                bodyCollider.size = standingColliderSize;
                bodyCollider.offset = new Vector2(0f, 0f);
            }
        }
        else if (InputController.Instance.move.y < 0 && isGrounded && !isCrouching)
        {
            Crouch();
        }
        else if (InputController.Instance.move.y >= 0 && isGrounded && isCrouching)
        {
            if (!above && !keepCrouching)
            {
                ExitCrouch?.Invoke(this, EventArgs.Empty);
                bodyCollider.size = standingColliderSize;
                bodyCollider.offset = new Vector2(0f, 0f);
                isCrouching = false;
            }
        }
    }

    /// <summary>
    /// Initiates crouch state
    /// </summary>
    public void Crouch()
    {
        EnterCrouch?.Invoke(this, EventArgs.Empty);
        bodyCollider.size = new Vector2(bodyCollider.size.x, bodyCollider.size.y / 2);
        bodyCollider.offset = new Vector2(0f, -bodyCollider.size.y / 2);
        isCrouching = true;
    }

    /// <summary>
    /// Checks if the player is grounded using raycasting
    /// </summary>
    private void CheckGrounded()
    {
        RaycastHit2D groundRayCast = Physics2D.CapsuleCast(
            bodyCollider.bounds.center,
            bodyCollider.size,
            CapsuleDirection2D.Vertical,
            0f,
            Vector2.down,
            raycastDistance / 2,
            groundLayers
        );

        Vector2 colliderCenter = bodyCollider.bounds.center;
        Vector2 colliderSize = bodyCollider.size;
        Debug.DrawRay(new Vector2(colliderCenter.x, colliderCenter.y - colliderSize.y / 2), Vector2.down * raycastDistance / 2, Color.green);

        if (groundRayCast.collider)
        {
            isGrounded = true;

            if (isGrounded && _inAirLastFrame)
            {
                Landed?.Invoke(this, EventArgs.Empty);
            }
        }
        else
        {
            isGrounded = false;
            isCrouching = false;
        }
    }

    /// <summary>
    /// Checks if there is an obstacle above the player
    /// </summary>
    private void CheckAbove()
    {
        RaycastHit2D hitCeilingStanding;
        if (bodyCollider.size == standingColliderSize && !isCrouching)
        {
            hitCeilingStanding = Physics2D.CapsuleCast(
                bodyCollider.bounds.center,
                bodyCollider.size,
                CapsuleDirection2D.Vertical,
                0f,
                Vector2.up,
                raycastDistance,
                groundLayers
            );
        }
        else
        {
            hitCeilingStanding = Physics2D.CapsuleCast(
                new Vector3(bodyCollider.bounds.center.x, bodyCollider.bounds.center.y + bodyCollider.size.y / 2, bodyCollider.bounds.center.z),
                standingColliderSize,
                CapsuleDirection2D.Vertical,
                0f,
                Vector2.up,
                raycastDistance,
                groundLayers
            );
        }

        above = hitCeilingStanding.collider ? true : false;
    }

    /// <summary>
    /// Checks for obstacles on the sides of the player
    /// </summary>
    private void CheckSides()
    {
        Vector2 colliderCenter = bodyCollider.bounds.center;
        Vector2 colliderSize = bodyCollider.size;

        RaycastHit2D rightSide = Physics2D.Raycast(
            new Vector2(colliderCenter.x + colliderSize.x / 2, colliderCenter.y),
            Vector2.right,
            raycastDistance,
            groundLayers
        );
        RaycastHit2D leftSide = Physics2D.Raycast(
            new Vector2(colliderCenter.x - colliderSize.x / 2, colliderCenter.y),
            Vector2.left,
            raycastDistance,
            groundLayers
        );

        Debug.DrawRay(new Vector2(colliderCenter.x + colliderSize.x / 2, colliderCenter.y), Vector2.right * raycastDistance, Color.green);
        Debug.DrawRay(new Vector2(colliderCenter.x - colliderSize.x / 2, colliderCenter.y), Vector2.left * raycastDistance, Color.red);

        left = leftSide.collider != null;
        right = rightSide.collider != null;
    }

    /// <summary>
    /// Checks and updates the player's facing direction
    /// </summary>
    private void CheckDirection()
    {
        if (isFacingLocked) return;

        if (rigidBody.linearVelocity.x < 0)
        {
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            facingDirection = -1;
        }
        else if (rigidBody.linearVelocity.x > 0)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            facingDirection = 1;
        }

        playerDirection = Math.Sign(InputController.Instance.move.x);
    }

    /// <summary>
    /// Gets the current horizontal velocity of the player
    /// </summary>
    public float GetHorizontalVelocity()
    {
        return currentHorizontalVelocity;
    }

    /// <summary>
    /// Sets the current horizontal velocity of the player
    /// </summary>
    public void SetHorizontalVelocity(float velocity)
    {
        currentHorizontalVelocity = velocity;
    }

    /// <summary>
    /// Sets the current vertical velocity of the player
    /// </summary>
    public void SetVerticalVelocity(float velocity)
    {
        currentVerticalVelocity = velocity;
    }

    /// <summary>
    /// Disables player movement
    /// </summary>
    public void DisableMovement()
    {
        canMove = false;
    }

    /// <summary>
    /// Enables player movement
    /// </summary>
    public void EnableMovement()
    {
        canMove = true;
    }

    /// <summary>
    /// Disables crouching ability
    /// </summary>
    public void DisableCrouch()
    {
        canCrouch = false;
    }

    /// <summary>
    /// Enables crouching ability
    /// </summary>
    public void EnableCrouch()
    {
        canCrouch = true;
    }

    /// <summary>
    /// Sets an external speed for the player
    /// </summary>
    public void SetExternalSpeed(float speed)
    {
        externalSpeed = speed;
    }

    /// <summary>
    /// Disables gravity for the player
    /// </summary>
    public void DisableGravity()
    {
        rigidBody.gravityScale = 0;
    }

    /// <summary>
    /// Enables gravity for the player
    /// </summary>
    public void EnableGravity()
    {
        rigidBody.gravityScale = customGravity;
    }

    /// <summary>
    /// Forces the player to keep crouching state
    /// </summary>
    public void ForceKeepCrouching(bool value)
    {
        keepCrouching = value;
    }

    /// <summary>
    /// Forces the player to change direction into the one specified, mostly used during dashing
    /// </summary>
    public void ForceTurning(bool value)
    {
        tryingToTurn = value;
    }

    /// <summary>
    /// Locks the player's facing direction, mostly used during dashing
    /// </summary>
    public void LockFacingDirection(int direction, int counterAmount = 1)
    {
        facingLockCounter += counterAmount;
        isFacingLocked = true;
        facingDirection = direction;
        transform.rotation = Quaternion.Euler(0f, direction < 0 ? 180f : 0f, 0f);
    }

    /// <summary>
    /// Unlocks the player's facing direction. Only unlocks when all systems have released the lock.
    /// </summary>
    public void UnlockFacingDirection(int counterAmount = 1)
    {
        facingLockCounter -= counterAmount;
        if (facingLockCounter <= 0)
        {
            facingLockCounter = 0; // Prevent negative values
            isFacingLocked = false;
        }
    }

    /// <summary>
    /// Triggers the EnterWallSliding event
    /// </summary>
    public void TriggerEnterWallSliding()
    {
        EnterWallSliding?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Triggers the ExitWallSliding event
    /// </summary>
    public void TriggerExitWallSliding()
    {
        ExitWallSliding?.Invoke(this, EventArgs.Empty);
    }

    private IEnumerator ReloadLastCheckpoint()
    {
        InputController.Instance.LockPlayerInput();
        InputController.Instance.LockUIInput();
        yield return new WaitForSeconds(1f);

        UnityEvent combinedEvent = new UnityEvent();
        combinedEvent.AddListener(() => healthBar.ChangeHealth(healthBar.MaxHealth));
        combinedEvent.AddListener(() => healthBar.SetInvulnerability(false));
        combinedEvent.AddListener(() => InputController.Instance.UnlockUIInput());
        combinedEvent.AddListener(() => InputController.Instance.UnlockPlayerInput());

        SceneManager.Instance.RespawnAtCheckpoint(combinedEvent);
    }

    #region Item Effects

    public void SetSpeedModifier(float modifier)
    {
        speedModifier = modifier;
    }

    public void SetRunSpeed(float newSpeed)
    {
        runSpeed = newSpeed;
    }

    public void SetCrouchSpeed(float newSpeed)
    {
        crouchSpeed = newSpeed;
    }

    public void SetCustomGravity(float newGravity)
    {
        customGravity = newGravity;
        rigidBody.gravityScale = customGravity;
    }

    #endregion
}
