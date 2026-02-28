using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Services.Authentication;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkDisconnectHandler : MonoBehaviour
{
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    public void LeaveGame()
    {
        // ✅ 1. ปิด NetworkManager
        if (NetworkManager.Singleton != null)
        {
            if (NetworkManager.Singleton.IsHost)
                NetworkManager.Singleton.Shutdown();
            else if (NetworkManager.Singleton.IsClient)
                NetworkManager.Singleton.Shutdown();
        }

        // ✅ 2. ล้างข้อมูล Authentication ถ้าใช้ anonymous login
        if (AuthenticationService.Instance.IsSignedIn)
        {
            AuthenticationService.Instance.SignOut();
        }

        // ✅ 3. โหลด Scene Main Menu
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
