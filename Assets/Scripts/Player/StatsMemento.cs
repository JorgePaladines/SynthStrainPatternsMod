/// <summary>
/// DESIGN PATTERN: Memento (Memento)
/// Represents a snapshot of the EntityStats state at a given moment in time.
/// </summary>
public class StatsMemento
{
    public float HealthModifier { get; }
    public float DefenseModifier { get; }
    public float AttackModifier { get; }
    public float AttackMultiplier { get; }
    public float SpeedModifier { get; }

    public StatsMemento(float health, float defense, float attack, float multiplier, float speed)
    {
        HealthModifier = health;
        DefenseModifier = defense;
        AttackModifier = attack;
        AttackMultiplier = multiplier;
        SpeedModifier = speed;
    }
}