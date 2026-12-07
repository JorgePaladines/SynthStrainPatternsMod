using System;
using UnityEngine;

/// <summary>
/// DESIGN PATTERN: Template Method
/// This class defines a template for enemy behavior, including movement, player detection, attacking, and death handling.
/// It provides a base implementation for common enemy functionality, while allowing subclasses to override specific methods to define unique behaviors for different enemy types.
/// </summary>
/// 
[RequireComponent(typeof(EntityStats))]
[RequireComponent(typeof(HealthBar))]
public abstract class Enemy : MonoBehaviour
{
    [Header("Components")]
    private Rigidbody2D rigidBody;
    public Rigidbody2D Rigidbody => rigidBody;
    private HealthBar healthBar;
    public HealthBar HealthBar => healthBar;
    private PlayerController player;
    public PlayerController Player => player;

    [Header("Audio")]
    private AudioSource audioSource;
    [SerializeField] private AudioClip deathSound;

    [Header("Item Drops")]
    [SerializeField] private GameObject[] itemDrops;

    /// <summary>
    /// DESIGN PATTERN: Object Pooling
    /// The enemy drops collectable items upon death. Instead of instantiating new items every time,
    /// we could implement an object pooling system to reuse item instances, improving performance and 
    /// reducing garbage collection overhead.
    /// </summary>
    private CollectableItem[] collectableDrops;

    [Header("Raycast Detection")]
    [SerializeField] private GameObject checkGroundPoint;
    [SerializeField] private GameObject checkWallPoint;
    [SerializeField] private float groundRayLength = 0.1f;
    [SerializeField] private float wallRayLength = 0.2f;
    [SerializeField] protected LayerMask groundLayer;
    [SerializeField] protected LayerMask playerLayer;

    [Header("Movement and State")]
    [field: SerializeField] public int facingDirection { get; private set; }
    [field: SerializeField] public bool isGrounded { get; private set; } = false;
    [field: SerializeField] public bool wasGrounded { get; private set; } = false;
    [field: SerializeField] public bool isObstacleAhead { get; private set; } = false;

    [Header("Player Detection")]
    protected EnemyDetectPlayer enemyDetectPlayer;
    [field: SerializeField] public bool playerInRange { get; private set; } = false;

    [Header("Attack Properties")]
    [field: SerializeField] public bool canAttack { get; private set; } = true;
    [field: SerializeField] public bool isAttacking { get; private set; } = false;
    [SerializeField] private GameObject hitBox;

    [Header("Enemy State")]
    protected EnemyState currentState;
    public enum EnemyState
    {
        Idle,
        HitDamage,
        Death
    }

    protected event Action<EnemyState> StateChanged;
    public EventHandler OnPlayerDetectedEvent;
    public EventHandler OnPlayerLostEvent;

    protected virtual void Awake()
    {
        healthBar = GetComponent<HealthBar>();
        rigidBody = GetComponent<Rigidbody2D>();
        enemyDetectPlayer = GetComponentInChildren<EnemyDetectPlayer>();
        player = FindAnyObjectByType<PlayerController>();

        if (deathSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = deathSound;
            audioSource.playOnAwake = false;
        }

        SubscribeToEvents();
    }

    protected virtual void SubscribeToEvents()
    {
        if (healthBar != null)
        {
            healthBar.EntityDeath += (s, e) => OnDeath();
        }
    }

    protected virtual void UnsubscribeFromEvents()
    {
        if (healthBar != null)
        {
            healthBar.EntityDeath -= (s, e) => OnDeath();
        }
    }

    protected virtual void Start()
    {
        if (hitBox != null) hitBox.SetActive(false);
        SetState(EnemyState.Idle);
        ObjectPoolItemDrops();
    }

    /// <summary>
    /// Initializes the collectable item drops for the enemy using object pooling.
    /// Instead of instantiating new items every time the enemy dies,
    /// we just activate them from the list when the enemy dies, 
    /// and destroy them when they are collected by the player.
    /// </summary>
    private void ObjectPoolItemDrops()
    {
        // Initialize collectable drops for object pooling
        collectableDrops = new CollectableItem[itemDrops.Length];
        for (int i = 0; i < itemDrops.Length; i++)
        {
            GameObject instance = Instantiate(itemDrops[i], transform.position, Quaternion.identity);
            CollectableItem collectable = instance.GetComponent<CollectableItem>();
            if (collectable != null)
            {
                collectable.ApplyForceOnStart = false;
                instance.SetActive(false);
                collectableDrops[i] = collectable;
            }
        }
    }

    protected virtual void Update()
    {
        wasGrounded = isGrounded; // Store previous grounded state
        CheckIfOnGround();
        CheckDirection();
        CheckForObstacle();
        HandleAttackState();
    }

    /// <summary>
    /// Sets the current state of the enemy
    /// </summary>
    public virtual void SetState(EnemyState state)
    {
        currentState = state;
        StateChanged?.Invoke(currentState);
    }

    /// <summary>
    /// Checks if the enemy is grounded using a raycast originating from the ground check point
    /// </summary>
    private void CheckIfOnGround()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            checkGroundPoint.transform.position,
            Vector2.down,
            groundRayLength,
            groundLayer
        );
        isGrounded = hit.collider != null;
    }

    /// <summary>
    /// Checks if there is an obstacle ahead of the enemy in the direction it is facing
    /// </summary>
    private void CheckForObstacle()
    {
        Vector2 direction = facingDirection == 1 ? Vector2.right : Vector2.left;

        RaycastHit2D hit = Physics2D.Raycast(
            checkWallPoint.transform.position,
            direction,
            wallRayLength,
            groundLayer | playerLayer
        );

        isObstacleAhead = hit.collider != null;
    }

    /// <summary>
    /// Checks and updates the facing direction based on current velocity
    /// </summary>
    protected virtual void CheckDirection()
    {
        // Add threshold to prevent flickering from tiny physics fluctuations
        if (rigidBody.linearVelocity.x < -0.1f)
        {
            facingDirection = -1;
            RotateBasedOnDirection();
        }
        else if (rigidBody.linearVelocity.x > 0.1f)
        {
            facingDirection = 1;
            RotateBasedOnDirection();
        }
    }

    /// <summary>
    /// Sets the facing direction of the enemy and updates its rotation accordingly
    /// </summary>
    /// <param name="direction">The new facing direction, typically 1 for right and -1 for left.</param>
    public void SetFacingDirection(int direction)
    {
        facingDirection = direction;
        RotateBasedOnDirection();
    }

    /// <summary>
    /// Flips the enemy's facing direction and updates its rotation accordingly
    /// </summary>
    public void FlipDirection()
    {
        facingDirection = -facingDirection;
        RotateBasedOnDirection();
    }

    /// <summary>
    /// Rotates the enemy based on its facing direction
    /// </summary>
    private void RotateBasedOnDirection()
    {
        transform.rotation = Quaternion.Euler(0f, facingDirection == 1 ? 0f : 180f, 0f);
    }

    /// <summary>
    /// Handles the attack state of the enemy
    /// </summary>
    protected virtual void HandleAttackState()
    {
        if (!canAttack) return;

        if (hitBox == null) return;

        if (isAttacking)
        {
            hitBox.SetActive(true);
        }
        else
        {
            hitBox.SetActive(false);
        }
    }

    public void ActivateHitBox()
    {
        if (hitBox != null)
        {
            PolygonCollider2D hitBoxCollider = hitBox.GetComponent<PolygonCollider2D>();
            if (hitBoxCollider != null) hitBoxCollider.enabled = true;
        }
    }

    public void DeactivateHitBox()
    {
        if (hitBox != null)
        {
            PolygonCollider2D hitBoxCollider = hitBox.GetComponent<PolygonCollider2D>();
            if (hitBoxCollider != null) hitBoxCollider.enabled = false;
        }
    }

    /// <summary>
    /// Sets the attacking state of the enemy
    /// </summary>
    /// <param name="attacking"></param>
    public void SetIsAttacking(bool attacking)
    {
        isAttacking = attacking;
    }

    /// <summary>
    /// Handles enemy death logic, including item drops
    /// </summary>
    public virtual void OnDeath()
    {
        // Drop items using object pooling
        foreach (CollectableItem collectable in collectableDrops)
        {
            collectable.transform.position = transform.position;
            collectable.gameObject.SetActive(true);
            collectable.ApplyForceOnStart = true; // Apply force when activated
        }

        DeactivateHitBox();
        audioSource?.Play();

        healthBar.EntityDeath -= (s, e) => OnDeath();
    }

    public void SetLinearVelocity(Vector2 newVelocity)
    {
        rigidBody.linearVelocity = newVelocity;
    }

    /// <summary>
    /// Draws gizmos for ground and obstacle detection in the Scene view
    /// </summary>
    protected virtual void OnDrawGizmos()
    {
        // Ground detection ray
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawLine(
            checkGroundPoint.transform.position,
            checkGroundPoint.transform.position + Vector3.down * groundRayLength
        );

        // Obstacle detection ray
        Vector2 direction = facingDirection == 1 ? Vector2.right : Vector2.left;
        Gizmos.color = isObstacleAhead ? Color.red : Color.yellow;
        Gizmos.DrawLine(
            checkWallPoint.transform.position,
            checkWallPoint.transform.position + (Vector3)direction * wallRayLength
        );
    }

    private void OnDestroy()
    {
        UnsubscribeFromEvents();
    }

    protected virtual void OnPlayerDetected()
    {
        playerInRange = true;
        OnPlayerDetectedEvent?.Invoke(this, EventArgs.Empty);
    }

    protected virtual void OnPlayerLost()
    {
        playerInRange = false;
        OnPlayerLostEvent?.Invoke(this, EventArgs.Empty);
    }
}