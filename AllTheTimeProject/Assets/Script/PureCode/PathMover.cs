using Pathfinding;
using System.Collections;
using UnityEngine;

public class PathMover
{
    private Seeker seeker;
    private MonoBehaviour coroutineHost;
    private MovementSystem movementSystem;

    private Coroutine pathCoroutine;
    private Path path;
    private int currentWaypoint = 0;
    private float moveSpeed;
    private Vector2 randomDir;

    public PathMover(Seeker seeker, MonoBehaviour coroutineHost, float moveSpeed, MovementSystem movementSystem)
    {
        this.seeker = seeker;
        this.coroutineHost = coroutineHost;
        this.moveSpeed = moveSpeed;
        this.movementSystem = movementSystem;
    }
    public void StartPath(Transform target, float radius = 0,bool useCircle = true)
    {
        randomDir = useCircle
            ?Random.insideUnitCircle.normalized 
            :Random.insideUnitCircle;
        pathCoroutine = coroutineHost.StartCoroutine(PathLoop(target, radius));
    }
    public void StopPath()
    {
        if (pathCoroutine != null)
        {
            coroutineHost.StopCoroutine(pathCoroutine);
            movementSystem.RemoveForce(ForceSourceType.Move);
        }
    }
    public void MoveAlongPath()
    {
        if (path == null || currentWaypoint >= path.vectorPath.Count) return;

        Vector2 direction = ((Vector2)path.vectorPath[currentWaypoint] - (Vector2)coroutineHost.transform.position).normalized;
        movementSystem.ApplyForce(ForceSourceType.Move, direction * moveSpeed, ForceApplyMode.Constant);

        if (Vector2.Distance(coroutineHost.transform.position, path.vectorPath[currentWaypoint]) < 0.5f)
        {
            currentWaypoint++;
        }
    }
    private IEnumerator PathLoop(Transform target, float radius)
    {
        while (true)
        {
            if (target == null) yield break;
            if (seeker.IsDone())
            {
                seeker.StartPath((Vector2)coroutineHost.transform.position, (Vector2)target.position + randomDir * radius, OnPathComplete);
            }
            yield return new WaitForSeconds(0.5f);
        }
    }
    private void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWaypoint = 0;
        }
    }
    public bool IsNearDestination(float threshold = 0.1f)
    {
        if (path == null || path.vectorPath.Count == 0) return false;
        return Vector2.Distance(coroutineHost.transform.position, path.vectorPath[^1]) < threshold;
    }
}
