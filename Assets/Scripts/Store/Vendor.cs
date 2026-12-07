using UnityEngine;

[RequireComponent(typeof(Interactor))]
public class Vendor : MonoBehaviour
{
    [SerializeField] private StoreData storeData;
    private StoreInventory storeInventory;
    private Interactor interactor;

    private void Awake()
    {
        interactor = GetComponent<Interactor>();
        storeInventory = storeData.CreateRuntimeInventory();
    }

    private void OnEnable()
    {
        interactor.OnInteract += OpenStore;
    }
    
    private void OnDisable()
    {
        interactor.OnInteract -= OpenStore;
    }

    private void OpenStore()
    {
        if (StoreUIController.Instance != null)
        {
            StoreUIController.Instance.OpenStore(storeInventory);
        }
    }
}
