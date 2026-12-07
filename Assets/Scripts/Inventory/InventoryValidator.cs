using UnityEngine;
using UnityEngine.Events;

public class InventoryValidator : MonoBehaviour
{
    [SerializeField] private ItemData[] itemsToValidate;
    [SerializeField] private UnityEvent eventsToInvoke;

    /// <summary>
    /// Validates if the player has the specified items in their inventory on start
    /// </summary>
    void Start()
    {
        if(Inventory.Instance != null)
        {
            foreach (ItemData itemData in itemsToValidate)
            {
                if (!Inventory.Instance.HasItem(itemData))
                {
                    return; // Exit if any item is missing
                }
            }

            // All items are present, invoke the events
            {
                eventsToInvoke?.Invoke();
            }
        }
    }
}
