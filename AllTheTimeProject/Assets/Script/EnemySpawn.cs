using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;

public class MonsterSpawnManager : NetworkBehaviour
{
    [SerializeField] private GameObject monsterPrefab;
    [SerializeField] private Transform[] spawnPoints;

    private int currentSpawnIndex = 0;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        NetworkManager.Singleton.OnClientConnectedCallback += HandleClientConnected;
    }

    private void HandleClientConnected(ulong clientId)
    {
        Vector3 spawnPos = GetNextSpawnPosition();
        SpawnMonsterForClient(clientId, spawnPos);
    }

    private void SpawnMonsterForClient(ulong clientId, Vector3 spawnPos)
    {
        if (monsterPrefab == null)
        {
            Debug.LogError("Monster prefab is not assigned in the inspector.");
            return;
        }

        GameObject monster = Instantiate(monsterPrefab, spawnPos, Quaternion.identity);
        NetworkObject netObj = monster.GetComponent<NetworkObject>();

        if (netObj != null)
        {
            netObj.SpawnWithOwnership(clientId);
            Debug.Log($"[Server] Spawned monster for client {clientId} at {spawnPos}");
        }
        else
        {
            Debug.LogError("The monster prefab does not contain a NetworkObject component.");
        }
    }

    private Vector3 GetNextSpawnPosition()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            return Vector3.zero;
        }

        Vector3 pos = spawnPoints[currentSpawnIndex].position;
        currentSpawnIndex = (currentSpawnIndex + 1) % spawnPoints.Length;
        return pos;
    }
}

