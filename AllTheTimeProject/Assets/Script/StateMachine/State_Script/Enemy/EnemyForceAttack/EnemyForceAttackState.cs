using UnityEngine;

public class EnemyForceAttackState : State<EnemyController>
{
    private EnemyForceStatsGroup stats;
    public EnemyForceAttackState(EnemyController stateMachine, EnemyForceStatsGroup stats) : base(stateMachine){ this.stats = stats; }
    private float nextAttackTime;
    private float nextATKTimeDuration;
    private bool hasAttacked;

    public override void Enter()
    {
        //Debug.Log("Enter Attack State");
        stateMachine.AnimController.PlayCharge();

        nextAttackTime = Time.time + stats.attackCooldown;
        nextATKTimeDuration = Time.time + stats.attackDuration;

        stateMachine.MovementSystem.RemoveForce(ForceSourceType.Move);

        hasAttacked = false;
    }
    public override void Update()
    {
        if (!hasAttacked && Time.time >= nextAttackTime && Time.time < nextATKTimeDuration)
        {
            stateMachine.AnimController.PlayAttack();
            stateMachine.SpriteFlipper.FlipByTarget(stateMachine.LOS.CurrentTarget.transform);

            Vector2 direction = ((Vector2)stateMachine.LOS.CurrentTarget.transform.position - (Vector2)stateMachine.transform.position).normalized;
            stateMachine.MovementSystem.ApplyForce(ForceSourceType.Skill,direction * stats.attackforce,ForceApplyMode.Decay);

            nextAttackTime = Time.time + stats.attackCooldown;
            hasAttacked = true;
        }

        if (hasAttacked && Time.time >= nextATKTimeDuration)
        {
            stateMachine.SwitchState(StateType.Pursue);
        }
    }

    public override void Exit()
    {
        //Debug.Log("Exit Attack State");
        stateMachine.AnimController.ResetTrigger("Attack");
    }
}
