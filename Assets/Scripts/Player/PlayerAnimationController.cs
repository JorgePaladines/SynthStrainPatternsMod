using System;
using System.Collections;
using UnityEngine;

public class PlayerAnimationController : AnimationController
{
    GameObject parent; // PlayerAnimationController will be a child of the Player prefab
    PlayerController player; // This will be a component of the Player gameobject
    // SpriteRenderer spriteRenderer;
    // HealthBar healthBar;
    JumpAbility jumpAbility;
    DashAbility dashAbility;
    StompAbility stompAbility;
    WallJumpAbility wallJumpAbility;
    PlayerAttack playerAttack;

    protected override void Awake()
    {
        base.Awake();

        // First get the parent
        parent = transform.parent.gameObject;
        player = parent.GetComponent<PlayerController>();
        // healthBar = parent.GetComponent<HealthBar>();

        // spriteRenderer = parent.GetComponentInChildren<SpriteRenderer>();
        playerAttack = parent.GetComponentInChildren<PlayerAttack>();
        jumpAbility = parent.GetComponentInChildren<JumpAbility>();
        dashAbility = parent.GetComponentInChildren<DashAbility>();
        stompAbility = parent.GetComponentInChildren<StompAbility>();
        wallJumpAbility = parent.GetComponentInChildren<WallJumpAbility>();
    }

    void Start()
    {
        SubscribeToEvents();
    }

    private void SubscribeToEvents()
    {
        if (jumpAbility != null)
            jumpAbility.OnDoubleJump += PlayDoubleJump;
        if (playerAttack != null)
        {
            playerAttack.OnAttackStart += StartAttack;
            playerAttack.OnPowerAttack += PowerAttackAnimation;
            playerAttack.OnAttackEnd += EndAttack;
        }
    }

    private void UnsubscribeFromEvents()
    {
        if (jumpAbility != null)
            jumpAbility.OnDoubleJump -= PlayDoubleJump;
        if (playerAttack != null)
        {
            playerAttack.OnAttackStart -= StartAttack;
            playerAttack.OnPowerAttack -= PowerAttackAnimation;
            playerAttack.OnAttackEnd -= EndAttack;
        }
    }

    void Update()
    {
        animator.SetFloat("horizontalMovement", Mathf.Abs(player.horizontalMovementValue));
        animator.SetFloat("verticalMovement", player.verticalMovementValue);
        animator.SetBool("isGrounded", player.isGrounded);
        animator.SetBool("isDucking", player.isCrouching);
        animator.SetBool("isCrouching", player.isCrouching);
        if(dashAbility != null) animator.SetBool("isDashing", dashAbility.isDashing);
        if(stompAbility != null) animator.SetBool("isStomping", stompAbility.isStomping);

        if (wallJumpAbility != null)
        {
            if (wallJumpAbility.isWallSliding)
            {
                animator.SetBool("onWall", true);
            }
            else
            {
                animator.SetBool("onWall", false);
            }
        }
    }

    void PlayDoubleJump(object sender, EventArgs e)
    {
        animator.SetTrigger("doubleJump");
    }

    void StartAttack(object sender, EventArgs e)
    {
        animator.SetTrigger("attack");
    }

    void PowerAttackAnimation(object sender, EventArgs e)
    {
        animator.SetTrigger("powerAttack");
    }

    void EndAttack(object sender, EventArgs e) { }

    public override void TakeDamageAnimation()
    {
        InputController.Instance.LockPlayerInput();
        animator.SetTrigger("takeDamage");
        ApplyKnockback();
    }

    private void ApplyKnockback()
    {
        player.DisableMovement();
        float knockbackForce = 2f;
        int knockbackDirection = -player.facingDirection;
        player.LockFacingDirection(player.facingDirection, 2);
        player.SetHorizontalVelocity(knockbackDirection * knockbackForce);
        player.rigidBody.linearVelocity = new Vector2(knockbackDirection * knockbackForce, 0f);

        StartCoroutine(EndTakeDamageAfterDelay(0.3f));
    }

    private IEnumerator EndTakeDamageAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        EndTakeDamage();
    }

    public void EndTakeDamage()
    {
        player.SetHorizontalVelocity(0f);
        player.SetExternalSpeed(0f);
        player.rigidBody.linearVelocity = new Vector2(0f, player.rigidBody.linearVelocity.y);
        InputController.Instance.UnlockPlayerInput();
        player.EnableMovement();
        player.UnlockFacingDirection(2);
    }

    public override void PlayDeathAnimation()
    {
        InputController.Instance.LockPlayerInput();
        animator.SetTrigger("die");
    }

    private void OnDestroy()
    {
        UnsubscribeFromEvents();
    }
}
