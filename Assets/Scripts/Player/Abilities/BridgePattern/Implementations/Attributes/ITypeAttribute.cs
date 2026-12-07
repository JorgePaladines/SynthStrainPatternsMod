/// <summary>
/// DESIGN PATTERN: Bridge (Implementation Interface)
/// The attribute type defines how the damage between entities is calculated.
/// Different implementations can provide different damage calculation logic based on the attributes of the player and the enemy.
/// </summary>
public interface ITypeAttribute
{
    string AttributeName { get; }
    ITypeAttribute[] EffectiveAgainst { get; }
    ITypeAttribute[] WeakAgainst { get; }
    float GetDamageMultiplier(EntityStats damager);
}