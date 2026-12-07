using UnityEngine;

/// <summary>
/// DESIGN PATTERN: Strategy
/// Interface for stats modification strategy.
/// This allows for different implementations of how stats are modified, such as temporary buffs, equipment bonuses, or debuffs.
/// The EntityStats class will use an implementation of this interface to calculate total stats based on base values and modifiers.
/// </summary>
public interface IStatsModStrategy
{
    public float TotalHealth { get; }
    public float TotalDefense { get; }
    public float TotalAttack { get; }
    public float TotalSpeedModifier { get; }
    public float healthModifier { get; set;}
    public float defenseModifier { get; set;}
    public float attackModifier { get; set;}
    public float attackMultiplier { get; set;}
    public float speedModifier { get; set;}
    public float AddHealthModifier(float amount);
    public float AddAttackModifier(float amount);
    public float SetAttackMultiplier(float multiplier);
    public float AddDefenseModifier(float amount);
    public float SetSpeedModifier(float modifier);
}
