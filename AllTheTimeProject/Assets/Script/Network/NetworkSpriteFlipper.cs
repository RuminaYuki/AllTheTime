using UnityEngine;
using Unity.Netcode;

public class NetworkSpriteFlipper : NetworkBehaviour,ISpriteFlipper
{
   private NetworkVariable<int> flipDirection = new NetworkVariable<int>(
        1,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    private void Start()
    {
        flipDirection.OnValueChanged += OnFlipDirectionChanged;
    }

    public override void OnDestroy()
    {
        flipDirection.OnValueChanged -= OnFlipDirectionChanged;
    }

    private void OnFlipDirectionChanged(int previousValue, int newValue)
    {
        transform.localScale = new Vector3(newValue, 1, 1);
    }

    public void FlipByVelocity(Vector2 velocity)
    {
        if (!IsOwner || velocity.x == 0) return;

        if (Mathf.Abs(velocity.x) > 0.01f)
        {
            int dir = velocity.x > 0 ? 1 : -1;
            flipDirection.Value = dir;
        }
    }

    public void FlipByTarget(Transform target)
    {
        if (!IsOwner) return;

        float dx = target.position.x - transform.position.x;
        int dir = dx >= 0 ? 1 : -1;
        flipDirection.Value = dir;
    }
}
