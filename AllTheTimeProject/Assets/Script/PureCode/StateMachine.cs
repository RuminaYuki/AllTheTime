using System.Collections.Generic;

public class StateMachine<T>
{
    private readonly T context;
    private readonly Dictionary<StateType, State<T>> stateInstances;
    private readonly List<GlobalTransitionSO> globalTransitions;

    private State<T> currentState;
    private StateType currentStateType;

    public StateMachine(
        T context,
        List<StateAsset<T>> stateAssets,
        List<GlobalTransitionSO> globalTransitions,
        StateType initialState)
    {
        this.context = context;
        this.globalTransitions = globalTransitions;

        stateInstances = new Dictionary<StateType, State<T>>();
        foreach (var asset in stateAssets)
        {
            stateInstances[asset.stateType] = asset.CreateState(context);
        }

        SwitchState(initialState);
    }

    public void Update()
    {
        foreach (var transition in globalTransitions)
        {
            if (transition.condition != null && transition.condition.CheckCondition(context))
            {
                if (transition.targetState != currentStateType)
                {
                    SwitchState(transition.targetState);
                    return;
                }
            }
        }

        currentState?.Update();
    }

    public void SwitchState(StateType newState)
    {
        if (!stateInstances.TryGetValue(newState, out var newStateInstance))
        {
            UnityEngine.Debug.LogWarning($"State {newState} not found.");
            return;
        }

        currentState?.Exit();
        currentState = newStateInstance;
        currentStateType = newState;
        currentState.Enter();
    }

    public StateType CurrentState => currentStateType;
}
