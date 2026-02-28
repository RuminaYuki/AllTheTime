using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class AttackHitbox : NetworkBehaviour
{
    [SerializeField] private float damage = 1f;
    [SerializeField] private float knockbackForce = 50f;
    [SerializeField] private float decayKnockback = 10;

    private HashSet<ulong> hitTargets = new();
    private float nextAttack;
    private float cooldownAttack = 0.5f;

    private void Update()
    {
        if(Time.time > nextAttack)
        {
            hitTargets.Clear();
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsOwner) return;
        if (!other.TryGetComponent<NetworkObject>(out var netObj)) return;

        ulong targetId = netObj.NetworkObjectId;

        if (hitTargets.Contains(targetId)) return;
        nextAttack = Time.time + cooldownAttack;
        hitTargets.Add(targetId);

        if (netObj.OwnerClientId == NetworkManager.ServerClientId)
        {
        // ไม่มี Owner = เป็นของ Server (เช่น มอนสเตอร์)
        SendHitServerRpc(targetId);
        }
        else
        {
        // มี Owner = เป็นของ Client (เช่น Player)
        ApplyKnockbackVisualClientRpc(targetId, knockbackForce, decayKnockback);
        SendHitServerRpc(targetId); // ยังควรส่งไปให้ server ทำ damage ด้วย
        }
    }

    [ServerRpc]
    private void SendHitServerRpc(ulong targetId)
    {
        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var targetObj)) return;

        if (targetObj.TryGetComponent<IDamageable>(out var targetDam))
        {
            targetDam.TakeDamage(damage);
        }

        if (targetObj.TryGetComponent<IKnockbackReceiver>(out var targetKnock))
        {
            targetKnock.ApplyKnockback(transform.position, knockbackForce, decayKnockback);
        }
    }

    [ClientRpc]
    private void ApplyKnockbackVisualClientRpc(ulong targetId, float force, float decay)
    {
        if (IsServer) return;

        if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var targetObj))
        {
            if (targetObj.TryGetComponent<IKnockbackReceiver>(out var targetKnock))
            {
                targetKnock.ApplyKnockback(transform.position, force, decay);
            }
        }
    }
}
