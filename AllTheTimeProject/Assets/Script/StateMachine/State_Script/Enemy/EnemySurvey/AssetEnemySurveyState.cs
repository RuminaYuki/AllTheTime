using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/StateAssets/Survey")]
internal class AssetEnemySurveyState : StateAsset<EnemyController>
{
    [SerializeField] private EnemySurveyStatsGroup stats;
    public override State<EnemyController> CreateState(EnemyController stateMachine)
    {
        return new EnemySurveyState(stateMachine,stats);
    }
}
[System.Serializable]
public class EnemySurveyStatsGroup
{
    public float surveyRange;
    public float surveyCooldown;
    public float RangeToChangePursueState;
}
