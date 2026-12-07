using System;
using UnityEngine;
using UnityEngine.Events;

public class Portal : MonoBehaviour
{
    [SerializeField] private string sceneToLoad;
    [field: SerializeField] public UnityEvent eventsForScene { get; private set; }
    // [field: SerializeField] public float eventsCallDelay { get; private set; } = 0f;
    private Interactor interactor;

    private void Awake()
    {
        interactor = GetComponent<Interactor>();
    }

    private void OnEnable()
    {
        if (interactor != null)
        {
            interactor.OnInteract += EnterPortal;
        }
    }
    
    private void OnDisable()
    {
        if (interactor != null)
        {
            interactor.OnInteract -= EnterPortal;
        }
    }

    /// <summary>
    /// When the player enters the portal, lock movement and UI input, then load the specified scene
    /// </summary>
    public void EnterPortal()
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            player.SetExternalSpeed(0f);
            player.SetHorizontalVelocity(0f);
            InputController.Instance.LockPlayerInput();
            InputController.Instance.LockUIInput();
            
            // Load the specified scene
            SceneManager.Instance.LoadScene(sceneToLoad, eventsForScene);
        }
    }
}
