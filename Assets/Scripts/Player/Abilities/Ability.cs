using System;
using UnityEngine;

/// <summary>
/// DESIGN PATTERN: Bridge (Abstraction)
/// Base class for all player abilities that defines common behavior.
/// Delegates the actual execution logic to an IAbilityImplementation.
/// </summary>
public abstract class Ability : MonoBehaviour
{
    #region Common Components
    public PlayerController player { get; private set; }
    public Rigidbody2D rigidBody { get; private set; }
    public AudioSource audioSource { get; private set; }
    #endregion

    #region Ability State
    [Header("Ability Settings")]
    [SerializeField] protected string abilityName;
    [SerializeField] protected bool isEnabled = true;
    [SerializeField] protected bool isActive = false;
    
    [Header("Audio")]
    [SerializeField] protected AudioClip abilitySound;
    [SerializeField] protected AudioClip powerAbilitySound;
    
    [Header("Cooldown Settings")]
    [SerializeField] protected float cooldownTime = 0f;
    protected float cooldownTimer = 0f;
    
    public virtual bool CanUseAbility => isEnabled; // Additional checks can be added in derived classes
    public bool IsOnCooldown => cooldownTimer > 0f;
    public bool IsActive => isActive;
    public string AbilityName => abilityName;
    #endregion

    #region Bridge Pattern - Implementation
    protected IAbilityImplementation implementation;
    
    /// <summary>
    /// Sets the implementation for this ability (Bridge pattern)
    /// </summary>
    public void SetImplementation(IAbilityImplementation newImplementation)
    {
        implementation = newImplementation;
    }
    #endregion

    #region Events
    public event EventHandler OnAbilityStart;
    public event EventHandler OnAbilityEnd;
    public event EventHandler OnAbilityEnabled;
    public event EventHandler OnAbilityDisabled;
    #endregion

    #region Unity Lifecycle
    protected virtual void Awake()
    {
        // Get common components
        player = GetComponentInParent<PlayerController>();
        rigidBody = GetComponentInParent<Rigidbody2D>();
        
        // Setup audio
        if (abilitySound != null || powerAbilitySound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            if (abilitySound != null)
            {
                audioSource.clip = abilitySound;
            }
        }

        // Initialize implementation (can be overridden in derived classes)
        InitializeImplementation();
    }

    protected virtual void Start()
    {
        SubscribeToEvents();
    }

    protected virtual void Update()
    {
        UpdateCooldown();
    }

    protected virtual void OnDestroy()
    {
        UnsubscribeFromEvents();
    }
    #endregion

    #region Abstract Methods
    /// <summary>
    /// Initialize the default implementation for this ability
    /// </summary>
    protected abstract void InitializeImplementation();
    
    /// <summary>
    /// Subscribe to input and other events
    /// </summary>
    protected abstract void SubscribeToEvents();
    
    /// <summary>
    /// Unsubscribe from all events
    /// </summary>
    protected abstract void UnsubscribeFromEvents();
    
    /// <summary>
    /// Check if ability-specific conditions are met
    /// </summary>
    protected abstract bool CanActivate();
    #endregion

    #region Ability Execution
    /// <summary>
    /// Attempts to activate the ability
    /// </summary>
    public bool TryUseAbility()
    {
        if (!CanUseAbility || player == null)
        {
            return false;
        }

        if (!CanActivate())
        {
            return false;
        }

        if (implementation == null || !implementation.CanExecute(player))
        {
            return false;
        }

        StartAbility();
        return true;
    }

    /// <summary>
    /// Starts the ability execution
    /// </summary>
    protected virtual void StartAbility()
    {
        isActive = true;
        OnAbilityStart?.Invoke(this, EventArgs.Empty);

        // Execute through implementation
        implementation.OnAbilityStart(player);
        implementation.Execute(player);
        
        // Start cooldown
        StartCooldown();
    }

    /// <summary>
    /// Ends the ability execution
    /// </summary>
    protected virtual void EndAbility()
    {
        isActive = false;
        implementation?.OnAbilityEnd(player);
        OnAbilityEnd?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Force stops the ability immediately
    /// </summary>
    public virtual void ForceStop()
    {
        if (isActive)
        {
            StopAllCoroutines();
            EndAbility();
        }
    }
    #endregion

    #region Cooldown Management
    /// <summary>
    /// Starts the cooldown timer
    /// </summary>
    protected void StartCooldown()
    {
        cooldownTimer = cooldownTime;
    }

    /// <summary>
    /// Updates the cooldown timer
    /// </summary>
    protected void UpdateCooldown()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }
    }

    /// <summary>
    /// Resets the cooldown immediately
    /// </summary>
    public void ResetCooldown()
    {
        cooldownTimer = 0f;
    }

    /// <summary>
    /// Gets remaining cooldown time
    /// </summary>
    public float GetCooldownRemaining()
    {
        return Mathf.Max(0f, cooldownTimer);
    }
    #endregion

    #region Enable/Disable
    /// <summary>
    /// Enables the ability
    /// </summary>
    public virtual void Enable(object sender = null, EventArgs e = null)
    {
        isEnabled = true;
        OnAbilityEnabled?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Disables the ability
    /// </summary>
    public virtual void Disable(object sender = null, EventArgs e = null)
    {
        isEnabled = false;
        OnAbilityDisabled?.Invoke(this, EventArgs.Empty);
    }
    #endregion

    #region Audio
    /// <summary>
    /// Plays the ability sound (supports power attack variations)
    /// </summary>
    protected virtual void PlayAbilitySound()
    {
        if (audioSource == null) return;
        audioSource.PlayOneShot(abilitySound);

        // // Check for power attack (if rhythm system exists)
        // if (RhythmManager.Instance != null && RhythmManager.Instance.usePowerAttack && powerAbilitySound != null)
        // {
        //     audioSource.PlayOneShot(powerAbilitySound);
        // }
        // else if (abilitySound != null)
        // {
        //     audioSource.PlayOneShot(abilitySound);
        // }
    }
    #endregion

    #region Helper Methods - Cross-Ability Communication
    /// <summary>
    /// Gets another ability component
    /// </summary>
    protected T GetAbility<T>() where T : Ability
    {
        return GetComponent<T>();
    }

    /// <summary>
    /// Disables other abilities (useful for preventing conflicts)
    /// </summary>
    protected void DisableOtherAbilities()
    {
        Ability[] abilities = GetComponents<Ability>();
        foreach (Ability ability in abilities)
        {
            if (ability != this)
            {
                ability.Disable();
            }
        }
    }

    /// <summary>
    /// Enables other abilities
    /// </summary>
    protected void EnableOtherAbilities()
    {
        Ability[] abilities = GetComponents<Ability>();
        foreach (Ability ability in abilities)
        {
            if (ability != this)
            {
                ability.Enable();
            }
        }
    }
    #endregion
}