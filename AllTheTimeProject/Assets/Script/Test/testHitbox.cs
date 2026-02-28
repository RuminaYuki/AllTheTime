using UnityEngine;
using Unity.Netcode;

public class testHitbox : NetworkBehaviour
{
    [SerializeField] private float damage = 1f;
    [SerializeField] private float knockbackForce = 50f;
    [SerializeField] private float decayKnockback = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsOwner) return;
        if (!other.TryGetComponent<NetworkObject>(out var netObj)) return;
        if (other.TryGetComponent<IKnockbackReceiver>(out var targetKnock))
        {
            targetKnock.ApplyKnockback(transform.position, knockbackForce, decayKnockback);
        }

        Vector3 targetPosition = other.transform.position;
        ulong targetId = netObj.NetworkObjectId;
        SendHitServerRpc(targetId);

        Debug.Log($"Hit {other.name} for {damage} damage!");
    }

    [ServerRpc]
    private void SendHitServerRpc(ulong targetId)
    {
        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var targetObj)) return;

        if (targetObj.TryGetComponent<IDamageable>(out var targetDam))
        {
            targetDam.TakeDamage(damage);
        }
    }
}

