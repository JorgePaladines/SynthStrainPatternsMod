using UnityEngine;

public class NeutralAttribute : ITypeAttribute
{
    public string AttributeName => "Neutral";
    public ITypeAttribute[] EffectiveAgainst => new ITypeAttribute[] { };
    public ITypeAttribute[] WeakAgainst => new ITypeAttribute[] { };

    public float GetDamageMultiplier(EntityStats damager){
        return 1f;
    }
}