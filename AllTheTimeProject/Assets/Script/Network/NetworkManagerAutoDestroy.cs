using Unity.Netcode;
using UnityEngine;

public class NetworkManagerAutoDestroy : MonoBehaviour
{
    private void Awake()
    {
        var existing = FindObjectsOfType<NetworkManager>();
        if (existing.Length > 1)
        {
            Debug.LogWarning("Multiple NetworkManagers found. Destroying this one.");
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }
}
