using UnityEngine;

[RequireComponent(typeof(Skeleton))]
public class SkeletonAnimationController : EnemyAnimationController
{
    private Skeleton skeleton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        skeleton = GetComponent<Skeleton>();

        skeleton.SkeletonStateChanged += OnSkeletonStateChanged;
    }

    private void OnSkeletonStateChanged(Skeleton.SkeletonState state)
    {
        // Reset all boolean parameters
        SetBool("isIdle", false);
        SetBool("isWalking", false);
        SetBool("isChasing", false);
        SetBool("isAttacking", false);

        // Set the current state to true
        switch (state)
        {
            case Skeleton.SkeletonState.Idle:
                SetBool("isIdle", true);
                break;
            case Skeleton.SkeletonState.Walking:
                SetBool("isWalking", true);
                break;
            case Skeleton.SkeletonState.Chasing:
                SetBool("isChasing", true);
                break;
            case Skeleton.SkeletonState.Attacking:
                SetBool("isAttacking", true);
                break;
        }
    }

    public void SetBool(string parameterName, bool value)
    {
        animator.SetBool(parameterName, value);
    }

    public void SetTrigger(string parameterName)
    {
        animator.SetTrigger(parameterName);
    }

    public override void TakeDamageAnimation()
    {
        if (!skeleton.isAttacking)
        {
            skeleton.SetSkeletonState(Skeleton.SkeletonState.HitDamage);
            animator.SetTrigger("TakeDamage");
        }
    }
}
