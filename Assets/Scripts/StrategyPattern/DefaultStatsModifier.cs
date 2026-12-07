using UnityEngine;
using System;

/// <summary>
/// DESIGN PATTERN: Strategy
/// This class implements the IStatsModStrategy interface to provide a default way of calculating total stats based on base values and modifiers.
/// </summary>
public class DefaultStatsModifier : IStatsModStrategy
{
    EntityStats entityStats;

    public float healthModifier { get; set; }
    public float defenseModifier { get; set; }
    public float attackModifier { get; set; }
    public float attackMultiplier { get; set; }
    public float speedModifier { get; set; }

    // Variables to be set by the strategy methods and used for calculating total stats
    private float totalHealth;
    private float totalAttack;
    private float totalDefense;
    private float totalSpeedModifier;

    public float TotalHealth => entityStats.BaseHealth + healthModifier;
    public float TotalAttack => (entityStats.BaseAttack + attackModifier) * attackMultiplier;
    public float TotalDefense => entityStats.BaseDefense + defenseModifier;
    public float TotalSpeedModifier => speedModifier;

    public DefaultStatsModifier(EntityStats stats)
    {
        entityStats = stats;
        
        healthModifier = 0f;
        defenseModifier = 0f;
        attackModifier = 0f;
        attackMultiplier = 1f;
        speedModifier = 1f;
    }

    public float AddHealthModifier(float amount)
    {
        float oldHealth = TotalHealth;
        healthModifier += amount;
        return oldHealth;
    }

    public float AddAttackModifier(float amount)
    {
        float oldAttack = TotalAttack;
        attackModifier += amount;
        return oldAttack;
    }

    public float SetAttackMultiplier(float multiplier)
    {
        float oldAttack = TotalAttack;
        attackMultiplier = multiplier;
        return oldAttack;
    }

    public float AddDefenseModifier(float amount)
    {
        float oldDefense = TotalDefense;
        defenseModifier += amount;
        return oldDefense;
    }

    public float SetSpeedModifier(float modifier)
    {
        float oldSpeed = TotalSpeedModifier;
        speedModifier = modifier;
        return oldSpeed;
    }
}
