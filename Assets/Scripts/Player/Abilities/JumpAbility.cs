using System;
using UnityEngine;

public class JumpAbility : MonoBehaviour
{
    [Header("Player Components")]
    PlayerController player;
    Rigidbody2D rigidBody;

    [Header("Jump Settings")]
    private AudioSource audioSource;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip doubleJumpSound;
    [field: SerializeField] float jumpSpeed = 18f;
    [field: SerializeField] float doubleJumpMultiplier = 0.75f;
    [field: SerializeField] public bool canJump { get; private set; } = true;
    [field: SerializeField] public bool canDoubleJump { get; private set; } = true;

    public event EventHandler Jumped;
    public event EventHandler OnDoubleJump;

    private bool jumpPressed = false;

    void Awake()
    {
        player = GetComponentInParent<PlayerController>();
        rigidBody = GetComponentInParent<Rigidbody2D>();

        if(jumpSound != null) {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }

    void Start()
    {
        player.Landed += EnableDoubleJump;
    }

    void Update()
    {
        InputController.Instance.jump.started += ctx => jumpPressed = true;
        InputController.Instance.jump.canceled += ctx => jumpPressed = false;

        HandleJumpLogic();
    }

    /// <summary>
    /// Handles the jump and double jump logic
    /// </summary>
    private void HandleJumpLogic()
    {
        if (!canJump || player == null) return;

        if (jumpPressed && InputController.Instance.jump.WasPressedThisFrame())
        {
            if (player.isGrounded && !player.above)
            {
                Jump(jumpSpeed);
            }
            else if (canDoubleJump && !player.isGrounded && !player.isCrouching)
            {
                if(jumpSound != null) audioSource.PlayOneShot(doubleJumpSound);
                OnDoubleJump?.Invoke(this, EventArgs.Empty);
                canDoubleJump = false;
                rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, 0f); // Reset Y velocity to avoid stacking force
                rigidBody.linearVelocity += new Vector2(0f, jumpSpeed * doubleJumpMultiplier);
            }
        }
        // Detect button release (canceled)
        else if (!jumpPressed && rigidBody.linearVelocity.y > 0)
        {
            rigidBody.linearVelocity *= new Vector2(1f, 0.5f);
        }
    }

    /// <summary>
    /// Performs the jump action
    /// </summary>
    public void Jump(float jumpForce)
    {
        if(jumpSound != null) audioSource.PlayOneShot(jumpSound);
        Jumped?.Invoke(this, EventArgs.Empty);
        rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, 0f);
        rigidBody.linearVelocity += new Vector2(0f, jumpForce);
        if (rigidBody.gravityScale == 0)
        {
            player.EnableGravity();
        }
        player.ForceKeepCrouching(false);
    }

    public void EnableJump(object sender = null, EventArgs e = null)
    {
        canJump = true;
    }

    public void EnableDoubleJump(object sender = null, EventArgs e = null)
    {
        canDoubleJump = true;
    }

    public void DisableJump(object sender = null, EventArgs e = null)
    {
        canJump = false;
    }

    public void DisableDoubleJump(object sender = null, EventArgs e = null)
    {
        canDoubleJump = false;
    }
}
