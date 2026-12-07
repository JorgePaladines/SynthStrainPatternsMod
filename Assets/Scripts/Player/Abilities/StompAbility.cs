using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class StompAbility : MonoBehaviour
{
    #region Player Components
    PlayerController player;
    Rigidbody2D rigidBody;
    JumpAbility jumpAbility;
    DashAbility dashAbility;
    PlayerAttack playerAttack;
    #endregion

    #region Stomp Properties
    [field: SerializeField] public float stompSpeed { get; private set; } = 23f; // Speed of downward stomp
    [field: SerializeField] public float stompHorizontalSpeed { get; private set; } = 2f; // Limited horizontal movement during stomp
    [field: SerializeField] public bool canStomp { get; private set; } = true;
    [field: SerializeField] public bool isStomping { get; private set; } = false;
    #endregion

    #region Attack Components
    [SerializeField] CapsuleCollider2D[] damageHitboxes;
    [SerializeField] LayerMask enemyLayerMask; // Layer for enemies to detect
    #endregion

    #region Visual & Audio Effects
    [SerializeField] ParticleSystem fallingEffectPrefab;
    ParticleSystem fallingEffect;
    [SerializeField] ParticleSystem powerStompEffectPrefab;
    ParticleSystem powerStompEffect;
    private AudioSource audioSource;
    [SerializeField] AudioClip stompSound;
    [SerializeField] AudioClip powerStompSound;
    #endregion

    #region Events
    public event EventHandler OnStartStomp;
    public event EventHandler OnEndStomp;
    #endregion

    void Awake()
    {
        player = GetComponentInParent<PlayerController>();
        rigidBody = GetComponentInParent<Rigidbody2D>();

        jumpAbility = GetComponent<JumpAbility>();
        dashAbility = GetComponent<DashAbility>();
        playerAttack = GetComponent<PlayerAttack>();
        audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.clip = stompSound;
    }

    void Start()
    {
        if (fallingEffectPrefab != null)
        {
            fallingEffect = Instantiate(fallingEffectPrefab, player.transform);
            fallingEffect.Stop();
        }
        if (powerStompEffectPrefab != null)
        {
            powerStompEffect = Instantiate(powerStompEffectPrefab, player.transform);
            powerStompEffect.Stop();
        }

        SubscribeToEvents();
        DisableHitBoxes();
    }

    private void OnDestroy()
    {
        UnSubscribeToEvents();
    }

    private void SubscribeToEvents()
    {
        if (player != null)
            player.Landed += EndStomp;
        if (InputController.Instance != null)
            InputController.Instance.DashEvent += OnStompInput;
        if (dashAbility != null)
        {
            dashAbility.OnStartDash += DisableStomp;
            dashAbility.OnEndDash += EnableStomp;
        }
    }

    private void UnSubscribeToEvents()
    {
        if (player != null)
            player.Landed -= EndStomp;
        if (InputController.Instance != null)
            InputController.Instance.DashEvent -= OnStompInput;
        if (dashAbility != null)
        {
            dashAbility.OnStartDash -= DisableStomp;
            dashAbility.OnEndDash -= EnableStomp;
        }
    }

    /// <summary>
    /// Enables the stomp ability
    /// </summary>
    public void EnableStomp(object sender = null, EventArgs e = null)
    {
        canStomp = true;
    }

    /// <summary>
    /// Disables the stomp ability
    /// </summary>
    public void DisableStomp(object sender = null, EventArgs e = null)
    {
        canStomp = false;
    }

    /// <summary>
    /// Enables the damage hitboxes for the stomp ability
    /// </summary>
    public void EnableHitBoxes()
    {
        foreach (CapsuleCollider2D damageBox in damageHitboxes)
        {
            damageBox.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// Disables the damage hitboxes for the stomp ability
    /// </summary>
    public void DisableHitBoxes()
    {
        foreach (CapsuleCollider2D damageBox in damageHitboxes)
        {
            damageBox.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Input action for stomping
    /// </summary>
    public void OnStompInput(object sender = null, EventArgs e = null)
    {
        if (!canStomp || player == null) return;
        bool isDashing = dashAbility?.isDashing ?? false;
        if (!isDashing && canStomp && !player.isGrounded && !player.isCrouching && InputController.Instance.move.y < 0 && !isStomping)
        {
            StartStomp();
        }
    }

    /// <summary>
    /// Starts the stomp ability
    /// </summary>
    public void StartStomp()
    {
        OnStartStomp?.Invoke(this, EventArgs.Empty);
        isStomping = true;
        player.SetExternalSpeed(stompHorizontalSpeed);
        if (jumpAbility != null) jumpAbility.DisableJump();
        if (dashAbility != null) dashAbility.DisableDash();
        if (playerAttack != null) playerAttack.DisableAttack();

        EnableHitBoxes();
        fallingEffect?.Play();
        rigidBody.linearVelocity = Vector2.zero; // Reset velocity before stomp
        Vector2 stompVelocity = new Vector2(rigidBody.linearVelocity.x, -stompSpeed);
        rigidBody.linearVelocity = stompVelocity;
    }

    /// <summary>
    /// Ends the stomp ability
    /// </summary>
    private void EndStomp(object sender = null, EventArgs e = null)
    {
        if (!isStomping) return;

        OnEndStomp?.Invoke(this, EventArgs.Empty);

        if (playerAttack != null) playerAttack.onBeat = RhythmManager.Instance.RegisterAction(true);

        isStomping = false;
        player.EnableMovement();
        player.SetExternalSpeed(0f);
        DisableHitBoxes();

        if (jumpAbility != null) jumpAbility.EnableJump();
        if (playerAttack != null) playerAttack.EnableAttack();
        if (dashAbility != null)
        {
            dashAbility.EnableDash();

            // Instantly trigger a dash if moving
            if (Math.Abs(InputController.Instance.move.x) >= 0.1f)
            {
                dashAbility.TriggerDash();
            }
            else
            {
                // Reset if no input
                player.SetExternalSpeed(0f);
                player.SetHorizontalVelocity(0f);
            }
        }

        fallingEffect?.Stop();
        if (RhythmManager.Instance != null && RhythmManager.Instance.usePowerAttack)
        {
            audioSource.clip = powerStompSound;
            powerStompEffect?.Play();
            RhythmManager.Instance.ResetPowerAttack();
        }
        else
        {
            audioSource.clip = stompSound;
        }

        audioSource.Play();

        // Apply horizontal velocity immediately
        rigidBody.linearVelocity = new Vector2(player.GetHorizontalVelocity(), 0f);
    }
}