using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CollectableItem : Item
{
    private Rigidbody2D rb;
    
    #region Force Settings
    [SerializeField] private float minVerticalForce = 3f;
    [SerializeField] private float maxVerticalForce = 7f;
    [SerializeField] private float minHorizontalForce = 1f;
    [SerializeField] private float maxHorizontalForce = 3f;
    [SerializeField] private bool applyForceOnStart = true;
    public bool ApplyForceOnStart { get => applyForceOnStart; set => applyForceOnStart = value; }
    #endregion

    #region Collectable Settings
    private float waitTime = 1f; // Time before the item can be collected
    private bool canBeCollected = false;
    #endregion

    protected override void Start()
    {
        base.Start();

        rb = GetComponent<Rigidbody2D>();

        if(applyForceOnStart) ApplyForce();

        StartCoroutine(StartCollectableDelay());
    }

    /// <summary>
    /// Coroutine to enable item collection after a delay
    /// </summary>
    private IEnumerator StartCollectableDelay()
    {
        canBeCollected = false;
        yield return new WaitForSeconds(waitTime);
        canBeCollected = true;
    }

    protected override void SetItemName()
    {
        gameObject.name = $"{itemData.itemName} (Consumable)";
    }

    /// <summary>
    /// If the collider belongs to the player, the item is added to the inventory and the game object is destroyed
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Player") && canBeCollected)
        {
            Inventory.Instance?.AddItem(itemData, 1);
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Applies a random force to the item to create a dynamic effect when it spawns.
    /// The vertical and horizontal forces are randomized within specified ranges, and the horizontal direction is randomly chosen to be left or right.
    /// </summary>
    public void ApplyForce()
    {
        float verticalForce = Random.Range(minVerticalForce, maxVerticalForce);
        float horizontalForce = Random.Range(minHorizontalForce, maxHorizontalForce);
        float horizontalDirection = Random.value < 0.5f ? -1f : 1f;
        rb.AddForce(new Vector2(horizontalForce * horizontalDirection, verticalForce), ForceMode2D.Impulse);
    }
}