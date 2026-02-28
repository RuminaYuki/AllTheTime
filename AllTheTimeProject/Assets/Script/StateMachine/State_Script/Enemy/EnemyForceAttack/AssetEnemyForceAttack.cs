using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/StateAssets/ForceAttack")]
internal class AssetEnemyForceAttackState : StateAsset<EnemyController>
{
    [SerializeField] private EnemyForceStatsGroup stats;
    public override State<EnemyController> CreateState(EnemyController stateMachine)
    {
        return new EnemyForceAttackState(stateMachine,stats);
    }
}
[System.Serializable]
public class EnemyForceStatsGroup
{
    public float attackCooldown;
    public float attackDuration;
    public float attackforce;
}