using UnityEngine;
using System;

/// <summary>
/// DESIGN PATTERN: Strategy and Observer (with Events)
/// This class defines the base stats for an entity (player, enemy, obstacle) and allows for dynamic modification of those stats through modifiers (from equipment and buffs).
/// Used as a component on any GameObject that requires health, attack, or defense stats.
/// Currently no concrete strategies are implemented, but the structure allows for easily adding different calculation strategies for stats in the future (like different formulas for how attack is calculated based on buffs or enemy types)
/// It also provides events that other systems can subscribe to for reacting to specific stat changes (UI updates, gameplay effects, etc)
/// </summary>

public class EntityStats : MonoBehaviour
{
    private IStatsModStrategy statsModStrategy;

    [Header("Base Stats")]
    [SerializeField] private float baseHealth = 400f;
    [SerializeField] private float baseDefense = 5f;
    [SerializeField] private float baseAttack = 10f;

    public float BaseHealth => baseHealth;
    public float BaseDefense => baseDefense;
    public float BaseAttack => baseAttack;
    
    // Calculated stats
    public float TotalHealth => statsModStrategy.TotalHealth;
    public float TotalDefense => statsModStrategy.TotalDefense;
    public float TotalAttack => statsModStrategy.TotalAttack;
    public float TotalSpeedModifier => statsModStrategy.TotalSpeedModifier;
    
    public event EventHandler<StatChangedEventArgs> OnHealthChanged;
    public event EventHandler<StatChangedEventArgs> OnDefenseChanged;
    public event EventHandler<StatChangedEventArgs> OnAttackChanged;
    public event EventHandler<StatChangedEventArgs> OnSpeedChanged;

    private void Awake()
    {
        statsModStrategy = new DefaultStatsModifier(this);
    }

    public void SetStatsModStrategy(IStatsModStrategy strategy)
    {
        statsModStrategy = strategy;
    }

    public void ChangeBaseHealth(float amount)
    {
        float oldHealth = TotalHealth;
        baseHealth = amount;
        OnHealthChanged?.Invoke(this, new StatChangedEventArgs(oldHealth, TotalHealth));
    }

    public void AddHealthModifier(float amount)
    {
        float oldHealth = statsModStrategy.AddHealthModifier(amount);
        OnHealthChanged?.Invoke(this, new StatChangedEventArgs(oldHealth, TotalHealth));
    }

    // public void RemoveHealthModifier(float amount)
    // {
    //     float oldHealth = TotalHealth;
    //     healthModifier -= amount;
    //     OnHealthChanged?.Invoke(this, new StatChangedEventArgs(oldHealth, TotalHealth));
    // }
    
    public void AddAttackModifier(float amount)
    {
        float oldAttack = statsModStrategy.AddAttackModifier(amount);
        OnAttackChanged?.Invoke(this, new StatChangedEventArgs(oldAttack, TotalAttack));
    }
    
    // public void RemoveAttackModifier(float amount)
    // {
    //     float oldAttack = TotalAttack;
    //     attackModifier -= amount;
    //     OnAttackChanged?.Invoke(this, new StatChangedEventArgs(oldAttack, TotalAttack));
    // }

    public void SetAttackMultiplier(float multiplier)
    {
        float oldAttack = statsModStrategy.SetAttackMultiplier(multiplier);
        OnAttackChanged?.Invoke(this, new StatChangedEventArgs(oldAttack, TotalAttack));
    }

    public void AddDefenseModifier(float amount)
    {
        float oldDefense = statsModStrategy.AddDefenseModifier(amount);
        OnDefenseChanged?.Invoke(this, new StatChangedEventArgs(oldDefense, TotalDefense));
    }
    
    // public void RemoveDefenseModifier(float amount)
    // {
    //     float oldDefense = TotalDefense;
    //     defenseModifier -= amount;
    //     OnDefenseChanged?.Invoke(this, new StatChangedEventArgs(oldDefense, TotalDefense));
    // }

    public void SetSpeedModifier(float modifier)
    {
        float oldSpeed = statsModStrategy.SetSpeedModifier(modifier);
        OnSpeedChanged?.Invoke(this, new StatChangedEventArgs(oldSpeed, TotalSpeedModifier));
    }
    
    // public void ResetModifiers()
    // {
    //     defenseModifier = 0f;
    //     attackModifier = 0f;
    // }

    /// <summary>
    /// DESIGN PATTERN: Memento (Originator)
    /// This allows us to save the current state of the stats (modifiers) and restore it later.
    /// This is useful for temporary buffs that need to be reverted after they expire, or for saving/loading game state.
    /// </summary>
    /// <returns></returns>
    public StatsMemento SaveState()
    {
        return new StatsMemento(
            statsModStrategy.healthModifier, 
            statsModStrategy.defenseModifier, 
            statsModStrategy.attackModifier, 
            statsModStrategy.attackMultiplier, 
            statsModStrategy.speedModifier
        );
    }
    
    /// <summary>
    /// Restores the stats to a previous state saved in a memento.
    /// This will trigger the stat changed events, allowing any subscribed systems to react to the change (like updating the UI).
    /// </summary>
    /// <param name="memento">The memento containing the saved state of the stats</param>
    public void RestoreState(StatsMemento memento)
    {
        float oldHealth = TotalHealth;
        float oldDefense = TotalDefense;
        float oldAttack = TotalAttack;
        float oldSpeed = TotalSpeedModifier;

        statsModStrategy.healthModifier = memento.HealthModifier;
        statsModStrategy.defenseModifier = memento.DefenseModifier;
        statsModStrategy.attackModifier = memento.AttackModifier;
        statsModStrategy.attackMultiplier = memento.AttackMultiplier;
        statsModStrategy.speedModifier = memento.SpeedModifier;

        OnHealthChanged?.Invoke(this, new StatChangedEventArgs(oldHealth, TotalHealth));
        OnDefenseChanged?.Invoke(this, new StatChangedEventArgs(oldDefense, TotalDefense));
        OnAttackChanged?.Invoke(this, new StatChangedEventArgs(oldAttack, TotalAttack));
        OnSpeedChanged?.Invoke(this, new StatChangedEventArgs(oldSpeed, TotalSpeedModifier));
    }
}

public class StatChangedEventArgs : EventArgs
{
    public float OldValue { get; }
    public float NewValue { get; }
    
    public StatChangedEventArgs(float oldValue, float newValue)
    {
        OldValue = oldValue;
        NewValue = newValue;
    }
}