using System;
using UnityEngine;

public class JumpAndDoubleImplementation : IAbilityImplementation
{
    private JumpAbstraction jumpAbility;

    [field: SerializeField] public float jumpSpeed { get; private set; } = 18f;
    [field: SerializeField] float doubleJumpMultiplier = 0.75f;
    [field: SerializeField] public bool canDoubleJump { get; private set; } = true;

    public JumpAndDoubleImplementation(JumpAbstraction ability)
    {
        jumpAbility = ability;
    }

    public void SubscribeToEvents(PlayerController player)
    {
        player.Landed += EnableDoubleJump;
    }

    public void UnsubscribeFromEvents(PlayerController player)
    {
        player.Landed -= EnableDoubleJump;
    }

    public bool CanExecute(PlayerController player)
    {
        if (player == null) return false;

        // Can jump if grounded or has double jump available
        return player.isGrounded || canDoubleJump;
    }

    public void OnAbilityStart(PlayerController player)
    {


        // // Enable gravity if disabled
        // Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        // if (rb != null && rb.gravityScale == 0)
        // {
        //     player.EnableGravity();
        // }

        // // Force exit crouch
        // player.ForceKeepCrouching(false);
    }

    public void Execute(PlayerController player)
    {
        jumpAbility.player.rigidBody.linearVelocity = new Vector2(jumpAbility.player.rigidBody.linearVelocity.x, 0f);
        jumpAbility.player.rigidBody.linearVelocity += new Vector2(0f, jumpSpeed);
        if (jumpAbility.player.rigidBody.gravityScale == 0)
        {
            jumpAbility.player.EnableGravity();
        }
        jumpAbility.player.ForceKeepCrouching(false);

        // Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        // if (rb == null) return;

        // // Determine jump force
        // float jumpForce = jumpSpeed;
        
        // if (!player.isGrounded && canDoubleJump)
        // {
        //     // Double jump
        //     jumpForce *= doubleJumpMultiplier;
        // }

        // // Reset vertical velocity and apply jump force
        // rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        // rb.linearVelocity += new Vector2(0f, jumpForce);
    }

    public void OnUpdate(PlayerController player)
    {
        if (jumpAbility.JumpPressed && InputController.Instance.jump.WasPressedThisFrame())
        {
            jumpAbility.TryUseAbility();
        }
        // Detect button release (canceled)
        else if (!jumpAbility.JumpPressed && jumpAbility.player.rigidBody.linearVelocity.y > 0)
        {
            jumpAbility.player.rigidBody.linearVelocity *= new Vector2(1f, 0.5f);
        }
    }

    public void OnAbilityEnd(PlayerController player)
    {
        // Nothing specific needed on end for standard jump
    }

    public void EnableDoubleJump(object sender = null, EventArgs e = null)
    {
        canDoubleJump = true;
    }

    public void DisableDoubleJump(object sender = null, EventArgs e = null)
    {
        canDoubleJump = false;
    }
}
