using UnityEngine;

public abstract class Item : MonoBehaviour
{
    protected SpriteRenderer spriteRenderer;
    [SerializeField] protected ItemData itemData;

    protected virtual void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = itemData.itemIcon;
        SetItemName();
    }

    public string GetItemName()
    {
        return itemData.itemName;
    }

    public Sprite GetItemIcon()
    {
        return itemData.itemIcon;
    }

    public ItemType GetItemType()
    {
        return itemData.itemType;
    }

    protected abstract void SetItemName();
}