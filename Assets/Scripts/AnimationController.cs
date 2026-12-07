using UnityEngine;

public abstract class AnimationController : MonoBehaviour
{
    protected Animator animator;
    protected virtual void Awake()
    {
        animator = GetComponent<Animator>();

        if (animator == null)
        {
            Debug.LogError("Animator component not found on " + gameObject.name);
        }
    }

    public abstract void TakeDamageAnimation();
    public abstract void PlayDeathAnimation();
}
