using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Key Item", fileName = "KeyItem")]
public class KeyItem : ItemData
{
    public override ItemType itemType => ItemType.KeyItem;
}