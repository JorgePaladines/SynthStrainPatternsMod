using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Store/Store Data", fileName = "NewStore")]
public class StoreData : ScriptableObject
{
    public string storeName;
    public List<StoreItem> consumables;
    public List<StoreItem> equipment;
    public List<StoreItem> keyItems;

    // Create a runtime copy that can be modified
    public StoreInventory CreateRuntimeInventory()
    {
        return new StoreInventory(this);
    }
}