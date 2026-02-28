using UnityEngine;

[CreateAssetMenu(menuName = "AI/Conditions/NoTarget")]
public class NoTargetConditionSO : TransitionConditionSO
{
    public override bool CheckCondition(object context)
    {
        var enemy = context as EnemyController;
        return enemy != null && enemy.LOS.ClosestTarget == null;
    }
}
