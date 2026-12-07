using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using System.Collections;
using System;

/// <summary>
/// DESIGN PATTERN: Singleton
/// Uses Singleton because it is accessed by the InventoryUIController and any Vendor in the game, which can take place in any scene,
/// so having a globally accessible instance makes it easier to manage store interactions without needing references inside each vendor or scene.
/// Also in case any other new class created in the future ever needs it.
/// Manages the store UI, including displaying store inventory, handling item selection and purchase logic.
/// </summary>
public class StoreUIController : MonoBehaviour
{
    private static StoreUIController instance;
    public static StoreUIController Instance => instance;

    private InventoryUIController inventoryUIController;
    private StoreInventory currentStore;

    private UIDocument storeUIDocument;
    private VisualElement storeContainer;
    private VisualElement consumableItemsContainer;
    private VisualElement equipmentItemsContainer;
    private Label storeTitleLabel;
    private Label changeToInventoryLabel;
    private Label consumablesLabel;
    private Label equipmentLabel;
    private Label keyItemsLabel;
    private VisualElement keyItemsContainer;
    private VisualElement itemSelector;

    #region Item Detail Elements
    private VisualElement detailIcon;
    private Label detailItemTitle;
    private Label detailItemDescription;
    private Label detailItemValue;
    #endregion

    private VisualElement dimmer;

    private bool isStoreOpen = false; // To validate if the store is actually opened showing on the screen
    private bool isFocused = false; // True if the focus is on the store UI, false if on inventory

    // Navigation state
    private enum StoreListType { Consumables, Equipment, KeyItems }
    private StoreListType currentList = StoreListType.Consumables;
    private int selectedIndex = 0;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }


    void Start()
    {
        storeUIDocument = GetComponent<UIDocument>();

        storeContainer = storeUIDocument.rootVisualElement.Q<VisualElement>("store-container");
        storeTitleLabel = storeContainer.Q<Label>("buy-items-label");
        changeToInventoryLabel = storeContainer.Q<Label>("change-focus-label");
        consumableItemsContainer = storeContainer.Q<VisualElement>("consumables-sell-container");
        equipmentItemsContainer = storeContainer.Q<VisualElement>("sell-equip-items");
        keyItemsContainer = storeContainer.Q<VisualElement>("sell-key-items-container");
        consumablesLabel = storeContainer.Q<Label>("consumables-label");
        equipmentLabel = storeContainer.Q<Label>("equipables-label");
        keyItemsLabel = storeContainer.Q<Label>("key-items-label");
        itemSelector = storeContainer.Q<VisualElement>("sell-item-selector");
        dimmer = storeContainer.Q<VisualElement>("store-dimmer");

        detailIcon = storeContainer.Q<VisualElement>("detail-icon");
        detailItemTitle = storeContainer.Q<Label>("item-detail-title");
        detailItemDescription = storeContainer.Q<Label>("item-detail-description");
        detailItemValue = storeContainer.Q<Label>("item-cost");

        inventoryUIController = FindFirstObjectByType<InventoryUIController>();

        storeContainer.style.display = DisplayStyle.None;

        SubscribeToEvents();
    }

    private void SubscribeToEvents(){
        if(InputController.Instance != null)
        {
            InputController.Instance.SubmitEvent += OnSubmit;
            InputController.Instance.NavigateEvent += OnNavigate;
            InputController.Instance.CancelEvent += OnCancelPressed;
            InputController.Instance.ToggleInventoryEvent += HandleStoreFocus;
            InputController.Instance.InputDeviceChanged += (deviceType) => CheckDeviceType(deviceType);
        }
    }

    private void OnDestroy()
    {
        if (InputController.Instance != null)
        {
            InputController.Instance.SubmitEvent -= OnSubmit;
            InputController.Instance.NavigateEvent -= OnNavigate;
            InputController.Instance.CancelEvent -= OnCancelPressed;
            InputController.Instance.ToggleInventoryEvent -= HandleStoreFocus;
            InputController.Instance.InputDeviceChanged -= (deviceType) => CheckDeviceType(deviceType);
        }
    }

    private void CheckDeviceType(InputDeviceType deviceType)
    {  
        // Show the appropriate text based on device type
        if (deviceType == InputDeviceType.Gamepad)
            changeToInventoryLabel.text = "(SELECT) - Change Focus";
        
        else if (deviceType == InputDeviceType.KeyboardMouse)
            changeToInventoryLabel.text = "(I) - Change Focus";
    }

    /// <summary>
    /// Opens the store UI with the given store inventory
    /// </summary>
    /// <param name="store">The store inventory to display</param>
    public void OpenStore(StoreInventory store)
    {
        currentStore = store;
        isStoreOpen = true;
        isFocused = true;
        selectedIndex = 0;
        currentList = StoreListType.Consumables;
        PopulateStoreItems();
        FocusStore();
        storeContainer.style.display = DisplayStyle.Flex;
        storeTitleLabel.text = "BUY ITEMS";

        if (inventoryUIController != null)
        {
            // If inventory is already visible, just focus store, else open inventory in store mode
            if (inventoryUIController.isInventoryVisible)
            {
                inventoryUIController.ToggleInventoryExternal(focused: false, storeMode: false);
            }

            inventoryUIController.ToggleInventoryExternal(focused: false, storeMode: true);
        }

        InputController.Instance.LockPlayerInput();
        InputController.Instance.UnlockToggleInventory();

        StartCoroutine(UpdateSelectorAfterLayout());
    }

    /// <summary>
    /// Waits one frame to allow UI layout to complete before updating selector position
    /// </summary>
    private IEnumerator UpdateSelectorAfterLayout()
    {
        // Wait one frame for UI Toolkit layout engine to calculate positions
        yield return null;
        UpdateSelectorPosition();
    }

    /// <summary>
    /// Calls the purchase logic for the selected item and updates UI accordingly
    /// </summary>
    /// <param name="storeItem"></param>
    private void PurchaseItem(StoreItem storeItem)
    {
        if (Inventory.Instance.Coins < storeItem.price) return;
        
        // Try to purchase from store
        if (currentStore.PurchaseItem(storeItem.itemData, 1))
        {
            // Deduct coins
            Inventory.Instance.RemoveCoins(storeItem.price);
            
            // Add item to player inventory
            InventoryItem itemPurchased = Inventory.Instance.AddItem(storeItem.itemData, 1);
            inventoryUIController?.UpdateItemUI(itemPurchased);

            // Update the coin amount display in inventory
            inventoryUIController?.UpdateCoins();
        }
    }

    /// <summary>
    /// Populates the store UI with items from the current store inventory
    /// </summary>
    private void PopulateStoreItems()
    {
        consumableItemsContainer.Clear();
        equipmentItemsContainer.Clear();
        keyItemsContainer.Clear();

        PopulateItemCategory(currentStore.consumableItems, consumablesLabel);
        PopulateItemCategory(currentStore.equipmentItems, equipmentLabel);
        PopulateItemCategory(currentStore.keyItems, keyItemsLabel);

        // Show selector if any items exist
        if (GetTotalItemCount() > 0)
        {
            // Find first non-empty list
            if (currentStore.consumableItems.Count > 0)
                currentList = StoreListType.Consumables;
            else if (currentStore.equipmentItems.Count > 0)
                currentList = StoreListType.Equipment;
            else if (currentStore.keyItems.Count > 0)
                currentList = StoreListType.KeyItems;

            selectedIndex = 0;
            UpdateSelectorPosition();
            itemSelector.RemoveFromClassList("hidden-element");
        }
        else
        {
            itemSelector.AddToClassList("hidden-element");
        }
    }

    /// <summary>
    /// Populates a specific item category in the store UI
    /// </summary>
    private void PopulateItemCategory(List<StoreItem> items, Label categoryLabel)
    {
        bool hasItems = items.Count > 0;
        categoryLabel.style.display = hasItems ? DisplayStyle.Flex : DisplayStyle.None;
        if (hasItems)
        {
            foreach (var item in items)
            {
                CreateStoreItemElement(item);
            }
        }
    }

    /// <summary>
    /// Creates a UI element for a store item and adds it to the appropriate container
    /// </summary>
    private void CreateStoreItemElement(StoreItem storeItem)
    {
        if (storeItem.itemData.itemType == ItemType.Consumable)
        {
            if (consumableItemsContainer == null) return;

            // Create item visualizer container
            VisualElement itemVisualizer = new VisualElement();
            itemVisualizer.AddToClassList("sell-consumables-visualizer");
            itemVisualizer.name = $"sell-consumables-visualizer-{storeItem.itemData.name}";

            // Create item icon container
            VisualElement itemIconContainer = new VisualElement();
            itemIconContainer.AddToClassList("item-icon-container");

            // Create item icon
            VisualElement itemIcon = new VisualElement();
            itemIcon.AddToClassList("item-icon");
            itemIcon.style.backgroundImage = new StyleBackground(storeItem.itemData.itemIcon);

            // Create item name label
            Label itemName = new Label(storeItem.itemData.name);
            itemName.AddToClassList("item-name");

            // Build hierarchy
            itemIconContainer.Add(itemIcon);
            if (storeItem.stock > 0)
            { // Create item quantity label
                Label itemQuantity = new Label($"{storeItem.stock}");
                itemQuantity.AddToClassList("item-quantity");
                itemIconContainer.Add(itemQuantity);
            }
            itemVisualizer.Add(itemIconContainer);
            itemVisualizer.Add(itemName);

            // Add to container
            consumableItemsContainer.Add(itemVisualizer);
        }
        else if (storeItem.itemData.itemType == ItemType.Equipment)
        {
            if (equipmentItemsContainer == null) return;

            // Create item visualizer container
            VisualElement itemVisualizer = new VisualElement();
            itemVisualizer.AddToClassList("item-visualizer");
            itemVisualizer.name = $"equipment-visualizer-{storeItem.itemData.name}";

            // Create item icon container
            VisualElement itemIconContainer = new VisualElement();
            itemIconContainer.AddToClassList("item-icon-container");
            itemIconContainer.name = $"item-icon-container-{storeItem.itemData.name}";

            // Create item icon
            VisualElement itemIcon = new VisualElement();
            itemIcon.AddToClassList("item-icon");
            itemIcon.style.backgroundImage = new StyleBackground(storeItem.itemData.itemIcon);

            // Create equipped value label
            VisualElement equippedValue = new VisualElement();
            equippedValue.AddToClassList("equiped-value");
            equippedValue.name = $"equiped-value-{storeItem.itemData.name}";

            // Create item name label
            Label itemName = new Label(storeItem.itemData.name);
            itemName.AddToClassList("item-name");

            // Build hierarchy
            itemIconContainer.Add(itemIcon);
            if (storeItem.stock > 0)
            { // Create item quantity label
                Label itemQuantity = new Label($"{storeItem.stock}");
                itemQuantity.AddToClassList("item-quantity");
                itemIconContainer.Add(itemQuantity);
            }
            itemVisualizer.Add(itemIconContainer);
            itemVisualizer.Add(itemName);

            // Add to container
            equipmentItemsContainer.Add(itemVisualizer);
        }
        else if (storeItem.itemData.itemType == ItemType.KeyItem)
        {
            if (keyItemsContainer == null) return;

            VisualElement itemVisualizer = new VisualElement();
            itemVisualizer.AddToClassList("item-visualizer");
            itemVisualizer.name = $"key-item-{storeItem.itemData.name}";

            // Create item icon container
            VisualElement itemIconContainer = new VisualElement();
            itemIconContainer.AddToClassList("item-icon-container");

            // Create item icon
            VisualElement itemIcon = new VisualElement();
            itemIcon.AddToClassList("item-icon");
            itemIcon.style.backgroundImage = new StyleBackground(storeItem.itemData.itemIcon);

            // Build hierarchy
            itemIconContainer.Add(itemIcon);
            itemVisualizer.Add(itemIconContainer);
            keyItemsContainer.Add(itemVisualizer);
        }
    }

    /// <summary>
    /// Handles the submit action to purchase the selected item
    /// </summary>
    private void OnSubmit(object sender, EventArgs e)
    {
        if (!isStoreOpen || !isFocused || GetTotalItemCount() == 0) return;

        List<StoreItem> currentItems = GetCurrentListItems();
        if (currentItems.Count == 0) return;

        StoreItem selectedItem = currentItems[selectedIndex];
        PurchaseItem(selectedItem);
    }

    /// <summary>
    /// Handles navigation input to move the item selector
    /// </summary>
    private void OnNavigate(object sender, Vector2 direction)
    {
        if (!isStoreOpen || !isFocused || GetTotalItemCount() == 0) return;

        int previousIndex = selectedIndex;
        StoreListType previousList = currentList;

        List<StoreItem> currentItems = GetCurrentListItems();
        if (currentItems.Count == 0) return;

        // Get container width to calculate items per row
        VisualElement currentContainer = GetCurrentContainer();
        float containerWidth = currentContainer.resolvedStyle.width;
        float itemWidth = 60f; // Based on item visualizer width
        int itemsPerRow = Mathf.FloorToInt(containerWidth / itemWidth);

        // Navigate horizontally
        if (direction.x > 0) // Right
        {
            selectedIndex++;
            // Check if we've gone past the current list
            if (selectedIndex >= currentItems.Count)
            {
                // Try to move to next list
                if (TryMoveToNextList())
                {
                    selectedIndex = 0;
                }
                else
                {
                    selectedIndex = currentItems.Count - 1; // Stay at last item
                }
            }
        }
        else if (direction.x < 0) // Left
        {
            selectedIndex--;
            // Check if we've gone before the current list
            if (selectedIndex < 0)
            {
                // Try to move to previous list
                if (TryMoveToPreviousList())
                {
                    List<StoreItem> newItems = GetCurrentListItems();
                    selectedIndex = newItems.Count - 1; // Go to last item of previous list
                }
                else
                {
                    selectedIndex = 0; // Stay at first item
                }
            }
        }

        // Navigate vertically
        if (direction.y < 0) // Down
        {
            selectedIndex += itemsPerRow;
            // If we've gone past the current list items
            if (selectedIndex >= currentItems.Count)
            {
                // Try to move to next list
                if (TryMoveToNextList())
                {
                    selectedIndex = 0;
                }
                else
                {
                    selectedIndex = currentItems.Count - 1; // Stay at last item
                }
            }
        }
        else if (direction.y > 0) // Up
        {
            selectedIndex -= itemsPerRow;
            // If we've gone before the current list
            if (selectedIndex < 0)
            {
                // Try to move to previous list
                if (TryMoveToPreviousList())
                {
                    List<StoreItem> newItems = GetCurrentListItems();
                    selectedIndex = newItems.Count - 1; // Go to last item of previous list
                }
                else
                {
                    selectedIndex = 0; // Stay at first item
                }
            }
        }

        // Update selector position if index or list changed
        if (selectedIndex != previousIndex || currentList != previousList)
        {
            UpdateSelectorPosition();
        }
    }

    /// <summary>
    /// Handles the cancel input to close or defocus the store
    /// </summary>
    private void OnCancelPressed(object sender, System.EventArgs e)
    {
        if (!isStoreOpen) return;

        if (isFocused) CloseStore();
        else FocusStore();
    }

    /// <summary>
    /// Handles toggling focus between store and inventory
    /// </summary>
    private void HandleStoreFocus(object sender, System.EventArgs e)
    {
        if (!isStoreOpen) return;

        if (isFocused) FocusInventory();
        else FocusStore();
    }

    /// <summary>
    /// Focuses the inventory UI and defocuses the store UI
    /// </summary>
    private void FocusInventory()
    {
        isFocused = false;
        inventoryUIController?.FocusInventory();
        dimmer.style.display = DisplayStyle.Flex;
        storeTitleLabel.text = "SELL ITEMS";
        itemSelector.style.display = DisplayStyle.None;
    }

    /// <summary>
    /// Focuses the store UI and defocuses the inventory UI
    /// </summary>
    private void FocusStore()
    {
        isFocused = true;
        inventoryUIController?.DefocusInventory();
        dimmer.style.display = DisplayStyle.None;
        storeTitleLabel.text = "BUY ITEMS";

        // Update item details display of the store
        List<StoreItem> currentItems = GetCurrentListItems();
        StoreItem selectedItem = currentItems[selectedIndex];
        SetItemDetails(selectedItem.itemData, selectedItem.price);
        itemSelector.style.display = DisplayStyle.Flex;
    }

    /// <summary>
    /// Closes the store UI and returns control to the player
    /// </summary>
    private void CloseStore()
    {
        storeContainer.style.display = DisplayStyle.None;
        inventoryUIController?.ToggleInventoryExternal(focused: false, storeMode: false);
        isFocused = false;
        isStoreOpen = false;
        InputController.Instance.UnlockPlayerInput();
    }

    /// <summary>
    /// Updates the position of the item selector to match the selected item
    /// </summary>
    private void UpdateSelectorPosition()
    {
        if (!isStoreOpen || !isFocused || GetTotalItemCount() == 0) return;

        List<StoreItem> currentItems = GetCurrentListItems();
        if (selectedIndex < 0 || selectedIndex >= currentItems.Count) return;

        // Get the selected item
        float verticalOffset = 0f;
        StoreItem selectedItem = currentItems[selectedIndex];
        VisualElement currentContainer = GetCurrentContainer();

        // Consumables
        verticalOffset += consumablesLabel.resolvedStyle.height + consumablesLabel.resolvedStyle.marginTop + consumablesLabel.resolvedStyle.marginBottom; // Offset for consumables category label
        VisualElement itemVisualizer = currentContainer.Q<VisualElement>($"sell-consumables-visualizer-{selectedItem.itemData.name}");

        if (itemVisualizer == null) // Equipment
        {
            verticalOffset += consumableItemsContainer.resolvedStyle.height + consumableItemsContainer.resolvedStyle.marginTop + consumableItemsContainer.resolvedStyle.marginBottom; // Offset for consumables container
            verticalOffset += equipmentLabel.resolvedStyle.height + equipmentLabel.resolvedStyle.marginTop + equipmentLabel.resolvedStyle.marginBottom; // Offset for equipment category label
            itemVisualizer = currentContainer.Q<VisualElement>($"equipment-visualizer-{selectedItem.itemData.name}");
        }
        if (itemVisualizer == null) // Key Items
        {
            verticalOffset += equipmentItemsContainer.resolvedStyle.height + equipmentItemsContainer.resolvedStyle.marginTop + equipmentItemsContainer.resolvedStyle.marginBottom; // Offset for equipment container
            verticalOffset += keyItemsLabel.resolvedStyle.height + keyItemsLabel.resolvedStyle.marginTop + keyItemsLabel.resolvedStyle.marginBottom; // Offset for key items category label
            itemVisualizer = currentContainer.Q<VisualElement>($"key-item-{selectedItem.itemData.name}");
        }

        if (itemVisualizer != null && itemSelector != null)
        {
            // Get the position of the item relative to the container
            float itemLeft = itemVisualizer.resolvedStyle.left;
            float itemTop = verticalOffset + itemVisualizer.resolvedStyle.top;

            // Update selector position
            itemSelector.style.left = itemLeft;
            itemSelector.style.top = itemTop;
        }

        SetItemDetails(selectedItem.itemData, selectedItem.price);
    }

    /// <summary>
    /// Sets the item detail display for the selected item
    /// </summary>
    public void SetItemDetails(ItemData itemData, float itemValue)
    {
        if(itemData == null)
        {
            detailIcon.style.backgroundImage = new StyleBackground();
            detailItemTitle.text = "";
            detailItemDescription.text = "";
            detailItemValue.text = "";            
            return;
        }

        if (detailIcon != null)
            detailIcon.style.backgroundImage = new StyleBackground(itemData.itemIcon);
        
        if (detailItemTitle != null)
            detailItemTitle.text = itemData.name;
        
        if (detailItemDescription != null)
            detailItemDescription.text = itemData.itemDescription;
        
        if (detailItemValue != null)
            detailItemValue.text = $"{itemValue} Coins";
    }

    /// <summary>
    /// Gets the list of items for the current active list
    /// </summary>
    private List<StoreItem> GetCurrentListItems()
    {
        return currentList switch
        {
            StoreListType.Consumables => currentStore.consumableItems,
            StoreListType.Equipment => currentStore.equipmentItems,
            StoreListType.KeyItems => currentStore.keyItems,
            _ => new List<StoreItem>()
        };
    }

    /// <summary>
    /// Gets the container element for the current active list
    /// </summary>
    private VisualElement GetCurrentContainer()
    {
        return currentList switch
        {
            StoreListType.Consumables => consumableItemsContainer,
            StoreListType.Equipment => equipmentItemsContainer,
            StoreListType.KeyItems => keyItemsContainer,
            _ => null
        };
    }

    /// <summary>
    /// Gets the total number of items across all lists
    /// </summary>
    private int GetTotalItemCount()
    {
        return currentStore.consumableItems.Count +
               currentStore.equipmentItems.Count +
               currentStore.keyItems.Count;
    }

    /// <summary>
    /// Tries to move to the next non-empty list. Returns true if successful.
    /// </summary>
    private bool TryMoveToNextList()
    {
        StoreListType originalList = currentList;

        // Try each subsequent list
        for (int i = 0; i < 3; i++)
        {
            currentList = currentList switch
            {
                StoreListType.Consumables => StoreListType.Equipment,
                StoreListType.Equipment => StoreListType.KeyItems,
                StoreListType.KeyItems => StoreListType.KeyItems, // Stay at last
                _ => currentList
            };

            // If we found a non-empty list, return success
            if (GetCurrentListItems().Count > 0 && currentList != originalList)
            {
                return true;
            }

            // If we're back at the original or at the end, we couldn't move
            if (currentList == originalList || currentList == StoreListType.KeyItems)
            {
                currentList = originalList;
                return false;
            }
        }

        currentList = originalList;
        return false;
    }

    /// <summary>
    /// Tries to move to the previous non-empty list. Returns true if successful.
    /// </summary>
    private bool TryMoveToPreviousList()
    {
        StoreListType originalList = currentList;

        // Try each previous list
        for (int i = 0; i < 3; i++)
        {
            currentList = currentList switch
            {
                StoreListType.Consumables => StoreListType.Consumables, // Stay at first
                StoreListType.Equipment => StoreListType.Consumables,
                StoreListType.KeyItems => StoreListType.Equipment,
                _ => currentList
            };

            // If we found a non-empty list, return success
            if (GetCurrentListItems().Count > 0 && currentList != originalList)
            {
                return true;
            }

            // If we're back at the original or at the start, we couldn't move
            if (currentList == originalList || currentList == StoreListType.Consumables)
            {
                currentList = originalList;
                return false;
            }
        }

        currentList = originalList;
        return false;
    }
}