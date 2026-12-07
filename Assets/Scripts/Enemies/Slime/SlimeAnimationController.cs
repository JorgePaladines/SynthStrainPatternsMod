using UnityEngine;

[RequireComponent(typeof(Slime))]
public class SlimeAnimationController : EnemyAnimationController
{
    private Slime slime;
    [field: SerializeField] public ParticleSystem hitEffect { get; private set; }

    private void Start()
    {
        slime = GetComponent<Slime>();
        if(slime == null)
        {
            slime = GetComponentInParent<Slime>();
        }
        if(slime == null)
        {
            slime = GetComponentInChildren<Slime>();
        }

        slime.SlimeStateChanged += OnSlimeStateChanged;
    }

    /// <summary>
    /// Handles slime state changes and triggers corresponding animations
    /// </summary>
    private void OnSlimeStateChanged(Slime.SlimeState state)
    {
        animator.SetTrigger(state.ToString());
    }

    /// <summary>
    /// Plays the death animation and spawns hit effect
    /// </summary>
    public override void PlayDeathAnimation()
    {
        if(hitEffect != null){
            ParticleSystem instance = Instantiate(hitEffect, transform.position, Quaternion.identity);
            Destroy(instance.gameObject, instance.main.duration + instance.main.startLifetime.constantMax);
        }
    }
}
