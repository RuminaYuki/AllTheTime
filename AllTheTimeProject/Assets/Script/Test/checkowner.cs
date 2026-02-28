using Unity.Netcode;
using UnityEngine;

public class checkowner : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        Debug.Log($"[EnemyController] {name} | isOwner: {IsOwner}, isServer: {IsServer}, isClient: {IsClient}");
    }
}
