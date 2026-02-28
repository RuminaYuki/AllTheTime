using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

public class SyncMoveMent : NetworkBehaviour
{
    private NetworkVariable<Vector2> syncedPosition = new(
        default,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    private void FixedUpdate()
    {
        if (IsServer)
          syncedPosition.Value = transform.position;
    }

    private void LateUpdate()
    {
        transform.position = Vector2.Lerp(transform.position, syncedPosition.Value, 15 * Time.deltaTime);
    }
}
