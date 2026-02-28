using UnityEngine;

[CreateAssetMenu(menuName =("Enemy/StateAssets/Alert"))]
public class AssetEnemyAlert : StateAsset<EnemyController>
{
    [SerializeField] private EnemyAlertStatsGroup stats;

    public override State<EnemyController> CreateState(EnemyController stateMachine)
    {
        return new EnemyAlertState(stateMachine, stats);
    }
}

[System.Serializable]
public class EnemyAlertStatsGroup
{
    public float cooldownAlert = 0.5f;
}
