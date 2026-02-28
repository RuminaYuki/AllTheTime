using UnityEngine;

public class SpriteFlipper : ISpriteFlipper
{
    private Transform origin;
    public SpriteFlipper(Transform origin) { this.origin = origin; }
    public void FlipByVelocity(Vector2 velocity)
    {
        if (velocity.x == 0) return;
        if (Mathf.Abs(velocity.x) > 0.01f)
            origin.localScale = new Vector3(velocity.x > 0 ? 1 : -1, 1, 1);
    }

    public void FlipByTarget(Transform target)
    {
        float dir = target.position.x - origin.position.x;
        origin.localScale = new Vector3(dir >= 0 ? 1 : -1, 1, 1);
    }
}
