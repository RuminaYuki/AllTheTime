using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UImanager : MonoBehaviour
{
    [SerializeField] private MatchDataSO matchDataSO;
    [SerializeField] private TextMeshProUGUI joincode;

    private string nameInputField;
    public string NameInputField => nameInputField;

    private void Awake()
    {
        joincode.text = matchDataSO.joinCode;
        nameInputField = matchDataSO.playerName;
    }
}
