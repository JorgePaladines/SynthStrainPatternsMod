using System;
using UnityEngine;

public class Slime : Enemy
{
    private PolygonCollider2D bodyCollider;
    private CircleCollider2D damageCollider;
    public PolygonCollider2D BodyCollider => bodyCollider;
    public CircleCollider2D DamageCollider => damageCollider;

    /// <summary>
    /// Defines the various states a slime can be in
    /// </summary>
    /// <remarks>Inherits from EnemyState for common states</remarks>
    public enum SlimeState
    {
        Idle = EnemyState.Idle,
        HitDamage = EnemyState.HitDamage,
        Death = EnemyState.Death,
        JumpStart,
        Jumping,
        ToFall,
        Falling,
        Landing
    }

    [field: SerializeField] public SlimeState slimeState { get; private set; }

    public event Action<SlimeState> SlimeStateChanged;

    protected override void Awake()
    {
        base.Awake();
        bodyCollider = GetComponent<PolygonCollider2D>();
        damageCollider = GetComponent<CircleCollider2D>();
    }

    protected override void Start()
    {
        base.Start();
        bodyCollider.enabled = true;

        if (damageCollider != null)
        {
            damageCollider.enabled = false;
        }
    }

    /// <summary>
    /// Sets the current slime state and invokes the state changed event
    /// </summary>
    public void SetSlimeState(SlimeState state)
    {
        slimeState = state;
        SlimeStateChanged?.Invoke(state);
    }

    /// <summary>
    /// Override CheckDirection to prevent automatic direction changes from velocity
    /// Slime only changes direction on collision, not from movement
    /// </summary>
    protected override void CheckDirection()
    {
        // Do nothing - slime controls its own direction manually
    }

    /// <summary>
    /// Immediately destroys the slime upon death
    /// </summary>
    public override void OnDeath()
    {
        base.OnDeath();
        Destroy(gameObject);
    }

    public void EnableBodyCollider()
    {
        bodyCollider.enabled = true;
    }

    public void DisableBodyCollider()
    {
        bodyCollider.enabled = false;
    }

    public void EnableDamageCollider()
    {
        damageCollider.enabled = true;
    }

    public void DisableDamageCollider()
    {
        damageCollider.enabled = false;
    }
}