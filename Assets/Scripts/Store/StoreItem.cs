[System.Serializable]
public class StoreItem
{
    public ItemData itemData;
    public int price { get; private set; }
    public int stock; // -1 for infinite stock

    /// <summary>
    /// Constructor for StoreItem with infinite stock by default
    /// </summary>
    public StoreItem(ItemData item, int stock = -1)
    {
        itemData = item;
        price = item.buyPrice;
        this.stock = stock;
    }
}