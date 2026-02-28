using UnityEngine;

public class ExternalForceSystem
{
    private Vector2 accumulatedForce;
    private float decayRate;

    public ExternalForceSystem(float decayRate = 5f)
    {
        this.decayRate = decayRate;
    }

    public void AddForce(Vector2 force)
    {
        accumulatedForce += force;
    }

    public void Tick(float deltaTime)
    {
        accumulatedForce = Vector2.Lerp(accumulatedForce, Vector2.zero, decayRate * deltaTime);
    }

    public Vector2 GetForce()
    {
        return accumulatedForce;
    }

    public void Reset()
    {
        accumulatedForce = Vector2.zero;
    }
}
