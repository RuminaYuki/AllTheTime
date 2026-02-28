using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerSetting : NetworkBehaviour
{
    [SerializeField] private TextMeshPro playerName;

    NetworkVariable<NetworkString> networkPlayerName = new NetworkVariable<NetworkString>("Unknow");

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            StartCoroutine(WaitThenSend());
        }

        playerName.text = networkPlayerName.Value.ToString();
        networkPlayerName.OnValueChanged += NetworkPlayerName_OnValueChanged;
    }
    private IEnumerator WaitThenSend()
    {
        UImanager ui = null;
        while ((ui = GameObject.Find("UImanager")?.GetComponent<UImanager>()) == null)
        {
            yield return null; // รอ 1 เฟรม
        }

        SendNameToServerRpc(ui.NameInputField);
    }

    [ServerRpc]
    void SendNameToServerRpc(string name)
    {
        networkPlayerName.Value = name ?? "Unknow";
    }

    void NetworkPlayerName_OnValueChanged(NetworkString previousValue , NetworkString newValue)
    {
        playerName.text = newValue;
    }
}

public struct NetworkString : INetworkSerializeByMemcpy
{
    private ForceNetworkSerializeByMemcpy<FixedString32Bytes> _info;
    public void NetworkSerialize<T>(BufferSerializer<T> serializer)
        where T : IReaderWriter
    {
        serializer.SerializeValue(ref _info);
    }

    public override string ToString()
    {
        return _info.Value.ToString();
    }

    public static implicit operator string(NetworkString s) => s.ToString();
    public static implicit operator NetworkString(string s) => new NetworkString() { _info = new FixedString32Bytes(s) };
}