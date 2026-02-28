using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class EnemySpawner_Test : NetworkBehaviour
{
    [SerializeField] private GameObject[] enemyPrefab;
    [SerializeField] private int[] percentOfRandom;
    [SerializeField] private float radiusArea;
    [SerializeField] private float startCooldown;
    [SerializeField] private float exponentialRuduceCooldown;
    [SerializeField] private float minCooldown;

    private float currentCooldown;
    
    public override void OnNetworkSpawn()
    {
        if (!IsServer)
        {
            enabled = false;
            return;
        }
        if (enemyPrefab.Length != percentOfRandom.Length) Debug.Log("Array.Length incorrect");
        StopAllCoroutines();
        if (currentCooldown == 0)
        {
            currentCooldown = startCooldown;
        }
        StartCoroutine(LoopSpawnEnemy());
    }
    private IEnumerator LoopSpawnEnemy()
    {
        float reduceCooldown = 1 - (exponentialRuduceCooldown / 100);
        while (true)
        {
            Spawn();
            currentCooldown = Mathf.Max(currentCooldown * reduceCooldown, minCooldown);
            yield return new WaitForSeconds(currentCooldown);
        }
    }






    private void Spawn()
    {
        int randomIndex = GetPercentRandomIndex();
        GameObject enemy = Instantiate(enemyPrefab[randomIndex], GetRandomPositionAround(transform.position, radiusArea), Quaternion.identity);
        enemy.GetComponent<NetworkObject>().Spawn(true);
    }

    private Vector2 GetRandomPositionAround(Vector2 center, float radius)
    {
        return center + (Random.insideUnitCircle * radius);
    }

    private int GetPercentRandomIndex()
    {
        int totalPercent = 0;
        foreach (int i in percentOfRandom) totalPercent += i;
        int randomPercent = Random.Range(1, totalPercent + 1);
        //Debug.Log($"num of random = {randomPercent}");
        int currentPercent = 0;
        for (int i = 0; i < percentOfRandom.Length; i++)
        {
            currentPercent += percentOfRandom[i];
            //Debug.Log($"currentPercent {i + 1}st time = {currentPercent}");
            if (randomPercent <= currentPercent)
            {
                //Debug.Log($"finalIndex = {i}");
                return i;
            }
        }
        return 0;
    }
}
