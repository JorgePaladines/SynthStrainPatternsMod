using UnityEngine;

public class WaterAttribute : ITypeAttribute
{
    public string AttributeName => "Water";
    public ITypeAttribute[] EffectiveAgainst => new ITypeAttribute[] { new FireAttribute() };
    public ITypeAttribute[] WeakAgainst => new ITypeAttribute[] { new IceAttribute() };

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
                return 1.2f;
        }

        // Neutral matchup (1x damage)
        return 1f;
    }
}
