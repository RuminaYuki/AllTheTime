using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimationController : MonoBehaviour, IAnimationController
{
    private Animator animator;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void PlayCharge()
    {
        animator.SetTrigger("Charge");
    }

    public void PlayAttack()
    {
        animator.SetTrigger("Attack");
    }

    public void SetIsMoving(bool isMoving)
    {
        animator.SetBool("IsMoving", isMoving);
    }

    public void ResetTrigger(string trigger)
    {
        animator.ResetTrigger(trigger);
    }
}
