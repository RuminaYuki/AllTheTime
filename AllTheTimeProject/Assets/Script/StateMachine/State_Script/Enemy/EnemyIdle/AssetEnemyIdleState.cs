using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/StateAssets/Idle")]
internal class AssetEnemyIdleState : StateAsset<EnemyController>
{
    [SerializeField] private EnemyIdleStatsGroup stats;
    public override State<EnemyController> CreateState(EnemyController stateMachine)
    {
        return new EnemyIdleState(stateMachine,stats);
    }
}

[System.Serializable]
public class EnemyIdleStatsGroup
{
    public float idlecooldown;
    public float idleRangeFormHome;
    public float coolDownToChangeSurveyState;
    public float RangeToChangePursueState;
}


