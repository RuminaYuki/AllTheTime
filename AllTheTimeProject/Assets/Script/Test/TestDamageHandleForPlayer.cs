using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class TestDamageHandleForPlayer : NetworkBehaviour, IDamageable, IKnockbackReceiver
{
    [SerializeField] private float maxHealth = 3f;
    private MovementSystem movementSystem;

    private HealthSystem healthSystem;
    void Awake()
    {
        healthSystem = new HealthSystem(maxHealth);
        healthSystem.OnDied += HandleDeath;
    }
    private void Start()
    {
        movementSystem = GetComponent<MovementSystem>();
    }
    public virtual void TakeDamage(float amount)
    {
        healthSystem.TakeDamage(amount);
    }
    private void HandleDeath()
    {
        // ✅ สั่งเฉพาะเครื่อง Owner ให้แสดง UI ตาย
        ShowDeathUIClientRpc(new ClientRpcParams
        {
            Send = new ClientRpcSendParams
            {
                TargetClientIds = new List<ulong> { OwnerClientId }
            }
        });

        // ✅ Server เป็นคนลบตัวละครออกจาก Network
        NetworkObject.Despawn();
    }

    [ClientRpc]
    private void ShowDeathUIClientRpc(ClientRpcParams rpcParams = default)
    {
        GameObject obj = GameObject.Find("UseWhenPlayerDie");
        Transform child = obj.transform.Find("Child");
        child.gameObject.SetActive(true);
    }

    public void ApplyKnockback(Vector2 sourcePosition, float force, float decay)
    {
        Vector2 dir = ((Vector2)transform.position - sourcePosition).normalized;
        movementSystem.ApplyForce(ForceSourceType.Knockback, dir * force, ForceApplyMode.Decay, decay);
    }
}
