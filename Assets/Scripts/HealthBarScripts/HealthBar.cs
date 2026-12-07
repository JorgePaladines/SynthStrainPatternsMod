using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// This is used as an easy way to have a dropdown for the attribute type in the inspector.
/// </summary>
public enum AttributeType
{
    Neutral,
    Fire,
    Water,
    Ice,
}

/// <summary>
/// DESIGN PATTERN: Observer (with Events) and Subject
/// This class implements the Subject role from the Observer pattern by providing events that other systems can subscribe to for reacting to specific health-related actions (e.g., damage taken, invulnerability state changes, death).
/// It also manages the health state of an entity, including taking damage, healing, applying temporary health boosts, and handling invulnerability.
/// The HealthBar class allows for a decoupled architecture where health management is centralized, and other systems can respond to health events without needing direct references to the health system.
/// </summary>

[RequireComponent(typeof(EntityStats))]
public class HealthBar : MonoBehaviour
{
    private EntityStats stats;

    /// <summary>
    /// DESIGN PATTERN: Bridge (Abstraction)
    /// The attribute type of the entity, used for damage calculation and interactions with player abilities
    /// So the HealthBar acts as an indirect Abstraction since it will be a component of either a player or an enemy,
    /// and the attribute will be used in the damage calculation of player abilities, which is the Implementor side of the Bridge Design Pattern.
    /// </summary>
    [SerializeField] private AttributeType attributeType = AttributeType.Neutral;
    [SerializeReference] private ITypeAttribute attribute;
    public ITypeAttribute Attribute => attribute;

    private AnimationController animationController;
    private SpriteRenderer spriteRenderer;
    private Material materialInstance;
    private float maxHealth;
    private float currentHealth;
    [field: SerializeField] private bool isInvulnerable;
    [field: SerializeField] public float invulnerabilityDuration { get; protected set; } = 2f;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsInvulnerable => isInvulnerable;

    [field: SerializeField] public LayerMask damageLayers { get; protected set; }

    public EventHandler<float> OnDamageTaken;
    public EventHandler InvulnerabilityStarted;
    public EventHandler InvulnerabilityEnded;
    public EventHandler EntityDeath;
    public EventHandler<float> OnHealthChanged;

    private void Awake()
    {
        stats = GetComponent<EntityStats>();
        animationController = GetComponent<AnimationController>();
        if (animationController == null)
        {
            animationController = GetComponentInChildren<AnimationController>();
        }
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
        if (spriteRenderer != null)
        {
            materialInstance = spriteRenderer.material;
        }

        maxHealth = stats.TotalHealth;
        currentHealth = stats.TotalHealth;
        isInvulnerable = false;

        // Initialize attribute based on enum selection
        attribute = attributeType switch
        {
            AttributeType.Neutral => new NeutralAttribute(),
            AttributeType.Fire => new FireAttribute(),
            AttributeType.Water => new WaterAttribute(),
            AttributeType.Ice => new IceAttribute(),
            _ => new NeutralAttribute()
        };
    }

    /// <summary>
    /// Clean up the material instance to prevent memory leaks
    /// </summary>
    private void OnDestroy()
    {
        if (materialInstance != null)
        {
            Destroy(materialInstance);
        }
    }

    /// <summary>
    /// Changes the EntityStats reference and updates health values accordingly
    /// To make sure the HealthBar is the Context of the Strategy Design Pattern.
    /// No currentHealth change since it could be used at runtime.
    /// Could separately call the RestoreHealthToMax method if we want to change currentHealth to maxHealth when stats are changed.
    /// </summary>
    public void ChangeStats(EntityStats newStats)
    {
        stats = newStats;
        maxHealth = stats.TotalHealth;
    }

    /// <summary>
    /// Changes the current health by a specified amount
    /// </summary>
    public float ChangeHealth(float amount)
    {
        float healthToChange = currentHealth + amount;
        currentHealth = Mathf.Clamp(healthToChange, 0, maxHealth);
        return currentHealth;
    }

    /// <summary>
    /// Heals the entity by a specified amount
    /// </summary>
    public void Heal(float amount)
    {
        ChangeHealth(amount);
        OnHealthChanged?.Invoke(this, currentHealth);
    }

    /// <summary>
    /// Restores health to maximum value
    /// </summary>
    public void RestoreHealthToMax()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(this, currentHealth);
    }

    // /// <summary>
    // /// Applies a temporary health boost for a specified duration
    // /// </summary>
    // public void ApplyTemporaryHealthBoost(float amount, float duration) {
    //     StartCoroutine(TemporaryHealthBoostCoroutine(amount, duration));
    // }

    // /// <summary>
    // /// Coroutine to apply a temporary health boost
    // /// </summary>
    // private IEnumerator TemporaryHealthBoostCoroutine(float amount, float duration) {
    //     stats.AddHealthModifier(amount);
    //     OnHealthChanged?.Invoke(this, currentHealth);
    //     yield return new WaitForSeconds(duration);
    //     stats.RemoveHealthModifier(amount);
    //     OnHealthChanged?.Invoke(this, currentHealth);
    // }

    /// <summary>
    /// Applies damage to the entity, considering invulnerability state
    /// </summary>
    public void TakeDamage(float damageAmount)
    {
        if (isInvulnerable) return;

        ChangeHealth(-damageAmount);
        if (currentHealth > 0 && invulnerabilityDuration > 0)
        {
            StartCoroutine(InvulnerabilityCoroutine());
            animationController?.TakeDamageAnimation();
            if (spriteRenderer != null)
            {
                StartCoroutine(FlashSprite());
            }
            OnDamageTaken?.Invoke(this, damageAmount);
        }
        else if (currentHealth <= 0)
        {
            isInvulnerable = true; // Prevent further damage
            OnDeath();
        }
    }

    /// <summary>
    /// Sets invulnerability state directly
    /// </summary>
    public void SetInvulnerability(bool value)
    {
        isInvulnerable = value;
    }

    /// <summary>
    /// Coroutine to handle temporary invulnerability
    /// </summary>
    private IEnumerator InvulnerabilityCoroutine()
    {
        InvulnerabilityStarted?.Invoke(this, EventArgs.Empty);

        isInvulnerable = true;
        yield return new WaitForSeconds(invulnerabilityDuration);
        isInvulnerable = false;

        InvulnerabilityEnded?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Coroutine to flash the sprite during invulnerability
    /// </summary>
    private IEnumerator FlashSprite()
    {
        if (materialInstance == null) yield break;

        // Flash effect using material property
        Color originalColor = materialInstance.GetColor("_Color");
        float flashDuration = invulnerabilityDuration;
        float flashInterval = 0.1f;
        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            materialInstance.SetColor("_Color", Color.white);
            materialInstance.SetFloat("_Amount", 1f);
            yield return new WaitForSeconds(flashInterval);
            materialInstance.SetColor("_Color", originalColor);
            materialInstance.SetFloat("_Amount", 0f);
            yield return new WaitForSeconds(flashInterval);
            elapsed += flashInterval * 2;
        }

        // Ensure additive tint is cleared
        materialInstance.SetColor("_Color", originalColor);
        materialInstance.SetFloat("_Amount", 0f);
    }

    /// <summary>
    /// Handles entity death
    /// </summary>
    private void OnDeath()
    {
        if (animationController != null)
        {
            animationController.PlayDeathAnimation();
        }

        // Send death event to other systems if needed
        EntityDeath?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Detects collisions with damage layers
    /// </summary>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsLayerInMask(other.gameObject.layer, damageLayers))
        {
            EntityStats attackerStats = other.GetComponent<EntityStats>();
            if (attackerStats == null)
            {
                attackerStats = other.GetComponentInParent<EntityStats>();
            }
            if (attackerStats)
            {
                float finalDamage = CalculateDamage(attackerStats.TotalAttack, stats.TotalDefense, attackerStats, attribute);
                TakeDamage(finalDamage);
            }
            else
            {
                Debug.Log("No EntityStats found on attacker: " + other.gameObject.name);
            }
        }
    }

    /// <summary>
    /// Checks if a layer is included in a LayerMask
    /// </summary>
    private bool IsLayerInMask(int layer, LayerMask layerMask)
    {
        return (layerMask & (1 << layer)) != 0;
    }

    /// <summary>
    /// Calculates final damage after defense reduction
    /// </summary>
    /// <param name="rawDamage">Base damage from attacker</param>
    /// <param name="defense">Defender's total defense</param>
    /// <returns>Final damage to apply</returns>
    public static float CalculateDamage(float rawDamage, float defense, EntityStats damager, ITypeAttribute attribute)
    {
        // Formula: damage = rawDamage * (100 / (100 + defense))
        // This creates diminishing returns - more defense = less effective
        float damageReduction = 100f / (100f + defense);
        float finalDamage = rawDamage * damageReduction * attribute.GetDamageMultiplier(damager);

        // Ensure minimum 1 damage
        return Mathf.Max(1f, finalDamage);
    }
}