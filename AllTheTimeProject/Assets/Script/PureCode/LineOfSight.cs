using UnityEngine;

public class LineOfSight
{
    private Transform origin;
    private InfluencePoints target;
    private LayerMask obstacleLayer;

    private Vector2 direction;
    public Vector2 Direction => direction;

    private InfluencePoints closestTarget;
    private InfluencePoints currentTarget;
    public InfluencePoints CurrentTarget
    {
        get
        {
            if (currentTarget == null)
            {
                UpdateClosestTarget();
                LockOnTarget();
            }
            return currentTarget;
        }
    }
    public InfluencePoints ClosestTarget => closestTarget;

    public LineOfSight(Transform origin, LayerMask obstacleLayer)
    {
        this.origin = origin;
        this.obstacleLayer = obstacleLayer;
    }
    public void SetTarget(InfluencePoints target)
    {
        this.target = target;
    }
    public bool CanSeePlayer(float maxDistance)
    {
        if (target == null) return false;
        Vector2 direction = target.transform.position - origin.position;
        if (direction.magnitude > maxDistance) return false;
        RaycastHit2D hit = Physics2D.Raycast(origin.position, direction, direction.magnitude, obstacleLayer);
        return hit.collider == null;
    }

    public bool CanSeeAnyInfluencePoint(float maxDistance)
    {
        if (target == null) return false;
        foreach (var point in target.influencePoints)
        {
            direction = point - (Vector2)origin.position;

            if (direction.magnitude > maxDistance) continue;
            RaycastHit2D hit = Physics2D.Raycast(origin.position, direction, direction.magnitude, obstacleLayer);
            if (hit.collider == null) return true;
        }
        return false;
    }

    public void UpdateClosestTarget()
    {
        InfluencePoints[] allTargets = UnityEngine.Object.FindObjectsOfType<InfluencePoints>();
        InfluencePoints closest = null;
        float minDist = float.MaxValue;

        foreach (var t in allTargets)
        {
            if (t == null || t.gameObject == null) continue;
            float dist = Vector2.Distance(origin.transform.position, t.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = t;
            }
        }

        if (closest != null)
        {
            closestTarget = closest;
            SetTarget(closestTarget);
        }
    }
    public void LockOnTarget()
    {
        currentTarget = closestTarget;
        if (currentTarget != null)
        {
            SetTarget(currentTarget);
        }
    }
    public float DistanceToTarget(Transform Target)
    {
        return Vector2.Distance(origin.transform.position, Target.position);
    }
}
