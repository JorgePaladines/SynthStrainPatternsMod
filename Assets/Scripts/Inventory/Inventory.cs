using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// DESIGN PATTERN: Singleton and MVC (Controller)
/// This class uses a singleton pattern to ensure only one Inventory instance exists and can be accessed globally.
/// It also serves as the Controller in the MVC pattern for the inventory system, managing the state and behavior of the inventory.
/// The inventory is organized into three categories: consumables, equipment, and key items. It also tracks the player's coins and provides events for when items are added or removed.
/// </summary>
public class Inventory : MonoBehaviour
{
    // Singleton instance
    private static Inventory instance;
    public static Inventory Instance => instance;
    private PlayerController player;

    private List<InventoryItem> consumableItems = new List<InventoryItem>();
    private InventoryItem[] equipmentItems = new InventoryItem[2];
    private List<InventoryItem> keyItems = new List<InventoryItem>();

    public IReadOnlyList<InventoryItem> ConsumableItems => consumableItems.AsReadOnly();
    public IReadOnlyList<InventoryItem> KeyItems => keyItems.AsReadOnly();

    // Factories for creating inventory items
    private InventoryItemFactory itemFactory = new InventoryItemFactory();

    private int coins { get; set; }
    public int Coins => coins;

    public EventHandler NewItemAdded;
    public EventHandler ExistingItemAdded;
    public EventHandler ItemRemoved;
    // public EventHandler OnInventoryOpened;
    // public EventHandler OnInventoryClosed;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        player = FindFirstObjectByType<PlayerController>();

        // Set equipment slots with empty items
        EquipmentItem weaponData = ScriptableObject.CreateInstance<EquipmentItem>();
        weaponData.type = EquipmentType.Weapon;
        weaponData.amount = 0;
        weaponData.sellPrice = 0;
        equipmentItems[0] = new InventoryItem(weaponData, 1);

        EquipmentItem armorData = ScriptableObject.CreateInstance<EquipmentItem>();
        armorData.type = EquipmentType.Armor;
        armorData.amount = 0;
        armorData.sellPrice = 0;
        equipmentItems[1] = new InventoryItem(armorData, 1);

        coins = 0;
    }

    /// <summary>
    /// Adds an item to the inventory. If the item already exists, increases its quantity.
    /// </summary>
    /// <param name="itemData">The data of the item to add</param>
    /// <param name="quantity">The quantity of the item to add</param>
    public InventoryItem AddItem(ItemData itemData, int quantity = 1)
    {
        // Determine what type of item is being added
        ItemType itemType = itemData.itemType;

        if (itemType == ItemType.Consumable)
        {
            // Check if item already exists in inventory
            InventoryItem existingItem = consumableItems.Find(i => i.ItemData == itemData);
            if (existingItem != null)
            {
                existingItem.AddQuantity(quantity);
                ExistingItemAdded?.Invoke(existingItem, EventArgs.Empty);
                return existingItem;
            }
            else
            {
                // Create new inventory item using the factory
                InventoryItem newConsumable = itemFactory.CreateInventoryItem(itemData, quantity);
                consumableItems.Add(newConsumable);
                NewItemAdded?.Invoke(newConsumable, EventArgs.Empty);
                return newConsumable;
            }
        }

        if (itemType == ItemType.Equipment)
        {
            // Create new inventory item using the factory
            InventoryItem newEquipmentItem = itemFactory.CreateInventoryItem(itemData);
            EquipmentItem equipmentItemData = newEquipmentItem.ItemData as EquipmentItem;
            if (equipmentItemData != null)
            {
                int slotIndex = equipmentItemData.type == EquipmentType.Weapon ? 0 : 1;
                equipmentItems[slotIndex] = newEquipmentItem;
                NewItemAdded?.Invoke(equipmentItems[slotIndex], EventArgs.Empty);
                equipmentItemData.EquipOn(player);
                return equipmentItems[slotIndex];
            }
        }

        if (itemType == ItemType.KeyItem)
        {
            InventoryItem existingItem = keyItems.Find(i => i.ItemData == itemData);
            if (existingItem == null)
            {
                // Create new inventory item using the factory
                InventoryItem newKeyItem = itemFactory.CreateInventoryItem(itemData);
                keyItems.Add(newKeyItem);
                NewItemAdded?.Invoke(newKeyItem, EventArgs.Empty);
                return newKeyItem;
            }
        }

        if (itemType == ItemType.Coin)
        {
            // Create new inventory item using the factory
            InventoryItem newCoinItem = itemFactory.CreateInventoryItem(itemData, 1);
            CoinItem coinItemData = newCoinItem.ItemData as CoinItem;
            AddCoins(coinItemData.amount * quantity);
            NewItemAdded?.Invoke(newCoinItem, EventArgs.Empty);
            return null;
        }

        return null;
    }

    /// <summary>
    /// Removes an item from the inventory
    /// </summary>
    /// <param name="item">The inventory item to remove</param>
    public void RemoveItem(InventoryItem item)
    {
        if (consumableItems.Contains(item))
        {
            consumableItems.Remove(item);
            ItemRemoved?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Checks if the inventory contains a specific item
    /// </summary>
    public bool HasItem(ItemData itemData)
    {
        if (consumableItems != null)
        {
            foreach (var item in consumableItems)
            {
                if (item?.ItemData == itemData) return true;
            }
        }

        if (keyItems != null)
        {
            foreach (var item in keyItems)
            {
                if (item?.ItemData == itemData) return true;
            }
        }

        if (equipmentItems != null)
        {
            foreach (var item in equipmentItems)
            {
                if (item?.ItemData == itemData) return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Changes the amount of coins in the inventory
    /// </summary>
    /// <remarks> This method can be used to add or remove coins </remarks>
    public void AddCoins(int amount)
    {
        coins += amount;
    }

    /// <summary>
    /// Removes a specific amount of coins from the inventory
    /// </summary>
    public void RemoveCoins(int amount)
    {
        coins = Mathf.Max(0, coins - amount);
    }

    /// <summary>
    /// Sets the coins to a specific amount
    /// </summary>
    public void SetCoins(int amount)
    {
        coins = amount;
    }

    /// <summary>
    /// Gets the equipment item at the specified index (0 for weapon, 1 for armor)
    /// </summary>
    public InventoryItem GetEquipmentAtIndex(int index)
    {
        if (index >= 0 && index < equipmentItems.Length)
        {
            return equipmentItems[index];
        }
        return null;
    }
}