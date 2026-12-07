using UnityEngine;

public interface IUsableItem
{
    void UseOn(PlayerController player);
}

public enum ConsumableType
{
    Health,
    AttackBoost,
    DefenseBoost,
    SpeedBoost
}

[CreateAssetMenu(menuName = "Inventory/Consumable Item", fileName = "ConsumableItem")]
public class ConsumableItem : ItemData, IUsableItem
{
    public override ItemType itemType => ItemType.Consumable;

    [Header("Consumable Properties")]
    public ConsumableType type;
    public float amount;
    public int sellPrice;
    
    [ShowIf("type", ConsumableType.Health)]
    [Tooltip("Duration in seconds for boost effects")]
    public float duration;

    public void UseOn(PlayerController player)
    {
        PlayerEffect statusEffect = player.GetComponent<PlayerEffect>();
        if (statusEffect != null)
        {
            switch (type)
            {
                case ConsumableType.Health:
                    statusEffect.Heal(amount);
                    break;
                case ConsumableType.AttackBoost:
                    statusEffect.ApplyAttackBoost(amount, duration);
                    break;
                case ConsumableType.DefenseBoost:
                    statusEffect.ApplyDefenseBoost(amount, duration);
                    break;
                case ConsumableType.SpeedBoost:
                    statusEffect.ApplySpeedBoost(amount, duration);
                    break;
            }
        }
    }
}