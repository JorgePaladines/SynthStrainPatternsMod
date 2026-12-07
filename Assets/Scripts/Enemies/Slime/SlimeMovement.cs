using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Slime))]
[RequireComponent(typeof(SlimeAnimationController))]
public class SlimeMovement : MonoBehaviour {
    private Slime slime;
    private float horizontalMovementValue;
    private float verticalMovementValue;
    public float HorizontalMovementValue => horizontalMovementValue;
    public float VerticalMovementValue => verticalMovementValue;
    public bool isJumping { get; private set; }
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float horizontalJumpForce = 3f;
    private float startTime;
    [SerializeField] [Range(0.01f, 3f)] float idleInterval;

    void Start() {
        slime = GetComponent<Slime>();
        startTime = Random.Range(0.5f, 3f);
        var direction = Random.Range(0, 2) * 2 - 1;
        slime.SetFacingDirection(direction);
        
        isJumping = false;
        Invoke("startIdleCycle", startTime);
    }

    void Update() {
        verticalMovementValue = slime.Rigidbody.linearVelocity.y;
        horizontalMovementValue = slime.Rigidbody.linearVelocity.x;
        
        HandleStateTransitions();
    }
    /// <summary>
    /// Handles transitions between different slime states based on movement and environment
    /// </summary>
    private void HandleStateTransitions() {
        // Reaching highest point of jump
        if (isJumping && !slime.isGrounded && slime.Rigidbody.linearVelocity.y <= 0.5 && slime.slimeState == Slime.SlimeState.Jumping) {
            SetState(Slime.SlimeState.ToFall);
        }

        // Landing detection
        if (!slime.wasGrounded && slime.isGrounded && isJumping) {
            LandingSequence();
        }
    }

    /// <summary>
    /// Sets the slime's state and updates colliders accordingly
    /// </summary>
    private void SetState(Slime.SlimeState newState) {
        slime.SetSlimeState(newState);

        if(newState == Slime.SlimeState.Idle || newState == Slime.SlimeState.JumpStart || newState == Slime.SlimeState.Landing){
            slime.EnableBodyCollider();
            slime.DisableDamageCollider();
        } else {
            slime.DisableBodyCollider();
            slime.EnableDamageCollider();
        }
    }

    /// <summary>
    /// Sets the slime to idle state and starts the idle cycle
    /// </summary>
    public void Idle(){
        SetState(Slime.SlimeState.Idle);
        startIdleCycle();
    }

    /// <summary>
    /// Starts the idle cycle coroutine
    /// </summary>
    public void startIdleCycle(){
        StartCoroutine(IdleCycle());
    }

    /// <summary>
    /// Coroutine for idle waiting before jumping
    /// </summary>
    private IEnumerator IdleCycle() {
        yield return new WaitForSeconds(idleInterval);
        SetState(Slime.SlimeState.JumpStart);
    }

    /// <summary>
    /// Performs the jump action and sets the appropriate state
    /// </summary>
    public void PerformJump() {
        SetState(Slime.SlimeState.Jumping);
        
        // Apply jump force
        slime.SetLinearVelocity(new Vector2(horizontalJumpForce * slime.facingDirection, jumpForce));
        isJumping = true;

        if(slime.canAttack){
            slime.SetIsAttacking(true);
        }
    }

    /// <summary>
    /// Sets the slime to falling state
    /// </summary>
    public void StayFalling(){
        SetState(Slime.SlimeState.Falling);
    }

    /// <summary>
    /// Handles the landing sequence and state transition
    /// </summary>
    private void LandingSequence() {
        isJumping = false;
        slime.SetIsAttacking(false);
        SetState(Slime.SlimeState.Landing);
        
        // Stop horizontal movement when landing
        slime.SetLinearVelocity(new Vector2(0, slime.Rigidbody.linearVelocity.y));
    }

    /// <summary>
    /// Sets the slime to landing state
    /// </summary>
    public void ForceLandingAnimation() {
        SetState(Slime.SlimeState.Landing);
    }

    /// <summary>
    /// Handles collision events for the slime
    /// </summary>
    private void OnCollisionEnter2D(Collision2D collision) {
        int collidedLayer = collision.gameObject.layer;
        LayerMask targetLayers = LayerMask.GetMask("Player", "LevelGeometry");

        // Bounce off obstacles during jump
        if (isJumping && targetLayers == (targetLayers | (1 << collidedLayer)) && slime.isObstacleAhead) {
            slime.FlipDirection();
            slime.SetLinearVelocity(new Vector2(0f, slime.Rigidbody.linearVelocity.y));
            slime.SetLinearVelocity(new Vector2(slime.facingDirection * horizontalJumpForce, slime.Rigidbody.linearVelocity.y));
        }
    }
}