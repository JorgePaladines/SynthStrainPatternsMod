using System;
using UnityEngine;

public class Skeleton : Enemy
{
    [SerializeField] private GameObject playerInFrontPoint;
    [SerializeField] private float playerInFrontLength = 5f;
    [field: SerializeField] public bool playerInFront { get; private set; } = false;
    public GameObject PlayerInFrontPoint => playerInFrontPoint;
    public float PlayerInFrontLength => playerInFrontLength;


    /// <summary>
    /// Defines the various states a slime can be in
    /// </summary>
    /// <remarks>Inherits from EnemyState for common states</remarks>
    public enum SkeletonState
    {
        Idle = EnemyState.Idle,
        HitDamage = EnemyState.HitDamage,
        Death = EnemyState.Death,
        Walking,
        Chasing,
        Reacting,
        Attacking
    }

    [field: SerializeField] public SkeletonState skeletonState { get; private set; }

    public event Action<SkeletonState> SkeletonStateChanged;

    protected override void SubscribeToEvents()
    {
        base.SubscribeToEvents();
        if (enemyDetectPlayer != null)
        {
            enemyDetectPlayer.PlayerDetected += (s, e) => OnPlayerDetected();
            enemyDetectPlayer.PlayerLost += (s, e) => OnPlayerLost();
        }
    }

    protected override void UnsubscribeFromEvents()
    {
        base.UnsubscribeFromEvents();
        if (enemyDetectPlayer != null)
        {
            enemyDetectPlayer.PlayerDetected -= (s, e) => OnPlayerDetected();
            enemyDetectPlayer.PlayerLost -= (s, e) => OnPlayerLost();
        }
    }

    protected override void Update()
    {
        base.Update();
        CheckForPlayer();
    }

    /// <summary>
    /// Sets the current skeleton state and invokes the state changed event
    /// </summary>
    public void SetSkeletonState(SkeletonState state)
    {
        skeletonState = state;
        SkeletonStateChanged?.Invoke(state);
    }

    private void CheckForPlayer()
    {
        Vector2 direction = facingDirection == 1 ? Vector2.right : Vector2.left;

        RaycastHit2D hit = Physics2D.Raycast(
            playerInFrontPoint.transform.position,
            direction,
            playerInFrontLength,
            playerLayer
        );

        playerInFront = hit.collider != null;
    }

    protected override void OnPlayerDetected()
    {
        base.OnPlayerDetected();
        if (skeletonState != SkeletonState.Death)
        {
            SetSkeletonState(SkeletonState.Reacting);
        }
    }

    protected override void OnPlayerLost()
    {
        base.OnPlayerLost();
        if (skeletonState != SkeletonState.Death)
        {
            SetSkeletonState(SkeletonState.Idle);
        }
    }

    /// <summary>
    /// Wait for the death animation to finish before destroying the skeleton
    /// </summary>
    public override void OnDeath()
    {
        base.OnDeath();
        Destroy(gameObject, 2f);
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Vector2 direction = facingDirection == 1 ? Vector2.right : Vector2.left;
        Gizmos.color = playerInFront ? Color.red : Color.yellow;
        Gizmos.DrawLine(
            playerInFrontPoint.transform.position,
            (Vector2)playerInFrontPoint.transform.position + direction * playerInFrontLength
        );
    }
}
