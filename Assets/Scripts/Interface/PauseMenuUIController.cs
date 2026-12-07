using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PauseMenuUIController : MonoBehaviour
{
    [Header("UI Document")]
    private UIDocument pauseMenuDocument;

    [Header("References")]
    private PauseMenuManager pauseMenuManager;

    // UI Elements
    private VisualElement rootContainer;
    private Button resumeButton;
    private Button restartButton;
    private Button mainMenuButton;
    private Label resumeLabel;
    private Label restartLabel;
    private Label mainMenuLabel;

    // Navigation
    private List<Button> menuButtons = new List<Button>();
    private List<Label> menuLabels = new List<Label>();
    private int currentIndex = 0;
    private bool isSubmitting = false;

    void Awake()
    {
        pauseMenuManager = GetComponent<PauseMenuManager>();
        pauseMenuDocument = GetComponent<UIDocument>();
    }

    void OnEnable()
    {
        InitializeUI();
        RegisterInputCallbacks();
        SetHoveredButton(0); // Start with resume button hovered
    }

    void OnDisable()
    {
        UnregisterInputCallbacks();
    }

    /// <summary>
    /// Initializes all UI elements and references
    /// </summary>
    private void InitializeUI()
    {
        if (pauseMenuDocument == null)
        {
            Debug.LogError("PauseMenuUIController: UIDocument is not assigned!");
            return;
        }

        rootContainer = pauseMenuDocument.rootVisualElement.Q<VisualElement>("root-container");

        // Get buttons
        resumeButton = pauseMenuDocument.rootVisualElement.Q<Button>("resume");
        restartButton = pauseMenuDocument.rootVisualElement.Q<Button>("restart");
        mainMenuButton = pauseMenuDocument.rootVisualElement.Q<Button>("main-menu-return");

        // Get labels
        resumeLabel = resumeButton.Q<Label>();
        restartLabel = restartButton.Q<Label>();
        mainMenuLabel = mainMenuButton.Q<Label>();

        rootContainer.style.display = DisplayStyle.None;

        // Populate navigation lists
        menuButtons.Clear();
        menuLabels.Clear();
        
        menuButtons.Add(resumeButton);
        menuButtons.Add(restartButton);
        menuButtons.Add(mainMenuButton);

        menuLabels.Add(resumeLabel);
        menuLabels.Add(restartLabel);
        menuLabels.Add(mainMenuLabel);

        currentIndex = 0;
        isSubmitting = false;
    }

    /// <summary>
    /// Shows the pause menu UI
    /// </summary>
    public void ShowPauseMenu()
    {
        for (int i = 1; i < menuButtons.Count; i++)
        {
            SetNotSelectedButton(i);
        }

        SetHoveredButton(0);
        currentIndex = 0;
        rootContainer.style.display = DisplayStyle.Flex;
    }

    /// <summary>
    /// Hides the pause menu UI
    /// </summary>
    public void HidePauseMenu()
    {
        rootContainer.style.display = DisplayStyle.None;
    }

    /// <summary>
    /// Registers input callbacks for menu navigation
    /// </summary>
    private void RegisterInputCallbacks()
    {
        if (InputController.Instance != null)
        {
            InputController.Instance.OnUINavigateDown += OnNavigateDown;
            InputController.Instance.OnUINavigateUp += OnNavigateUp;
            InputController.Instance.OnUISubmit += OnSubmit;
        }
    }

    /// <summary>
    /// Unregisters input callbacks
    /// </summary>
    private void UnregisterInputCallbacks()
    {
        if (InputController.Instance != null)
        {
            InputController.Instance.OnUINavigateDown -= OnNavigateDown;
            InputController.Instance.OnUINavigateUp -= OnNavigateUp;
            InputController.Instance.OnUISubmit -= OnSubmit;
        }
    }

    /// <summary>
    /// Handles down navigation input
    /// </summary>
    private void OnNavigateDown()
    {
        if (isSubmitting && !pauseMenuManager.IsPaused) return;

        SetNotSelectedButton(currentIndex);
        currentIndex = (currentIndex + 1) % menuButtons.Count; // Wrap around
        SetHoveredButton(currentIndex);
    }

    /// <summary>
    /// Handles up navigation input
    /// </summary>
    private void OnNavigateUp()
    {
        if (isSubmitting && !pauseMenuManager.IsPaused) return;

        SetNotSelectedButton(currentIndex);
        currentIndex = (currentIndex - 1 + menuButtons.Count) % menuButtons.Count; // Wrap around
        SetHoveredButton(currentIndex);
    }

    /// <summary>
    /// Handles submit input
    /// </summary>
    private void OnSubmit()
    {
        if (isSubmitting || !pauseMenuManager.IsPaused) return;

        isSubmitting = true;
        SetSelectedButton(currentIndex);
        StartCoroutine(ExecuteButtonAction(currentIndex));
    }

    /// <summary>
    /// Sets the hovered state for a button
    /// </summary>
    private void SetHoveredButton(int index)
    {
        menuButtons[index].RemoveFromClassList("menu-button-not-selected");
        menuButtons[index].RemoveFromClassList("menu-button-selected");
        menuButtons[index].AddToClassList("menu-button-hovered");

        menuLabels[index].RemoveFromClassList("button-label-not-selected");
        menuLabels[index].RemoveFromClassList("button-label-selected");
        menuLabels[index].AddToClassList("button-label-hovered");
    }

    /// <summary>
    /// Removes hovered classes from a button
    /// </summary>
    private void SetNotSelectedButton(int index)
    {
        menuButtons[index].RemoveFromClassList("menu-button-hovered");
        menuButtons[index].RemoveFromClassList("menu-button-selected");
        menuButtons[index].AddToClassList("menu-button-not-selected");

        menuLabels[index].RemoveFromClassList("button-label-hovered");
        menuLabels[index].RemoveFromClassList("button-label-selected");
        menuLabels[index].AddToClassList("button-label-not-selected");
    }

    /// <summary>
    /// Sets the selected state for a button
    /// </summary>
    private void SetSelectedButton(int index)
    {
        menuButtons[index].RemoveFromClassList("menu-button-hovered");
        menuButtons[index].RemoveFromClassList("menu-button-not-selected");
        menuButtons[index].AddToClassList("menu-button-selected");

        menuLabels[index].RemoveFromClassList("button-label-hovered");
        menuLabels[index].RemoveFromClassList("button-label-not-selected");
        menuLabels[index].AddToClassList("button-label-selected");
    }

    /// <summary>
    /// Executes the button action after 1 second delay
    /// </summary>
    private IEnumerator ExecuteButtonAction(int index)
    {
        yield return new WaitForSecondsRealtime(0.5f); // Use realtime to work when Time.timeScale = 0

        SetNotSelectedButton(index);

        switch (index)
        {
            case 0: // Resume
                pauseMenuManager.Resume();
                break;
            case 1: // Restart
                pauseMenuManager.Restart();
                break;
            case 2: // Main Menu
                pauseMenuManager.MainMenu();
                break;
        }

        isSubmitting = false;
    }
}
