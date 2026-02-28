public interface IAnimationController
{
    void PlayAttack();
    void PlayCharge();
    void SetIsMoving(bool isMoving);
    void ResetTrigger(string trigger);
}
