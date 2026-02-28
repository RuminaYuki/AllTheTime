using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/StateAssets/Pursuing")]
internal class AssetEnemyPursuingState : StateAsset<EnemyController>
{
    [SerializeField] private EnemyPursuingStatsGroup stats;
    public override State<EnemyController> CreateState(EnemyController stateMachine)
    {
        return new EnemyPursuingState(stateMachine,stats);
    }
}
[System.Serializable]
public class EnemyPursuingStatsGroup
{
    public float randomPathRange;
    public float chaseRange;
    public float RangeToChangeAttackState;
}
