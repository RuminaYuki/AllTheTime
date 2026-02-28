/*using UnityEngine;

public class DubugEnemy : MonoBehaviour
{
    [SerializeField] private EnemyStats stats;
    [SerializeField] private Transform homePoint;
    [SerializeField] private InfluencePoints target;
    private LineOfSight los;

    private void Awake()
    {
        los = new LineOfSight(transform, LayerMask.GetMask("Obstacle"));
    }
    private void Update()
    {
        if (los.CanSeePlayer(stats.chaseRange))
        {
            Debug.DrawRay(transform.position, target.transform.position - transform.position, Color.green);
        }
        else
        {
            Debug.DrawRay(transform.position, target.transform.position - transform.position, Color.red);
        }

        if (los.CanSeeAnyInfluencePoint(stats.chaseRange))
        {
            Debug.DrawRay(transform.position, los.Direction, Color.green);
        }
        else
        {
            Debug.DrawRay(transform.position, los.Direction, Color.red);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stats.chaseRange);
        Gizmos.DrawWireSphere(transform.position, stats.attackRange);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, stats.activeChaseRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(homePoint.position, stats.surveyRange);
    }
}*/
