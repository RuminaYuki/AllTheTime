using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/Stats", fileName = "EnemyStats")]
public class EnemyStats : ScriptableObject
{
    [Header("movement setting")]
    public float moveSpeed = 2f;
}
