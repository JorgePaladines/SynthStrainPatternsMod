using UnityEngine;

public class FireAttribute : ITypeAttribute
{
    public string AttributeName => "Fire";
    public ITypeAttribute[] EffectiveAgainst => new ITypeAttribute[] { new IceAttribute() };
    public ITypeAttribute[] WeakAgainst => new ITypeAttribute[] { new WaterAttribute() };

    public float GetDamageMultiplier(EntityStats damager){
        // Get the damager's attribute
        HealthBar damagerHealthBar = damager.GetComponent<HealthBar>();
        if (damagerHealthBar == null)
            return 1f;

        string damagerAttributeName = damagerHealthBar.Attribute.AttributeName;

        // Check if effective against damager
        foreach (ITypeAttribute effectiveType in EffectiveAgainst)
        {
            if (effectiveType.AttributeName == damagerAttributeName)
                return 0.5f;
        }

        // Check if weak against damager
        foreach (ITypeAttribute weakType in WeakAgainst)
        {
            if (weakType.AttributeName == damagerAttributeName)
                return 1.5f;
        }

        // Neutral matchup (1x damage)
        return 1f;
    }
}