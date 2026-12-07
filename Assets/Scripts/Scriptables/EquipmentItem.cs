using UnityEngine;

public interface IEquipableItem
{
    void EquipOn(PlayerController player);
}

public enum EquipmentType
{
    Weapon,
    Armor,
}

[CreateAssetMenu(menuName = "Inventory/Equipment Item", fileName = "EquipmentItem")]
public class EquipmentItem : ItemData, IEquipableItem
{
    public override ItemType itemType => ItemType.Equipment;

    [Header("Equipment Properties")]
    public EquipmentType type;
    public float amount;
    public int sellPrice;

    public void EquipOn(PlayerController player)
    {
        if (player == null) return;

        PlayerEffect statusEffect = player.GetComponent<PlayerEffect>();
        if (statusEffect != null)
        {
            switch (type)
            {
                case EquipmentType.Weapon:
                    // statusEffect.EquipWeapon(amount);
                    break;
                case EquipmentType.Armor:
                    // statusEffect.EquipArmor(amount);
                    break;
            }
        }
    }
}