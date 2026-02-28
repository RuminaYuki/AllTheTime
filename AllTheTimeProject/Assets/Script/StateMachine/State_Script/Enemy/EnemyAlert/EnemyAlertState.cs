using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAlertState : State<EnemyController>
{
    private EnemyAlertStatsGroup stats;
    public EnemyAlertState(EnemyController stateMachine, EnemyAlertStatsGroup stats) : base(stateMachine){ this.stats = stats;}
    private float nextCooldown;

    public override void Enter()
    {
        nextCooldown = Time.time + stats.cooldownAlert;
        stateMachine.SpriteFlipper.FlipByTarget(stateMachine.LOS.CurrentTarget.transform);
        stateMachine.transform.Find("AlertEffect")?.gameObject.SetActive(true);
    }

    public override void Update()
    {
        if (Time.time >= nextCooldown)
        {
            stateMachine.SwitchState(StateType.Pursue);
        }
    }

    public override void Exit()
    {
        stateMachine.transform.Find("AlertEffect")?.gameObject.SetActive(false);
    }
}
