using System.Collections;
using System.Collections.Generic;
using Unity.Networking.Transport.Relay;
using UnityEngine;

[CreateAssetMenu(menuName = "Multiplayer/MatchData", fileName = "MatchData", order = 0)]
public class MatchDataSO : ScriptableObject
{
    public bool isHost;
    public string joinCode;
    public RelayServerData relayServerData;

    public string playerName;
}
