using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/StateAssets/FreezeState")]
public class AssetsEnemyFreezeState : StateAsset<EnemyController>
{
    public override State<EnemyController> CreateState(EnemyController stateMachine)
    {
        return new EnemyFreezeState(stateMachine);
    }
}
