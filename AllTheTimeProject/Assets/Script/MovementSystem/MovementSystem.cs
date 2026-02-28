using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovementSystem : MonoBehaviour
{
    private Rigidbody2D rb;

    private Dictionary<ForceSourceType, ForceEntry> forces = new();
    public Rigidbody2D Rb => rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        foreach (var entry in forces.Values)
        {
            entry.Tick(Time.fixedDeltaTime);
        }

        ApplyForces();
    }

    private void ApplyForces()
    {
        Vector2 totalForce = Vector2.zero;

        foreach (var entry in forces.Values)
        {
            totalForce += entry.GetForce();
        }
        rb.velocity = totalForce;
    }

    // ✅ ฟังก์ชันที่ class อื่นใช้
    public void ApplyForce(ForceSourceType type, Vector2 value, ForceApplyMode mode, float decayRate = 5f)
    {
        if (!forces.ContainsKey(type))
        {
            forces[type] = new ForceEntry(mode, decayRate);
        }

        forces[type].SetForce(value);
    }

    public void RemoveForce(ForceSourceType type)
    {
        if (forces.ContainsKey(type))
        {
            forces[type].Clear();
        }
    }
}
