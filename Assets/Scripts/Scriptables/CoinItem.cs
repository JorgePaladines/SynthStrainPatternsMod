using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Coin Item", fileName = "CoinItem")]
public class CoinItem : ItemData
{
    public override ItemType itemType => ItemType.Coin;
    public int amount;
}