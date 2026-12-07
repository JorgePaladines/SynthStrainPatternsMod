using UnityEngine;

public class IceAttribute : ITypeAttribute
{
    public string AttributeName => "Ice";
    public ITypeAttribute[] EffectiveAgainst => new ITypeAttribute[] { new WaterAttribute() };
    public ITypeAttribute[] WeakAgainst => new ITypeAttribute[] { new FireAttribute() };

    public float GetDamageMultiplier(EntityStats damager){
        // Get the damager's attribute
        HealthBar damagerHealthBar = damager.GetComponent<HealthBar>();
        if (damagerHealthBar == null)
            return 1f;

        string damagerAttributeName = damagerHealthBar.Attribute.AttributeName;

        // Check if effective against damager (0.5x damage)
        foreach (ITypeAttribute effectiveType in EffectiveAgainst)
        {
            if (effectiveType.AttributeName == damagerAttributeName)
                return 0.25f;
        }

        // Check if weak against damager (1.5x damage)
        foreach (ITypeAttribute weakType in WeakAgainst)
        {
            if (weakType.AttributeName == damagerAttributeName)
                return 1.5f;
        }

        // Neutral matchup (1x damage)
        return 1f;
    }
}
