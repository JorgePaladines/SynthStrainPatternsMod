using UnityEngine;
using UnityEngine.UIElements;

public class PlayerHealthUIController : MonoBehaviour
{
    private PlayerController player;
    private HealthBar healthBar;

    private UIDocument uiDocument;
    private VisualElement root;
    private VisualElement healthBarFill;

    private void Awake()
    {
        uiDocument = GetComponent<UIDocument>();
        FindPlayerComponents();
    }

    /// <summary>
    /// Re-initializes player components when enabled
    /// </summary>
    private void OnEnable()
    {
        // Re-find components if they were lost (e.g., scene reload)
        if (player == null || healthBar == null)
        {
            FindPlayerComponents();
        }
    }

    /// <summary>
    /// Finds and assigns player-related components
    /// </summary>
    private void FindPlayerComponents()
    {
        player = FindFirstObjectByType<PlayerController>();
        
        if (player == null)
        {
            Debug.LogError("PlayerHealthUIController: PlayerController not found in scene!");
            enabled = false; // Disable this component if no player
            return;
        }

        healthBar = player.GetComponent<HealthBar>();
        
        if (healthBar == null)
        {
            Debug.LogError($"PlayerHealthUIController: HealthBar component not found on {player.name}!");
            enabled = false;
            return;
        }

        SetupUI();
    }

    /// <summary>
    /// Sets up the health bar UI elements
    /// </summary>
    private void SetupUI()
    {
        if (uiDocument == null || healthBar == null) return;

        root = uiDocument.rootVisualElement.Q<VisualElement>("player-health-bar-root");
        healthBarFill = uiDocument.rootVisualElement.Q<VisualElement>("player-health-bar-fill");

        if (root == null || healthBarFill == null)
        {
            Debug.LogError("PlayerHealthUIController: Could not find health bar UI elements!");
            return;
        }

        // Set root width to match max health
        root.style.width = healthBar.MaxHealth;

        // Subscribe to health changes
        UpdateHealthBar();
    }

    private void Update()
    {
        if (healthBar != null)
        {
            UpdateHealthBar();
        }
    }

    /// <summary>
    /// Updates the health bar UI based on current health
    /// </summary>
    private void UpdateHealthBar()
    {
        if (healthBarFill == null || healthBar == null) return;

        // Calculate percentage of current health
        float healthPercentage = healthBar.CurrentHealth / healthBar.MaxHealth * 100f;
        
        // Set fill width as percentage
        healthBarFill.style.width = Length.Percent(healthPercentage);
    }
}
