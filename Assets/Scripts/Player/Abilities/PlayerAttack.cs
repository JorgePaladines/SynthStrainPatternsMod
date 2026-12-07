using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using System;
using static UnityEngine.ParticleSystem;

public class PlayerAttack : MonoBehaviour
{
    #region Player Components
    private PlayerController player;
    private EntityStats stats;
    private HealthBar healthBar;
    private JumpAbility jumpAbility;
    private DashAbility dashAbility;
    private StompAbility stompAbility;
    private WallJumpAbility wallJumpAbility;
    #endregion

    #region Attack Properties
    private Collider2D currentHitBox;
    private Material shaderMaterial;
    [SerializeField] Collider2D attackHitBox;
    [SerializeField] Collider2D airHitBox;
    [SerializeField] Collider2D crouchHitBox;
    [SerializeField] Collider2D sprintHitBox;
    [SerializeField] float duration = 0.1f; // Duration of the attack hitbox active time
    [SerializeField] private float powerAttackMultiplier = 1.5f;
    #endregion

    [Header("Power Attack Settings")]
    public bool attackEnabled = true;
    public bool onBeat;
    [SerializeField] private ParticleSystem powerUpEffectPrefab;
    private ParticleSystem powerUpEffect;
    private EmissionModule emission;

    #region Audio
    private AudioSource audioSource;
    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip powerAttackSound;
    #endregion

    #region Events
    public event EventHandler OnAttackStart;
    public event EventHandler OnPowerAttack;
    public event EventHandler OnAttackEnd;
    #endregion

    private void Start(){
        GameObject parent = transform.parent.gameObject;

        player = GetComponentInParent<PlayerController>();
        stats = GetComponentInParent<EntityStats>();
        healthBar = GetComponentInParent<HealthBar>();
        
        jumpAbility = GetComponent<JumpAbility>();
        dashAbility = GetComponent<DashAbility>();
        stompAbility = GetComponent<StompAbility>();
        wallJumpAbility = GetComponent<WallJumpAbility>();

        shaderMaterial = parent.GetComponentInChildren<SpriteRenderer>().material;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = attackSound;
        audioSource.playOnAwake = false;

        attackHitBox?.gameObject.SetActive(false);
        airHitBox?.gameObject.SetActive(false);
        crouchHitBox?.gameObject.SetActive(false);
        sprintHitBox?.gameObject.SetActive(false);
        currentHitBox = attackHitBox;

        if (powerUpEffectPrefab != null) {
            powerUpEffect = Instantiate(powerUpEffectPrefab, player.transform);
            powerUpEffect.Pause();
            emission = powerUpEffect.emission;
            emission.rateOverTime = 0;
        }

        if (InputController.Instance != null)
            InputController.Instance.AttackEvent += OnAttackInput;
        
        if (player != null)
        {
            player.Landed += CancelAttack;
            player.EnterCrouch += CancelAttack;
            player.ExitCrouch += CancelAttack;
        }
        
        if (jumpAbility != null)
            jumpAbility.Jumped += CancelAttack;
        
        if (dashAbility != null)
        {
            dashAbility.OnStartDash += CancelAttack;
            dashAbility.OnStartDash += DisableAttack;
            dashAbility.OnEndDash += EnableAttack;
        }
        
        if (stompAbility != null)
        {
            stompAbility.OnStartStomp += DisableAttack;
            stompAbility.OnEndStomp += EnableAttack;
        }
        
        if (wallJumpAbility != null)
        {
            wallJumpAbility.EnterWallSliding += DisableAttack;
            wallJumpAbility.ExitWallSliding += EnableAttack;
        }
    }

    private void OnDestroy()
    {
        if (InputController.Instance != null)
            InputController.Instance.AttackEvent -= OnAttackInput;
        
        if (player != null)
        {
            player.Landed -= CancelAttack;
            player.EnterCrouch -= CancelAttack;
            player.ExitCrouch -= CancelAttack;
        }
        
        if (jumpAbility != null)
            jumpAbility.Jumped -= CancelAttack;
        
        if (dashAbility != null)
        {
            dashAbility.OnStartDash -= CancelAttack;
            dashAbility.OnStartDash -= DisableAttack;
            dashAbility.OnEndDash -= EnableAttack;
        }
        
        if (stompAbility != null)
        {
            stompAbility.OnStartStomp -= DisableAttack;
            stompAbility.OnEndStomp -= EnableAttack;
        }
        
        if (wallJumpAbility != null)
        {
            wallJumpAbility.EnterWallSliding -= DisableAttack;
            wallJumpAbility.ExitWallSliding -= EnableAttack;
        }
    }

    private void Update() {
        if(powerUpEffect != null && powerUpEffectPrefab != null && powerUpEffect.transform.localPosition.z != player.facingDirection){
            powerUpEffect.transform.localPosition = new Vector3(
                powerUpEffect.transform.localPosition.x,
                powerUpEffect.transform.localPosition.y,
                player.facingDirection
            );
        }

        HandlePowerEffectEmission();
    }

    /// <summary>
    /// Input action for attacking
    /// </summary>
    public void OnAttackInput(object sender = null, EventArgs e = null) {
        if (player == null || !attackEnabled) return;
        StartCoroutine(Attack());
    }

    /// <summary>
    /// Coroutine for handling the attack process
    /// </summary>
    private IEnumerator Attack(){
        DisableAttack();
        onBeat = RhythmManager.Instance.RegisterAction(true);

        if(RhythmManager.Instance.usePowerAttack){
            OnPowerAttack?.Invoke(this, EventArgs.Empty);
            VisualFeedback();
            audioSource.clip = powerAttackSound;
            stats.SetAttackMultiplier(powerAttackMultiplier);
        }
        else{
            OnAttackStart?.Invoke(this, EventArgs.Empty);
            audioSource.clip = attackSound;
        }
        audioSource.Play();

        if(!player.isGrounded){
            currentHitBox = airHitBox;
        }
        else{
            if(player.isCrouching){
                currentHitBox = crouchHitBox;
            }
            else if(dashAbility.isSprinting){
                currentHitBox = sprintHitBox;
            }
            else {
                currentHitBox = attackHitBox;
            }
        }
        currentHitBox.gameObject.SetActive(true);

        yield return new WaitForSeconds(duration);

        OnAttackEnd?.Invoke(this, EventArgs.Empty);
        onBeat = false;
        currentHitBox.gameObject.SetActive(false);
        stats.SetAttackMultiplier(1f);
        EnableAttack();
    }

    /// <summary>
    /// Handles the power effect emission based on rhythm state
    /// </summary>
    private void HandlePowerEffectEmission() {
        if(RhythmManager.Instance.usePowerAttack){
            emission.rateOverTime = 100;
            // Don't modify material during invulnerability (flash effect is active)
            if (healthBar != null && !healthBar.IsInvulnerable) shaderMaterial.SetFloat("_Amount", 0.000002f);
        }
        else if (RhythmManager.Instance.streak > 0 && RhythmManager.Instance.PlayerStillHasChance()) {
            if(!powerUpEffect.isPlaying){
                powerUpEffect.Play();
            }
            switch (RhythmManager.Instance.streak) {
                case 0:
                    emission.rateOverTime = 0;
                    if (healthBar != null && !healthBar.IsInvulnerable) shaderMaterial.SetFloat("_Amount", 0f);
                    break;
                case 1:
                    emission.rateOverTime = 10;
                    if (healthBar != null && !healthBar.IsInvulnerable) shaderMaterial.SetFloat("_Amount", 0.000001f);
                    break;
                case 2:
                    emission.rateOverTime = 50;
                    if (healthBar != null && !healthBar.IsInvulnerable) shaderMaterial.SetFloat("_Amount", 0.00001f);
                    break;
                default:
                    emission.rateOverTime = 100;
                    if (healthBar != null && !healthBar.IsInvulnerable) shaderMaterial.SetFloat("_Amount", 0.00005f);
                    break;
            }
        }
        else {
            emission.rateOverTime = 0;
            if (healthBar != null && !healthBar.IsInvulnerable) shaderMaterial.SetFloat("_Amount", 0f);
            powerUpEffect.Stop();
        }
    }

    /// <summary>
    /// Visual feedback for power attack activation
    /// </summary>
    private void VisualFeedback() {
        StartCoroutine(ResetPowerAttack());
    }

    /// <summary>
    /// Resets the power attack visual effect
    /// </summary>
    /// <returns></returns>
    private IEnumerator ResetPowerAttack(){
        yield return new WaitForSeconds(duration);
        RhythmManager.Instance.ResetPowerAttack();
    }

    public bool canAttack(){
        return attackEnabled;
    }

    public void EnableAttack(object sender = null, EventArgs e = null){
        attackEnabled = true;
    }

    public void DisableAttack(object sender = null, EventArgs e = null){
        attackEnabled = false;
    }

    public void CancelAttack(object sender = null, EventArgs e = null){
        currentHitBox?.gameObject.SetActive(false);
    }
}