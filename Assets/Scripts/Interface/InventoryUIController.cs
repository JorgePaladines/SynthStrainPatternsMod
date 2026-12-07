using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// DESIGN PATTERN: MVC (View)
/// This class serves as the View in the MVC pattern for the inventory system.
/// It is responsible for displaying the inventory UI and updating it based on changes to the inventory data.
/// </summary>
public class InventoryUIController : MonoBehaviour
{
    private PlayerController player;
    private VisualElement consumableItemsContainer;
    private VisualElement keyItemsContainer;
    private UIDocument inventoryUiDocument;
    private VisualElement inventoryContainer;
    private VisualElement inventoryHeader;
    private VisualElement leftHeader;
    private VisualElement rightHeader;
    private VisualElement coinsVisualizer;
    private VisualElement itemSelector;
    private VisualElement dimmer;
    private int selectedIndex = 0;
    public bool isInventoryVisible { get; private set; } = true;
    private bool isFocused = false;
    private bool itemSellingMode = false;

    public Action<InventoryItem> SubmitedItem;

    /// <summary>
    /// Refreshes the references to the current active player and UI document
    /// </summary>
    private void RefreshReferences()
    {
        player = FindFirstObjectByType<PlayerController>();
        inventoryUiDocument = GetComponent<UIDocument>();
    }

    private void Awake()
    {
        // Find necessary components - refresh references every time scene loads
        RefreshReferences();

        if (inventoryUiDocument != null)
        {
            // UI Elements
            inventoryContainer = inventoryUiDocument.rootVisualElement.Q<VisualElement>("inventory-container");
            inventoryHeader = inventoryContainer.Q<VisualElement>("inventory-header");
            leftHeader = inventoryHeader.Q<VisualElement>("left-header");
            rightHeader = inventoryHeader.Q<VisualElement>("right-header");
            consumableItemsContainer = inventoryContainer.Q<VisualElement>("items-container");
            itemSelector = consumableItemsContainer.Q<VisualElement>("item-selector");
            keyItemsContainer = inventoryContainer.Q<VisualElement>("key-items-container");
            coinsVisualizer = keyItemsContainer.Q<VisualElement>("coin-item-visualizer");
            dimmer = inventoryContainer.Q<VisualElement>("inventory-dimmer");

            // Initialize UI with existing inventory data from singleton
            InitializeInventoryUI();

            ToggleInventory();
        }

        SubscribeToEvents();
    }

    private void SubscribeToEvents(){
        Inventory.Instance.NewItemAdded += (newItem, _) => NewItemHandler(newItem as InventoryItem);
        Inventory.Instance.ExistingItemAdded += (existingItem, _) => UpdateItemUI(existingItem as InventoryItem);
        InputController.Instance.ToggleInventoryEvent += ToggleInventory;
        InputController.Instance.NavigateEvent += OnNavigate;
        InputController.Instance.SubmitEvent += OnSubmit;
        InputController.Instance.InputDeviceChanged += (deviceType) => CheckDeviceType(deviceType);
    }

    private void UnsubscribeToEvents(){
        Inventory.Instance.NewItemAdded -= (newItem, _) => NewItemHandler(newItem as InventoryItem);
        Inventory.Instance.ExistingItemAdded -= (existingItem, _) => UpdateItemUI(existingItem as InventoryItem);
        InputController.Instance.ToggleInventoryEvent -= ToggleInventory;
        InputController.Instance.NavigateEvent -= OnNavigate;
        InputController.Instance.SubmitEvent -= OnSubmit;
        InputController.Instance.InputDeviceChanged -= (deviceType) => CheckDeviceType(deviceType);
    }

    private void CheckDeviceType(InputDeviceType deviceType)
    {  
        // Show the appropriate text based on device type
        if (deviceType == InputDeviceType.Gamepad)
        {
            leftHeader.Q<Label>("use-label").text = "(A) - Use Item";
            leftHeader.Q<Label>("sell-label").text = "(A) - Sell Item";
            rightHeader.Q<Label>("cancel-label").text = "(B) - Close Inventory";
        }
        else if (deviceType == InputDeviceType.KeyboardMouse)
        {
            leftHeader.Q<Label>("use-label").text = "[ENTER] - Use Item";
            leftHeader.Q<Label>("sell-label").text = "[ENTER] - Sell Item";
            rightHeader.Q<Label>("cancel-label").text = "[ESC] - Close Inventory";
        }
    }

    private void OnDestroy()
    {
        UnsubscribeToEvents();
    }

    /// <summary>
    /// Initializes the inventory UI with existing items from the persistent Inventory singleton
    /// </summary>
    private void InitializeInventoryUI()
    {
        // Ensure we have a valid player reference
        RefreshReferences();

        // Clear existing UI elements (but preserve the item-selector)
        var children = consumableItemsContainer.Children().ToList();
        foreach (var child in children)
        {
            if (child.name != "item-selector")
            {
                consumableItemsContainer.Remove(child);
            }
        }
        // Clear all but the first element (coins) from key items container
        while (keyItemsContainer.childCount > 1)
        {
            keyItemsContainer.RemoveAt(keyItemsContainer.childCount - 1);
        }

        // Recreate UI for all consumable items
        foreach (var item in Inventory.Instance.ConsumableItems)
        {
            CreateItemUI(item);
        }

        // Recreate UI for all key items
        foreach (var item in Inventory.Instance.KeyItems)
        {
            CreateItemUI(item);
        }

        // Update equipment displays - weapon (index 0) and armor (index 1)
        var weaponItem = Inventory.Instance.GetEquipmentAtIndex(0);
        if (weaponItem != null)
        {
            UpdateItemUI(weaponItem);
        }

        var armorItem = Inventory.Instance.GetEquipmentAtIndex(1);
        if (armorItem != null)
        {
            UpdateItemUI(armorItem);
        }

        // Update coin display
        UpdateCoins();
    }

    /// <summary>
    /// Handles new item added event
    /// </summary>
    private void NewItemHandler(InventoryItem newItem)
    {
        switch (newItem.ItemType)
        {
            case ItemType.Consumable:
                CreateItemUI(newItem);
                UpdateSelectorPosition();
                break;

            case ItemType.Equipment:
                UpdateItemUI(newItem);
                break;

            case ItemType.KeyItem:
                CreateItemUI(newItem);
                break;

            case ItemType.Coin:
                UpdateItemUI(newItem);
                break;

            default:
                break;
        }
    }

    /// <summary>
    /// Uses the specified inventory item and removes it if quantity reaches zero
    /// </summary>
    /// <param name="inventoryItem"></param>
    public void UseItem(InventoryItem inventoryItem)
    {
        if (!isInventoryVisible || itemSellingMode) return;

        if (inventoryItem.ItemType == ItemType.Consumable)
        {
            ConsumableItem consumable = inventoryItem.ItemData as ConsumableItem;
            if (consumable != null && player != null)
            {
                consumable.UseOn(player);
                inventoryItem.RemoveQuantity(1);
                // Check if item is now empty
                if (inventoryItem.IsEmpty())
                {
                    RemoveItem(inventoryItem);
                }
                UpdateItemUI(inventoryItem);
            }
        }
    }

    /// <summary>
    /// Sells the specified inventory item and removes it if quantity reaches zero
    /// </summary>
    public void SellItem(InventoryItem inventoryItem)
    {
        if (!isInventoryVisible || !itemSellingMode) return;

        if (inventoryItem.ItemType == ItemType.Consumable)
        {
            ConsumableItem consumable = inventoryItem.ItemData as ConsumableItem;
            if (consumable != null)
            {
                Inventory.Instance.AddCoins(consumable.sellPrice);
                inventoryItem.RemoveQuantity(1);
                // Check if item is now empty
                if (inventoryItem.IsEmpty())
                {
                    RemoveItem(inventoryItem);
                }
                UpdateItemUI(inventoryItem); // Update quantity display
                UpdateCoins(); // Update coin display
            }
        }
    }

    /// <summary>
    /// Removes the specified inventory item from UI and inventory
    /// </summary>
    /// <param name="inventoryItem"></param>
    public void RemoveItem(InventoryItem inventoryItem)
    {
        // This is because IReadOnlyList does not have IndexOf
        int itemIndex = -1;
        for (int i = 0; i < Inventory.Instance.ConsumableItems.Count; i++)
        {
            if (Inventory.Instance.ConsumableItems[i] == inventoryItem)
            {
                itemIndex = i;
                break;
            }
        }
        if (itemIndex < 0) return;

        // Remove visual element from UI
        VisualElement itemVisualizer = consumableItemsContainer.Q<VisualElement>($"item-{inventoryItem.ItemName}");
        if (itemVisualizer != null)
        {
            consumableItemsContainer.Remove(itemVisualizer);
        }

        // Remove from list
        Inventory.Instance.RemoveItem(inventoryItem);

        // Handle selector position after removal
        if (Inventory.Instance.ConsumableItems.Count == 0)
        {
            // Hide selector if no items left
            itemSelector?.AddToClassList("hidden-element");
            selectedIndex = 0;
        }
        else
        {
            // If removed item was the last one or selected index is now out of bounds, move to previous
            if (selectedIndex >= Inventory.Instance.ConsumableItems.Count) selectedIndex = Inventory.Instance.ConsumableItems.Count - 1;
            UpdateSelectorPosition();
        }
    }

    /// <summary>
    /// Creates the UI elements for the given inventory item
    /// </summary>
    /// <param name="inventoryItem"></param>
    private void CreateItemUI(InventoryItem inventoryItem)
    {
        if (inventoryItem.ItemType == ItemType.Consumable)
        {
            if (consumableItemsContainer == null) return;

            // Create item visualizer container
            VisualElement itemVisualizer = new VisualElement();
            itemVisualizer.AddToClassList("item-visualizer");
            itemVisualizer.name = $"item-{inventoryItem.ItemName}";

            // Create item icon container
            VisualElement itemIconContainer = new VisualElement();
            itemIconContainer.AddToClassList("item-icon-container");

            // Create item icon
            VisualElement itemIcon = new VisualElement();
            itemIcon.AddToClassList("item-icon");
            itemIcon.style.backgroundImage = new StyleBackground(inventoryItem.ItemIcon);

            // Create item quantity label
            Label itemQuantity = new Label($"{inventoryItem.Quantity}");
            itemQuantity.AddToClassList("item-quantity");

            // Create item name label
            Label itemName = new Label(inventoryItem.ItemName);
            itemName.AddToClassList("item-name");

            // Build hierarchy
            itemIconContainer.Add(itemIcon);
            itemIconContainer.Add(itemQuantity);
            itemVisualizer.Add(itemIconContainer);
            itemVisualizer.Add(itemName);

            // Add to container
            consumableItemsContainer.Add(itemVisualizer);
        }
        else if (inventoryItem.ItemType == ItemType.KeyItem)
        {
            if (keyItemsContainer == null) return;

            VisualElement keyItemContainer = new VisualElement();
            keyItemContainer.AddToClassList("key-item-container");

            VisualElement itemVisualizer = new VisualElement();
            itemVisualizer.AddToClassList("item-visualizer");
            itemVisualizer.name = $"item-{inventoryItem.ItemName}";

            // Create item icon container
            VisualElement itemIconContainer = new VisualElement();
            itemIconContainer.AddToClassList("item-icon-container");

            // Create item icon
            VisualElement itemIcon = new VisualElement();
            itemIcon.AddToClassList("item-icon");
            itemIcon.style.backgroundImage = new StyleBackground(inventoryItem.ItemIcon);

            // Build hierarchy
            itemIconContainer.Add(itemIcon);
            itemVisualizer.Add(itemIconContainer);
            keyItemsContainer.Add(itemVisualizer);

            return;
        }
    }

    /// <summary>
    /// Updates the UI elements for the given inventory item quantity
    /// </summary>
    public void UpdateItemUI(InventoryItem inventoryItem)
    {
        if (inventoryItem == null) return;

        switch (inventoryItem.ItemType)
        {
            case ItemType.Consumable:
                if (consumableItemsContainer == null) return;

                VisualElement itemVisualizer = consumableItemsContainer.Q<VisualElement>($"item-{inventoryItem.ItemName}");
                if (itemVisualizer != null)
                {
                    Label quantityLabel = itemVisualizer.Q<Label>(className: "item-quantity");
                    if (quantityLabel != null)
                    {
                        quantityLabel.text = $"{inventoryItem.Quantity}";
                    }
                }
                break;

            case ItemType.Equipment:
                EquipmentItem equipmentItem = inventoryItem.ItemData as EquipmentItem;
                EquipmentType equipmentType = equipmentItem.type;
                string equipmentId = equipmentType == EquipmentType.Weapon ? "weapon-power" : "armor-power";

                // Use cached inventoryContainer instead of accessing inventoryUiDocument again
                if (inventoryContainer == null) return;
                VisualElement equipmentPowerElement = inventoryContainer.Q<VisualElement>(equipmentId);

                // Update equipment power display
                Label equipedValueLabel = equipmentPowerElement.Q<Label>("equiped-value");
                equipedValueLabel.text = $"+{equipmentItem.amount}";

                // Update equipment icon display
                if(equipmentItem.itemIcon != null){
                    VisualElement equipedIcon = equipmentPowerElement.Q<VisualElement>("item-icon");
                    equipedIcon.style.backgroundImage = new StyleBackground(equipmentItem.itemIcon);
                }
                break;

            case ItemType.Coin:
                UpdateCoins();
                break;

            default:
                break;
        }
    }

    /// <summary>
    /// Updates the coin display in the inventory UI
    /// </summary>
    public void UpdateCoins(){
        if (coinsVisualizer != null)
        {
            Label coinsText = coinsVisualizer.Q<Label>("coin-quantity");
            coinsText.text = $"{Inventory.Instance.Coins}";
        }
    }

    /// <summary>
    /// Handles navigation input to move the item selector within the inventory UI
    /// </summary>
    private void OnNavigate(object sender, Vector2 direction)
    {
        if (
            !isInventoryVisible ||
            !isFocused ||
            Inventory.Instance.ConsumableItems.Count == 0 ||
            itemSelector == null ||
            consumableItemsContainer == null
        ) return;

        int previousIndex = selectedIndex;

        // Get container width to calculate items per row
        float containerWidth = consumableItemsContainer.resolvedStyle.width;
        float itemWidth = 60f; // Based on .item-visualizer width from USS
        int itemsPerRow = Mathf.FloorToInt(containerWidth / itemWidth);

        // Navigate horizontally
        if (direction.x > 0) // Right
        {
            ++selectedIndex;
        }
        else if (direction.x < 0) // Left
        {
            --selectedIndex;
        }

        // Navigate vertically
        if (direction.y < 0) // Down
        {
            selectedIndex += itemsPerRow;
        }
        else if (direction.y > 0) // Up
        {
            selectedIndex -= itemsPerRow;
        }

        // Clamp index to valid range
        selectedIndex = Mathf.Clamp(selectedIndex, 0, Inventory.Instance.ConsumableItems.Count - 1);

        // Update selector position if index changed
        if (selectedIndex != previousIndex)
        {
            UpdateSelectorPosition();
        }
    }

    /// <summary>
    /// Updates the position of the item selector to match the selected item
    /// </summary>
    private void UpdateSelectorPosition()
    {
        if (
            !isInventoryVisible ||
            !isFocused ||
            Inventory.Instance.ConsumableItems.Count == 0 ||
            selectedIndex < 0 ||
            selectedIndex >= Inventory.Instance.ConsumableItems.Count
        ) return;

        // Get the visual element for the selected item
        InventoryItem selectedItem = Inventory.Instance.ConsumableItems[selectedIndex];
        VisualElement itemVisualizer = consumableItemsContainer.Q<VisualElement>($"item-{selectedItem.ItemName}");

        if (itemVisualizer != null && itemSelector != null)
        {
            // Get the position of the item relative to the container
            float itemLeft = itemVisualizer.resolvedStyle.left;
            float itemTop = itemVisualizer.resolvedStyle.top;

            // Update selector position
            itemSelector.style.left = itemLeft;
            itemSelector.style.top = itemTop;
        }

        StoreUIController.Instance?.SetItemDetails(selectedItem.itemData ?? null, selectedItem.itemData as ConsumableItem != null ? (selectedItem.itemData as ConsumableItem).sellPrice : 0);
    }

    /// <summary>
    /// Handles submit input to use or sell the selected inventory item
    /// </summary>
    private void OnSubmit(object sender, EventArgs e)
    {
        if (!isInventoryVisible || Inventory.Instance.ConsumableItems.Count == 0 || !isFocused) return;

        InventoryItem selectedItem = Inventory.Instance.ConsumableItems[selectedIndex];

        if (!itemSellingMode)
            UseItem(selectedItem);
        else
            SellItem(selectedItem);

        SubmitedItem?.Invoke(selectedItem);
    }

    /// <summary>
    /// Event handler that calls method to toggle inventory visibility
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    /// <remarks>If inventory is in selling mode ignore toggle</remarks>
    private void ToggleInventory(object sender, EventArgs e)
    {
        if (itemSellingMode) return;

        ToggleInventory(focused: true, storeMode: false);
    }

    /// <summary>
    /// External method to toggle inventory visibility from store or other UIs
    /// </summary>
    public void ToggleInventoryExternal(bool focused = false, bool storeMode = false)
    {
        ToggleInventory(focused: focused, storeMode: storeMode);
    }

    /// <summary>
    /// Toggles the visibility of the inventory UI
    /// </summary>
    private void ToggleInventory(bool focused = true, bool storeMode = false)
    {
        itemSellingMode = storeMode;
        if (itemSellingMode)
        {
            inventoryContainer.Q<Label>("use-label").style.display = DisplayStyle.None;
            inventoryContainer.Q<Label>("sell-label").style.display = DisplayStyle.Flex;
            dimmer.style.display = DisplayStyle.Flex;
        }
        else
        {
            inventoryContainer.Q<Label>("use-label").style.display = DisplayStyle.Flex;
            inventoryContainer.Q<Label>("sell-label").style.display = DisplayStyle.None;
            dimmer.style.display = DisplayStyle.None;

            if (Inventory.Instance.ConsumableItems.Count > 0) itemSelector.RemoveFromClassList("hidden-element");
            else itemSelector.AddToClassList("hidden-element");
        }

        if (isInventoryVisible)
        {
            // Hide inventory
            InputController.Instance.UnlockJump();
            inventoryContainer.style.display = DisplayStyle.None;
            isInventoryVisible = false;
            isFocused = false;
        }
        else
        {
            // Show inventory
            InputController.Instance.LockJump();
            inventoryContainer.style.display = DisplayStyle.Flex;
            isInventoryVisible = true;
            isFocused = focused;
        }
    }

    /// <summary>
    /// Focuses the inventory for item usage
    /// </summary>
    public void FocusInventory()
    {
        isFocused = true;
        dimmer.style.display = DisplayStyle.None;

        if (itemSelector != null && Inventory.Instance.ConsumableItems.Count > 0)
        {
            itemSelector.RemoveFromClassList("hidden-element");

            // Update item details display of a store
            InventoryItem selectedItem = Inventory.Instance.ConsumableItems[selectedIndex];
            StoreUIController.Instance?.SetItemDetails(selectedItem.itemData ?? null, selectedItem.itemData as ConsumableItem != null ? (selectedItem.itemData as ConsumableItem).sellPrice : 0);
        }
        else
        {
            StoreUIController.Instance?.SetItemDetails(null, 0);
        }
    }

    /// <summary>
    /// Defocuses the inventory for item selling or other interactions
    /// </summary>
    public void DefocusInventory()
    {
        isFocused = false;
        dimmer.style.display = DisplayStyle.Flex;
        itemSelector.AddToClassList("hidden-element");
    }
}