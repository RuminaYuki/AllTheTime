using UnityEngine;

public class ForceEntry
{
    public ForceApplyMode mode;
    public Vector2 constantForce;
    public ExternalForceSystem externalForceSystem;

    public ForceEntry(ForceApplyMode mode, float decayRate = 5f)
    {
        this.mode = mode;
        if (mode == ForceApplyMode.Decay)
            externalForceSystem = new ExternalForceSystem(decayRate);
    }

    public void SetForce(Vector2 force)
    {
        if (mode == ForceApplyMode.Constant)
            constantForce = force;
        else
            externalForceSystem.AddForce(force);
    }

    public void Tick(float deltaTime)
    {
        if (mode == ForceApplyMode.Decay)
            externalForceSystem.Tick(deltaTime);
    }

    public Vector2 GetForce()
    {
        return mode == ForceApplyMode.Constant ? constantForce : externalForceSystem.GetForce();
    }

    public void Clear()
    {
        constantForce = Vector2.zero;
        externalForceSystem?.Reset();
    }
}
