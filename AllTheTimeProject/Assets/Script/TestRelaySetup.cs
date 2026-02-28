using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TestRelaySetup : MonoBehaviour
{
    [SerializeField] private MatchDataSO matchData;
    [SerializeField] private TMP_InputField joincodeInputField;
    [SerializeField] private TMP_InputField playerName;

    private async void Start()
    {
        await EnsureSignedInAsync();
    }

    private async ValueTask EnsureSignedInAsync()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            await UnityServices.InitializeAsync();
        }

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
    }

    public async void CreateRelay()
    {
        await EnsureSignedInAsync();

        var allocation = await RelayService.Instance.CreateAllocationAsync(3);
        var joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

        matchData.isHost = true;
        matchData.joinCode = joinCode;
        matchData.relayServerData = new RelayServerData(allocation, "dtls");

        matchData.playerName = playerName.text;

        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetRelayServerData(matchData.relayServerData);

        NetworkManager.Singleton.StartHost();
        NetworkManager.Singleton.SceneManager.LoadScene("GameplayScene", LoadSceneMode.Single);
    }

    public async void JoinRelay()
    {
        await EnsureSignedInAsync();

        string code = joincodeInputField.text.Trim();

        if (string.IsNullOrEmpty(code))
        {
            Debug.LogWarning("❗ Join code is empty. Please enter a code.");
            return;
        }

        try
        {
            var joinAllocation = await RelayService.Instance.JoinAllocationAsync(code);

            matchData.isHost = false;
            matchData.joinCode = code;
            matchData.relayServerData = new RelayServerData(joinAllocation, "dtls");

            matchData.playerName = playerName.text;

            var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            transport.SetRelayServerData(matchData.relayServerData);

            NetworkManager.Singleton.StartClient();
        }
        catch (RelayServiceException ex)
        {
            Debug.LogError($"❌ Failed to join relay: {ex.Message}");
            // คุณสามารถแสดงข้อความใน UI ตรงนี้ได้ เช่น popup หรือ text error
        }
    }
}
