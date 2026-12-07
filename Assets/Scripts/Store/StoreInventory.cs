using System.Collections.Generic;
using System.Linq;

[System.Serializable]
public class StoreInventory
{    
    public string storeName;
    public List<StoreItem> consumableItems;
    public List<StoreItem> equipmentItems;
    public List<StoreItem> keyItems;

    public StoreInventory(StoreData storeData)
    {
        storeName = storeData.storeName;
        consumableItems = new List<StoreItem>();
        equipmentItems = new List<StoreItem>();
        keyItems = new List<StoreItem>();
        
        // Wrap each item with store-specific data
        foreach (StoreItem consumable in storeData.consumables)
            consumableItems.Add(new StoreItem(consumable.itemData as ConsumableItem, consumable.stock));
        
        foreach (StoreItem equip in storeData.equipment)
            equipmentItems.Add(new StoreItem(equip.itemData as EquipmentItem, equip.stock));
        
        foreach (StoreItem key in storeData.keyItems)
            keyItems.Add(new StoreItem(key.itemData as KeyItem, key.stock));
    }
    
    public bool PurchaseItem(ItemData itemData, int quantity = 1)
    {
        StoreItem storeItem = null;
        List<StoreItem> targetList = null;
        
        // Determine which list to search based on item type
        if (itemData is ConsumableItem)
        {
            storeItem = consumableItems.FirstOrDefault(i => i.itemData == itemData);
            targetList = consumableItems;
        }
        else if (itemData is EquipmentItem)
        {
            storeItem = equipmentItems.FirstOrDefault(i => i.itemData == itemData);
            targetList = equipmentItems;
        }
        else if (itemData is KeyItem)
        {
            storeItem = keyItems.FirstOrDefault(i => i.itemData == itemData);
            targetList = keyItems;
        }
        
        if (storeItem == null) return false;
        
        // Check stock
        if (storeItem.stock != -1) // -1 = infinite stock
        {
            if (storeItem.stock < quantity) return false;
            storeItem.stock -= quantity;
            
            // Remove if out of stock
            if (storeItem.stock <= 0) targetList.Remove(storeItem);
        }
        
        return true;
    }
    
    public void RestockItem(ItemData itemData, int quantity)
    {
        StoreItem storeItem = null;

        // Determine which list to search based on item type
        if (itemData is ConsumableItem)
        {
            storeItem = consumableItems.FirstOrDefault(i => i.itemData == itemData);
        }
        else if (itemData is EquipmentItem)
        {
            storeItem = equipmentItems.FirstOrDefault(i => i.itemData == itemData);
        }
        else if (itemData is KeyItem)
        {
            storeItem = keyItems.FirstOrDefault(i => i.itemData == itemData);
        }

        if (storeItem != null && storeItem.stock != -1)
        {
            storeItem.stock += quantity;
        }
    }
}
