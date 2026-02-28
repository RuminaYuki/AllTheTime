using UnityEngine;

public class EnemySurveyState : State<EnemyController>
{
    private EnemySurveyStatsGroup stats;
    public EnemySurveyState(EnemyController stateMachine, EnemySurveyStatsGroup stats) : base(stateMachine){ this.stats = stats; }
    private bool finishedFindPath;
    private float nextSurveyTime;
    public override void Enter()
    {
        Debug.Log("Enter Survey state");
        finishedFindPath = false;
    }

    public override void Update()
    {
        stateMachine.LOS.UpdateClosestTarget();
        if (stateMachine.LOS.CanSeePlayer(stats.RangeToChangePursueState))
        {
            stateMachine.LOS.LockOnTarget();
            stateMachine.SwitchState(StateType.Alert);
            return;
        }
        if (!finishedFindPath && Time.time > nextSurveyTime)
        {
            finishedFindPath = true;
            stateMachine.Path.StartPath(stateMachine.HomePoint, stats.surveyRange,false);
        }
        if (finishedFindPath && stateMachine.Path.IsNearDestination() && stateMachine.MovementSystem.Rb.velocity.x != 0)
        {
            stateMachine.Path.StopPath();
            nextSurveyTime = Time.time + stats.surveyCooldown;
            finishedFindPath = false;
        }
        if (finishedFindPath)
        {
            stateMachine.SpriteFlipper.FlipByVelocity(stateMachine.MovementSystem.Rb.velocity);
            stateMachine.Path.MoveAlongPath();
        }
    }

    public override void Exit()
    {
        //Debug.Log("Exit Survey state");
        stateMachine.Path.StopPath();
    }
}
