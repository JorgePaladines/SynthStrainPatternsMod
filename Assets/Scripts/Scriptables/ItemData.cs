using UnityEngine;

public enum ItemType
{
    Consumable,
    Equipment,
    KeyItem,
    Coin
}

/// <summary>
/// DESIGN PATTERN: MVC (Model)
/// This class serves as the Model in the MVC pattern for the inventory system.
/// It defines the data structure for items in the game, including their properties such as name, description, icon, price, and type.
/// </summary>

[System.Serializable]
public abstract class ItemData : ScriptableObject
{
    public Sprite itemIcon;
    public string itemName;
    public string itemDescription;
    public int buyPrice;
    public abstract ItemType itemType { get; }
}
