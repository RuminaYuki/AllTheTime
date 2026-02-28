using System;
using UnityEngine;

public enum StateType
{
    Idle,
    Survey,
    Pursue,
    Attack,
    Freeze,
    Alert
}

public abstract class StateAsset<T> : ScriptableObject
{
    public StateType stateType;
    public abstract State<T> CreateState(T stateMachine);
}

public abstract class State<T>
{
    protected T stateMachine;


    public State(T stateMachine)
    {
        this.stateMachine = stateMachine;
    }

    public abstract void Enter();
    public abstract void Update();
    public abstract void Exit();
}
