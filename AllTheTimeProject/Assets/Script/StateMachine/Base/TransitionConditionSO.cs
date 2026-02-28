using UnityEngine;

public abstract class TransitionConditionSO : ScriptableObject
{
    public abstract bool CheckCondition(object context);
}
