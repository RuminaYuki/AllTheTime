using System.Collections.Generic;
using UnityEngine;

public abstract class AIStateGraph<T> : ScriptableObject
{
    public StateType initialState;
    public List<StateAsset<T>> stateFactories;
    public List<GlobalTransitionSO> globalTransitions;
}
