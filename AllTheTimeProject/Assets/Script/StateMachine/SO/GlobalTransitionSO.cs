using UnityEngine;

[CreateAssetMenu(menuName = "AI/GlobalTransition")]
public class GlobalTransitionSO : ScriptableObject
{
    public StateType targetState;
    public TransitionConditionSO condition;
}
