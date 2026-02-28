using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode.Components;

[DisallowMultipleComponent]
public class ClientNetworkTransfrom : NetworkTransform
{
    protected override bool OnIsServerAuthoritative()
    {
        return false;
    }
}
