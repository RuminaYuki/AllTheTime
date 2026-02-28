using UnityEngine;

public class EnemyIdleState : State<EnemyController>
{
    private EnemyIdleStatsGroup stats;
    public EnemyIdleState(EnemyController stateMachine,EnemyIdleStatsGroup stats) : base(stateMachine) { this.stats = stats; }
    private float nextIdleTime;
    private float nextActiveSurveyTime;
    private float RandomIdleRange;
    private bool hasActive;
    public override void Enter()
    {
        Debug.Log("Enter Idle");

        nextIdleTime = Time.time + stats.idlecooldown;
        hasActive = false;
        RandomIdleRange = Random.Range(0f, stats.idleRangeFormHome);

        stateMachine.MovementSystem.RemoveForce(ForceSourceType.Move);
        stateMachine.Path.StartPath(stateMachine.HomePoint,RandomIdleRange);
    }

    public override void Update()
    {
        Debug.Log(stateMachine.HomePoint.position);
        stateMachine.LOS.UpdateClosestTarget();
        if (stateMachine.LOS.CanSeePlayer(stats.RangeToChangePursueState))
        {
            stateMachine.LOS.LockOnTarget();
            stateMachine.SwitchState(StateType.Alert);
            return;
        }

        if (Time.time >= nextActiveSurveyTime && hasActive)
        {
            stateMachine.SwitchState(StateType.Survey);
            return;
        }

        if (stateMachine.Path.IsNearDestination() && !hasActive)
        {
            stateMachine.MovementSystem.RemoveForce(ForceSourceType.Move);
            nextActiveSurveyTime = Time.time + stats.coolDownToChangeSurveyState;
            hasActive = true;
        }

        if (Time.time >= nextIdleTime && !hasActive)
        {
            stateMachine.SpriteFlipper.FlipByVelocity(stateMachine.MovementSystem.Rb.velocity);
            stateMachine.Path.MoveAlongPath();
        }
    }

    public override void Exit()
    {
        Debug.Log("Exit Idle");
        stateMachine.Path.StopPath();
    }
}
