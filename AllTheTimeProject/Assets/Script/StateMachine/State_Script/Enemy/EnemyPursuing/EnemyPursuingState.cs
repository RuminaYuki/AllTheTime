using UnityEngine;

public class EnemyPursuingState : State<EnemyController>
{
    private EnemyPursuingStatsGroup stats;
    public EnemyPursuingState(EnemyController stateMachine, EnemyPursuingStatsGroup stats) : base(stateMachine){ this.stats = stats; }
    

    public override void Enter()
    {
        //Debug.Log("Enter Pursuing state");
        stateMachine.Path.StartPath(stateMachine.LOS.CurrentTarget.transform, stats.randomPathRange);
    }

    public override void Update()
    {
        stateMachine.SpriteFlipper.FlipByTarget(stateMachine.LOS.CurrentTarget.transform);
        stateMachine.Path.MoveAlongPath();

        if (stateMachine.LOS.DistanceToTarget(stateMachine.LOS.CurrentTarget.transform) <= stats.RangeToChangeAttackState)
        {
            stateMachine.SwitchState(StateType.Attack);
            return;
        }

        if (!stateMachine.LOS.CanSeeAnyInfluencePoint(stats.chaseRange))
        {
            stateMachine.SwitchState(StateType.Idle);
            return;
        }
    }

    public override void Exit()
    {
        //Debug.Log("Exit Pursuing state");

        stateMachine.Path.StopPath();
    }
}

