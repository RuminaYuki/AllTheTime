using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestreceiveKnockback : MonoBehaviour,IKnockbackReceiver
{
    private MovementSystem movementSystem;
    private void Start()
    {
        movementSystem = GetComponent<MovementSystem>();
    }
    public void ApplyKnockback(Vector2 sourcePosition, float force, float decay)
    {
        Vector2 dir = ((Vector2)transform.position - sourcePosition).normalized;
        movementSystem.ApplyForce(ForceSourceType.Knockback, dir * force, ForceApplyMode.Decay);
    }
}
