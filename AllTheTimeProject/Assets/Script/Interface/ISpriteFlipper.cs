using UnityEngine;
public interface ISpriteFlipper
{
    void FlipByVelocity(Vector2 velocity);
    void FlipByTarget(Transform target);
}
