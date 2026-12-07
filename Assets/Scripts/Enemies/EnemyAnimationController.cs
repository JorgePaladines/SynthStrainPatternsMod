public class EnemyAnimationController : AnimationController
{
    public override void TakeDamageAnimation()
    {
        animator.SetTrigger("TakeDamage");
    }

    public override void PlayDeathAnimation()
    {
        animator.SetTrigger("Die");
    }
}