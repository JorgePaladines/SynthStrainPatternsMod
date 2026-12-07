using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthUIController : MonoBehaviour
{
    [Header("Health Settings")]
    private float maxHealth;
    private float currentHealth;
    
    [Header("Health Bar UI")]
    [SerializeField] private GameObject healthBarContainer; // This is to make sure the healthbar is not rotated with the enemy
    [SerializeField] private GameObject healthBarPrefab; // This should be a prefab with a Slider component
    private RectTransform healthBarRectTransform;
    [SerializeField] private Vector3 healthBarOffset = new Vector3(0f, 1.2f, 0f);
    [SerializeField] private float healthBarDisplayTime = 3f;
    [SerializeField] private float damagePointsDisplayTime = 1f;
    [SerializeField] private GameObject damagePointsPrefab;
    
    // private Enemy enemy;
    private HealthBar healthBar;
    private GameObject healthBarInstance;
    private Slider healthSlider;
    private Coroutine hideHealthBarCoroutine;
    private GameObject enemyDamagePoints;
    
    private void Awake() {
        // enemy = GetComponent<Enemy>();
        healthBar = GetComponent<HealthBar>();
    }

    private void Start() {
        maxHealth = healthBar.MaxHealth;
        currentHealth = healthBar.CurrentHealth;
        InstantiateHealthBar();
        SubscribeToEvents();
    }

    private void SubscribeToEvents(){
        healthBar.OnDamageTaken += HandleDamageTaken;
        healthBar.EntityDeath += HandleDeath;
    }

    private void Update() {
        // Make sure the health bar is always on the correct orientation
        healthBarContainer.transform.rotation = Quaternion.identity;
    }
    
    /// <summary>
    /// Instantiates the health bar UI above the enemy
    /// </summary>
    private void InstantiateHealthBar() {
        healthBarInstance = Instantiate(healthBarPrefab, healthBarContainer.transform);
        
        // Position it above the enemy (the RectTransform will be positioned relative to the parent)
        healthBarRectTransform = healthBarInstance.GetComponentInChildren<RectTransform>();
        healthBarRectTransform.localPosition = healthBarOffset;
        healthBarRectTransform.localRotation = Quaternion.identity;
        
        // Get reference to the Slider component
        healthSlider = healthBarInstance.GetComponentInChildren<Slider>();
        if (healthSlider != null) {
            healthSlider.minValue = 0;
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
        else {
            Debug.LogError("Health bar prefab does not contain a Slider component!");
        }

        // Initially hide the health bar
        healthBarInstance.SetActive(false);
    }
    
    /// <summary>
    /// Handles damage taken by the enemy and updates the health bar UI
    /// </summary>
    public void HandleDamageTaken(object sender, float damage) {
        currentHealth = Mathf.Max(0, currentHealth - damage);
        healthSlider.value = currentHealth;

        ShowDamagePoints(damage);
        ShowHealthBar();
    }

    /// <summary>
    /// Displays floating damage points above the enemy
    /// </summary>
    /// <param name="damage">The amount of damage to display</param>
    private void ShowDamagePoints(float damage) {
        if(damagePointsPrefab == null) return;
        if(currentHealth > 0){
            if(enemyDamagePoints != null){
                Destroy(enemyDamagePoints);
            }
            enemyDamagePoints = Instantiate(damagePointsPrefab, healthBarContainer.transform);
            enemyDamagePoints.GetComponentInChildren<TextMeshPro>().text = ((int)damage).ToString();
            RectTransform rectTransform = enemyDamagePoints.GetComponent<RectTransform>();
            rectTransform.localPosition = healthBarOffset;
            rectTransform.localRotation = Quaternion.identity; // Always face forward
            Destroy(enemyDamagePoints, damagePointsDisplayTime);
        }
    }

    /// <summary>
    /// Shows the health bar for a set duration
    /// </summary>
    private void ShowHealthBar() {
        healthBarInstance?.SetActive(true);
        if(hideHealthBarCoroutine != null) StopCoroutine(hideHealthBarCoroutine);
        hideHealthBarCoroutine = StartCoroutine(HideHealthBarAfterDelay());
    }
    
    /// <summary>
    /// Hides the health bar after a delay
    /// </summary>
    private IEnumerator HideHealthBarAfterDelay() {
        yield return new WaitForSeconds(healthBarDisplayTime);
        healthBarInstance?.SetActive(false);
        hideHealthBarCoroutine = null;
    }

    private void HandleDeath(object sender, System.EventArgs e) {
        Destroy(healthBarInstance);
    }
}
