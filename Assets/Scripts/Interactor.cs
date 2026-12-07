using System;
using UnityEngine;

public class Interactor : MonoBehaviour
{
    [Header("UI Settings")]
    [SerializeField] private GameObject interactionPromptGamepad;
    [SerializeField] private GameObject interactionPromptKeyboardMouse;
    private InputDeviceType currentInputDevice;
    
    [Header("Interaction Settings")]
    private bool playerInRange = false;

    private PlayerController player;
    
    // Event that can be subscribed to by any external script
    public event Action OnInteract;

    private void Awake()
    {
        player = FindFirstObjectByType<PlayerController>();
    }
    
    private void Start()
    {
        // Hide the prompt initially
        if (interactionPromptGamepad != null)
        {
            interactionPromptGamepad.SetActive(false);
        }
        if (interactionPromptKeyboardMouse != null)
        {
            interactionPromptKeyboardMouse.SetActive(false);
        }

        CheckDeviceType(InputController.Instance.IsUsingController ? InputDeviceType.Gamepad : InputDeviceType.KeyboardMouse);

        SubscribeToEvents();
    }

    private void SubscribeToEvents(){
        InputController.Instance.InputDeviceChanged += (deviceType) => CheckDeviceType(deviceType);
    }

    private void UnsubscribeToEvents(){
        InputController.Instance.InputDeviceChanged -= (deviceType) => CheckDeviceType(deviceType);
    }
    
    /// <summary>
    /// Show the interaction prompt when the player enters the trigger collider
    /// </summary>
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the player entered the trigger
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            
            // Show the interaction prompt
            if (currentInputDevice == InputDeviceType.Gamepad && interactionPromptGamepad != null)
            {
                interactionPromptGamepad.SetActive(true);
            }
            else if (currentInputDevice == InputDeviceType.KeyboardMouse && interactionPromptKeyboardMouse != null)
            {
                interactionPromptKeyboardMouse.SetActive(true);
            }

            InputController.Instance.InteractEvent += OnInteractPressed;
        }
    }
    
    /// <summary>
    /// Hide the interaction prompt when the player exits the trigger collider
    /// </summary>
    private void OnTriggerExit2D(Collider2D other)
    {
        // Check if the player left the trigger
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            
            // Hide the interaction prompt
            if (currentInputDevice == InputDeviceType.Gamepad && interactionPromptGamepad != null)
            {
                interactionPromptGamepad.SetActive(false);
            }
            else if (currentInputDevice == InputDeviceType.KeyboardMouse && interactionPromptKeyboardMouse != null)
            {
                interactionPromptKeyboardMouse.SetActive(false);
            }
            
            InputController.Instance.InteractEvent -= OnInteractPressed;
        }
    }
    
    /// <summary>
    /// Checks the current input device and updates the interaction prompt accordingly
    /// </summary>
    private void CheckDeviceType(InputDeviceType deviceType)
    {
        currentInputDevice = deviceType;
        if (playerInRange)
        {
            // Hide all prompts first
            if (interactionPromptGamepad != null)
            {
                interactionPromptGamepad.SetActive(false);
            }
            if (interactionPromptKeyboardMouse != null)
            {
                interactionPromptKeyboardMouse.SetActive(false);
            }
            
            // Show the appropriate prompt based on device type
            if (deviceType == InputDeviceType.Gamepad && interactionPromptGamepad != null)
            {
                interactionPromptGamepad.SetActive(true);
            }
            else if (deviceType == InputDeviceType.KeyboardMouse && interactionPromptKeyboardMouse != null)
            {
                interactionPromptKeyboardMouse.SetActive(true);
            }
        }
    }
    
    /// <summary>
    /// Handles the interact input action
    /// </summary>
    private void OnInteractPressed(object sender, EventArgs e)
    {
        // Invoke the event - any subscribed function will be called
        player.SetExternalSpeed(0f);
        player.SetHorizontalVelocity(0f);
        OnInteract?.Invoke();
    }

    private void OnDestroy()
    {
        UnsubscribeToEvents();
    }
}
