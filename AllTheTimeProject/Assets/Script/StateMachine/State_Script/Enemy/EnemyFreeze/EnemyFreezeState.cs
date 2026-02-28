using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFreezeState : State<EnemyController>
{
    public EnemyFreezeState(EnemyController stateMachine) : base(stateMachine){}

    public override void Enter()
    {
        Debug.Log("Enter EnemyFreezeState");
        stateMachine.MovementSystem.RemoveForce(ForceSourceType.Move);
        stateMachine.Path.StopPath();
        stateMachine.AnimController.PlayAttack();
        stateMachine.AnimController.SetIsMoving(false);
    }
    public override void Update()
    {
        Debug.Log("EnemyFreezeState Update");
        stateMachine.LOS.UpdateClosestTarget();
        if(stateMachine.LOS.ClosestTarget != null)
        {
            stateMachine.SwitchState(StateType.Idle);
        }
    }
    public override void Exit()
    {
        
    }
}
