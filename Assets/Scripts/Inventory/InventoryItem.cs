using UnityEngine;

/// <summary>
/// DESIGN PATTERN: MVC (Model)
/// This class serves as the Model in the MVC pattern for the inventory system.
/// </summary>
[System.Serializable]
public class InventoryItem
{
    public ItemData itemData { get; private set;}
    private int quantity;

    public InventoryItem(ItemData itemData, int quantity = 1)
    {
        this.itemData = itemData;
        this.quantity = quantity;
    }

    public ItemData ItemData => itemData;
    public int Quantity => quantity;
    public string ItemName => itemData.itemName;
    public Sprite ItemIcon => itemData.itemIcon;
    public ItemType ItemType => itemData.itemType;

    public void AddQuantity(int amount)
    {
        quantity += amount;
    }

    public void SetQuantity(int amount)
    {
        quantity = amount;
    }

    public void RemoveQuantity(int amount)
    {
        if (quantity >= amount)
        {
            quantity -= amount;
        }
        else {
            quantity = 0;
        }
    }

    public bool IsEmpty()
    {
        return quantity <= 0;
    }
}