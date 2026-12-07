using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Skeleton))]
[RequireComponent(typeof(SkeletonAnimationController))]
public class SkeletonMovement : MonoBehaviour
{
    private Skeleton skeleton;
    private SkeletonAnimationController skeletonAnimationController;
    [SerializeField] private float horizontalMovementValue;
    public float HorizontalMovementValue => horizontalMovementValue;

    [SerializeField] private BoxCollider2D playerDetectionCollider;

    private bool isChasing = false;

    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float chaseSpeed = 4f;

    private float stateTimer = 0f;
    private float nextStateChangeTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        skeleton = GetComponent<Skeleton>();
        skeletonAnimationController = GetComponent<SkeletonAnimationController>();

        var direction = Random.Range(0, 2) * 2 - 1;
        skeleton.SetFacingDirection(direction);

        nextStateChangeTime = Random.Range(1f, 3f);

        skeleton.SetSkeletonState(Skeleton.SkeletonState.Idle);

        SubscribeToEvents();
    }

    private void SubscribeToEvents()
    {
        skeleton.OnPlayerDetectedEvent += (sender, args) => HandlePlayerDetection();
        skeleton.OnPlayerLostEvent += (sender, args) => HandlePlayerLost();
    }

    private void UbsubscribeFromEvents()
    {
        skeleton.OnPlayerDetectedEvent -= (sender, args) => HandlePlayerDetection();
        skeleton.OnPlayerLostEvent -= (sender, args) => HandlePlayerLost();
    }

    // Update is called once per frame
    private void Update()
    {
        // if(!skeleton.isAttacking){
        //     skeleton.DeactivateHitBox();
        // }

        if(skeleton.playerInFront && isChasing && skeleton.skeletonState != Skeleton.SkeletonState.Attacking){
            StartAttacking();
        }

        switch (skeleton.skeletonState)
        {
            case Skeleton.SkeletonState.Idle:
                Idle();
                break;
            case Skeleton.SkeletonState.Walking:
                Walk();
                break;
            case Skeleton.SkeletonState.HitDamage:
                StopMovement();
                break;
            case Skeleton.SkeletonState.Reacting:
                ReactToPlayer();
                break;
            case Skeleton.SkeletonState.Chasing:
                Chase();
                break;
            case Skeleton.SkeletonState.Attacking:
                StopMovement();
                break;
            case Skeleton.SkeletonState.Death:
                StopMovement();
                break;
                // case Skeleton.SkeletonState.Chasing:
                //     Chase();
                //     break;
        }

        horizontalMovementValue = skeleton.Rigidbody.linearVelocity.x;
    }

    private void Idle()
    {
        if (skeleton.skeletonState != Skeleton.SkeletonState.Idle && !skeleton.playerInRange) return;

        StopMovement();

        stateTimer += Time.deltaTime;
        if (stateTimer >= nextStateChangeTime)
        {
            // 50% chance to flip direction, 50% chance to start walking
            if (Random.value > 0.5f)
            {
                skeleton.FlipDirection();
                stateTimer = 0f;
                nextStateChangeTime = Random.Range(1f, 3f);
            }
            else
            {
                skeleton.SetSkeletonState(Skeleton.SkeletonState.Walking);
                stateTimer = 0f;
                nextStateChangeTime = Random.Range(3f, 5f);
            }
        }
    }

    private void Walk()
    {
        if (skeleton.Rigidbody.bodyType == RigidbodyType2D.Static) return;
        if (skeleton.skeletonState != Skeleton.SkeletonState.Walking) return;

        if (skeleton.isObstacleAhead)
        {
            skeleton.SetSkeletonState(Skeleton.SkeletonState.Idle);
            stateTimer = 0f;
            nextStateChangeTime = Random.Range(1f, 3f);
            return;
        }

        skeleton.SetLinearVelocity(new Vector2(skeleton.facingDirection * moveSpeed, skeleton.Rigidbody.linearVelocity.y));

        stateTimer += Time.deltaTime;
        if (stateTimer >= nextStateChangeTime)
        {
            skeleton.SetSkeletonState(Skeleton.SkeletonState.Idle);
            stateTimer = 0f;
            nextStateChangeTime = Random.Range(1f, 3f);
        }
    }

    public void DetermineWhatToDo()
    {
        if (skeleton.playerInRange)
        {
            if(skeleton.playerInFront){
                StartAttacking();
            }
            else{
                StartChasing();
            }
        }
        else
        {
            skeleton.SetSkeletonState(Skeleton.SkeletonState.Idle);
        }
    }

    private void ReactToPlayer(){
        StopMovement();
        FacePlayer();
        skeletonAnimationController.SetTrigger("React");
    }

    private void StartChasing() {
        isChasing = true;
        skeleton.SetSkeletonState(Skeleton.SkeletonState.Chasing);
    }

    private void Chase()
    {
        if (skeleton.skeletonState != Skeleton.SkeletonState.Chasing) return;

        if (!skeleton.playerInRange)
        {
            skeleton.SetSkeletonState(Skeleton.SkeletonState.Idle);
            stateTimer = 0f;
            nextStateChangeTime = Random.Range(1f, 3f);
            return;
        }

        FacePlayer();
        skeleton.SetLinearVelocity(new Vector2(skeleton.facingDirection * chaseSpeed, skeleton.Rigidbody.linearVelocity.y));
    }

    private void FacePlayer(){
        Vector2 directionToPlayer = (skeleton.Player.transform.position - transform.position).normalized;
        skeleton.SetFacingDirection(directionToPlayer.x >= 0 ? 1 : -1);
    }

    private void StartAttacking()
    {
        isChasing = false;
        skeleton.SetIsAttacking(true);
        // skeletonAnimationController.SetTrigger("Attack");
        skeleton.SetSkeletonState(Skeleton.SkeletonState.Attacking);
    }

    private void StopMovement()
    {
        if (skeleton.Rigidbody.bodyType == RigidbodyType2D.Static) return;
        skeleton.SetLinearVelocity(new Vector2(0f, skeleton.Rigidbody.linearVelocity.y));
    }

    private void HandlePlayerDetection()
    {
        skeleton.SetSkeletonState(Skeleton.SkeletonState.Chasing);
    }

    private void HandlePlayerLost()
    {
        skeleton.SetSkeletonState(Skeleton.SkeletonState.Idle);
    }

    private void OnDestroy()
    {
        UbsubscribeFromEvents();
    }
}
