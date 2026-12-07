using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum InputDeviceType
{
    KeyboardMouse,
    Gamepad
}

/// <summary>
/// DESIGN PATTERN: Singleton, Front Controller and Subject (from Observer pattern)
/// This class uses a singleton pattern to ensure only one InputController instance exists and can be accessed globally.
/// It acts as a central bottleneck for input flow. Since player input is a core aspect of the game, having a centralized controller allows for easy management of all input actions and events across different systems (player movement, UI navigation, etc.) without needing to reference specific input components in each class.
/// It manages all player input actions, including movement, jumping, dashing, attacking, inventory toggling, and interactions.
/// It also handles UI navigation and submission inputs, and detects which input device is currently being used (keyboard/mouse or gamepad).
/// The InputController also implements the Subject role from the Observer pattern by providing events that other systems can subscribe to for reacting to specific input actions (e.g., player dash, attack, UI navigation).
/// This allows for a decoupled architecture where input handling is centralized, and other systems can respond to input events without needing direct references to the input system.
/// </summary>
public class InputController : MonoBehaviour
{
    #region Singleton
    private static InputController instance;
    public static InputController Instance => instance;
    #endregion

    private PlayerInputActions input;

    [Header("Player Actions")]
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction dashAction;
    private InputAction attackAction;
    private InputAction toggleInventoryAction;
    private InputAction interactAction;
    private InputAction pauseAction;

    public Vector2 move;
    public InputAction jump => jumpAction;
    public bool pausePressed { get; private set; }
    // public InputAction dash => dashAction;
    // public InputAction attack => attackAction;

    [Header("Joystick Deadzones")]
    private float joystickDeadzone = 0.2f;
    private float verticalDeadzone = 0.5f;

    #region Player Events
    public event EventHandler DashEvent;
    public event EventHandler AttackEvent;
    public event EventHandler InteractEvent;
    public event EventHandler ToggleInventoryEvent;
    #endregion

    [Header("UI Actions")]
    private InputAction navigateAction;
    private InputAction submitAction;
    private InputAction cancelAction;
    private InputAction skipAction;

    #region UI Events
    public event EventHandler<Vector2> NavigateEvent;
    public event EventHandler SubmitEvent;
    public event EventHandler CancelEvent;
    public event EventHandler PauseEvent;
    public event Action OnSkipSubmit;
    public event Action OnUINavigateDown;
    public event Action OnUINavigateUp;
    public event Action OnUISubmit;
    #endregion

    #region Input Device Detection
    private bool isUsingController = false;
    public bool IsUsingController => isUsingController;
    public bool IsUsingKeyboardMouse => !isUsingController;
    
    public event Action<InputDeviceType> InputDeviceChanged;
    #endregion

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        // Initialize input system in Awake to ensure it's ready
        input = new PlayerInputActions();

        // Player Actions
        moveAction = input.Player.Move;
        jumpAction = input.Player.Jump;
        dashAction = input.Player.Dash;
        attackAction = input.Player.Attack;
        toggleInventoryAction = input.Player.ToggleInventory;
        interactAction = input.Player.Interact;

        // UI Actions
        navigateAction = input.UI.Navigate;
        submitAction = input.UI.Submit;
        cancelAction = input.UI.Cancel;
        skipAction = input.UI.Skip;
        
        // Use Cancel action for pause (typically Escape key)
        pauseAction = input.Player.Pause;
    }

    void Update()
    {
        move = moveAction.ReadValue<Vector2>();
        
        HandleDeadzones();
        HandlePlayerActions();
        HandleUIInput();
        DetectInputDevice();
    }

    /// <summary>
    /// Detects which input device is currently being used
    /// </summary>
    private void DetectInputDevice()
    {
        // Check if any gamepad button/axis is being used with actual input
        if (Gamepad.current != null)
        {
            // Check if any button is pressed or any stick has meaningful movement
            bool gamepadActive = false;
            foreach (var control in Gamepad.current.allControls)
            {
                if (control is UnityEngine.InputSystem.Controls.ButtonControl button && button.isPressed)
                {
                    gamepadActive = true;
                    break;
                }
                else if (control is UnityEngine.InputSystem.Controls.StickControl stick && stick.magnitude > 0.3f)
                {
                    gamepadActive = true;
                    break;
                }
            }

            if (gamepadActive && !isUsingController)
            {
                isUsingController = true;
                InputDeviceChanged?.Invoke(InputDeviceType.Gamepad);
            }
        }

        // Check if keyboard or mouse has actual input
        if (Keyboard.current != null)
        {
            bool keyboardActive = false;
            foreach (var key in Keyboard.current.allKeys)
            {
                if (key != null && key.wasPressedThisFrame)
                {
                    keyboardActive = true;
                    break;
                }
            }

            if (keyboardActive && isUsingController)
            {
                isUsingController = false;
                InputDeviceChanged?.Invoke(InputDeviceType.KeyboardMouse);
            }
        }

        // Check for mouse movement or clicks (only significant movement)
        if (Mouse.current != null && isUsingController)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame ||
                Mouse.current.rightButton.wasPressedThisFrame ||
                Mouse.current.delta.magnitude > 10f)
            {
                isUsingController = false;
                InputDeviceChanged?.Invoke(InputDeviceType.KeyboardMouse);
            }
        }
    }

    /// <summary>
    /// Callback for when input actions change
    /// </summary>
    private void OnActionChange(object obj, InputActionChange change)
    {
        if (change == InputActionChange.ActionPerformed)
        {
            var action = obj as InputAction;
            if (action != null && action.activeControl != null)
            {
                var device = action.activeControl.device;
                bool wasUsingController = isUsingController;
                
                isUsingController = device is Gamepad;
                
                // Only invoke event if device type changed
                if (wasUsingController != isUsingController)
                {
                    InputDeviceChanged?.Invoke(isUsingController ? InputDeviceType.Gamepad : InputDeviceType.KeyboardMouse);
                }
            }
        }
    }

    /// <summary>
    /// Applies deadzone filtering to joystick input
    /// </summary>
    private void HandleDeadzones()
    {
        // Apply deadzone for joystick movement
        if (move.magnitude < joystickDeadzone)
        {
            move = Vector2.zero;
        }

        // Apply deadzone so playable character's crouch only triggers on significant downward input
        if (Math.Abs(move.y) < verticalDeadzone)
        {
            move.y = 0f;
        }
    }

    private void HandlePlayerActions()
    {
        if (interactAction.WasPressedThisFrame())
            InteractEvent?.Invoke(this, EventArgs.Empty);

        if (dashAction.WasPressedThisFrame())
            DashEvent?.Invoke(this, EventArgs.Empty);

        if (attackAction.WasPressedThisFrame())
            AttackEvent?.Invoke(this, EventArgs.Empty);

        if (toggleInventoryAction.WasPressedThisFrame())
            ToggleInventoryEvent?.Invoke(this, EventArgs.Empty);

        if(pauseAction.WasPressedThisFrame()){
            PauseEvent?.Invoke(this, EventArgs.Empty);
        }
    }

    private void HandleUIInput()
    {
        if (navigateAction.WasPressedThisFrame()) {
            Vector2 navigationDirection = navigateAction.ReadValue<Vector2>();
            NavigateEvent?.Invoke(this, navigationDirection);
            
            // Fire specific navigation events for menu systems
            if (navigationDirection.y < -0.5f) {
                OnUINavigateDown?.Invoke();
            }
            else if (navigationDirection.y > 0.5f) {
                OnUINavigateUp?.Invoke();
            }
        }

        if (submitAction.WasPressedThisFrame()) {
            SubmitEvent?.Invoke(this, EventArgs.Empty);
            OnUISubmit?.Invoke();
        }

        if(cancelAction.WasPressedThisFrame())
            CancelEvent?.Invoke(this, EventArgs.Empty);

        if(skipAction.WasPressedThisFrame()){
            OnSkipSubmit?.Invoke();
        }
    }

    private void OnEnable()
    {
        if (input != null)
        {
            input.Player.Enable();
            input.UI.Enable();
        }
    }

    private void OnDisable()
    {
        if (input != null)
        {
            input.Player.Disable();
            input.UI.Disable();
        }
    }

    # region Locking and Unlocking Player Input

    public void LockPlayerInput()
    {
        input.Player.Disable();
    }

    public void UnlockPlayerInput()
    {
        input.Player.Enable();
    }

    public void LockMovement()
    {
        moveAction.Disable();
    }

    public void UnlockMovement()
    {
        moveAction.Enable();
    }

    public void LockJump()
    {
        jumpAction.Disable();
    }

    public void UnlockJump()
    {
        jumpAction.Enable();
    }

    public void LockAttack()
    {
        attackAction.Disable();
    }

    public void UnlockAttack()
    {
        attackAction.Enable();
    }

    public void LockDash()
    {
        dashAction.Disable();
    }

    public void UnlockDash()
    {
        dashAction.Enable();
    }

    public void LockInteraction()
    {
        interactAction.Disable();
    }

    public void UnlockInteraction()
    {
        interactAction.Enable();
    }

    public void LockToggleInventory()
    {
        toggleInventoryAction.Disable();
    }

    public void UnlockToggleInventory()
    {
        toggleInventoryAction.Enable();
    }

    # endregion

    # region Locking and Unlocking UI Input

    public void LockUIInput()
    {
        input.UI.Disable();
    }

    public void UnlockUIInput()
    {
        input.UI.Enable();
    }

    public void LockInventoryInput()
    {
        toggleInventoryAction.Disable();
    }

    public void UnlockInventoryInput()
    {
        toggleInventoryAction.Enable();
    }

    public void LockPauseInput()
    {
        pauseAction.Disable();
    }

    public void UnlockPauseInput()
    {
        pauseAction.Enable();
    }

    public void LockNavigation()
    {
        navigateAction.Disable();
    }

    public void UnlockNavigation()
    {
        navigateAction.Enable();
    }

    public void LockSubmit()
    {
        submitAction.Disable();
    }

    public void UnlockSubmit()
    {
        submitAction.Enable();
    }

    public void LockSkip()
    {
        skipAction.Disable();
    }

    public void UnlockSkip()
    {
        skipAction.Enable();
    }

    # endregion
}
