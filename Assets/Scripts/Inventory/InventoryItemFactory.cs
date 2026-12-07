using UnityEngine;

/// <summary>
/// DESIGN PATTERN: Abstract Factory
/// This class implements the Abstract Factory pattern to create different types of inventory items (consumables, equipment, key items, and coins) based on the item type.
/// </summary>

public interface IInventoryItemFactory
{
    InventoryItem CreateItem(ItemData itemData, int quantity = 1);
}

[System.Serializable]
public class InventoryItemFactory
{
    private IInventoryItemFactory consumableItemFactory;
    private IInventoryItemFactory equipmentItemFactory;
    private IInventoryItemFactory keyItemFactory;
    private IInventoryItemFactory coinItemFactory;

    public InventoryItemFactory()
    {
        consumableItemFactory = new ConsumableItemFactory();
        equipmentItemFactory = new EquipmentItemFactory();
        keyItemFactory = new KeyItemFactory();
        coinItemFactory = new CoinItemFactory();
    }

    /// <summary>
    /// Creates an inventory item based on the provided item data and quantity.
    /// The method uses the appropriate factory to create the item based on its type.
    /// </summary>    
    public InventoryItem CreateInventoryItem(ItemData itemData, int quantity = 1)
    {
        return itemData.itemType switch
        {
            ItemType.Consumable => consumableItemFactory.CreateItem(itemData, quantity),
            ItemType.Equipment => equipmentItemFactory.CreateItem(itemData, quantity),
            ItemType.KeyItem => keyItemFactory.CreateItem(itemData, quantity),
            ItemType.Coin => coinItemFactory.CreateItem(itemData, quantity),
            _ => null
        };
    }
}

public class ConsumableItemFactory : IInventoryItemFactory
{
    public InventoryItem CreateItem(ItemData itemData, int quantity = 1)
    {
        return new InventoryItem(itemData, quantity);
    }
}

public class EquipmentItemFactory : IInventoryItemFactory
{
    public InventoryItem CreateItem(ItemData itemData, int quantity = 1)
    {
        return new InventoryItem(itemData, 1);
    }
}

public class KeyItemFactory : IInventoryItemFactory
{
    public InventoryItem CreateItem(ItemData itemData, int quantity = 1)
    {
        return new InventoryItem(itemData, 1);
    }
}


public class CoinItemFactory : IInventoryItemFactory
{
    public InventoryItem CreateItem(ItemData itemData, int quantity = 1)
    {
        return new InventoryItem(itemData, quantity);
    }
}