using UnityEngine;
using Pathfinding;
using Unity.Netcode;
using System.Collections.Generic;

[RequireComponent(typeof(Seeker), typeof(MovementSystem), typeof(AnimationController))]
public class EnemyController : NetworkBehaviour
{
    [Header("Config")]
    [SerializeField] private EnemyAIStateGraph graph;
    [SerializeField] private EnemyStats stats;

    [Header("References")]
    [SerializeField] private LayerMask obstacleLayer;

    private Transform homePoint;
    private Seeker seeker;
    private LineOfSight los;
    private PathMover path;
    private IAnimationController animController;
    private ISpriteFlipper spriteFlipper;
    private IKnockbackReceiver knockback;
    private MovementSystem movementSystem;

    private StateMachine<EnemyController> fsm;

    // Expose references
    public Transform HomePoint => homePoint;
    public Seeker Seeker => seeker;
    public LineOfSight LOS => los;
    public PathMover Path => path;
    public IAnimationController AnimController => animController;
    public ISpriteFlipper SpriteFlipper => spriteFlipper;
    public MovementSystem MovementSystem => movementSystem;

    public override void OnNetworkSpawn()
    {
        if (!IsServer)
        {
            enabled = false;
            return;
        }

        GameObject home = new GameObject("RuntimeHomePoint");
        home.transform.position = transform.position;
        homePoint = home.transform;
    }
    public override void OnNetworkDespawn()
    {
        if (homePoint != null && homePoint != transform)
        {
            Destroy(homePoint.gameObject);
        }
    }

    private void Awake()
    {
        seeker = GetComponent<Seeker>();
        animController = GetComponent<IAnimationController>();
        spriteFlipper = GetComponent<ISpriteFlipper>();
        knockback = GetComponent<IKnockbackReceiver>();
        movementSystem = GetComponent<MovementSystem>();

        path = new PathMover(seeker, this, stats.moveSpeed, movementSystem);
        los = new LineOfSight(transform, obstacleLayer);
    }

    private void Start()
    {
        los.UpdateClosestTarget();

        fsm = new StateMachine<EnemyController>(
            this,
            graph.stateFactories,
            graph.globalTransitions,
            graph.initialState
        );
    }

    private void FixedUpdate()
    {
        fsm.Update(); // ใช้ FSM ตัวใหม่
        animController.SetIsMoving(movementSystem.Rb.velocity.magnitude > 0.01f);
    }

    // ให้ class อื่นสามารถสั่งเปลี่ยนสถานะได้
    public void SwitchState(StateType newState)
    {
        fsm.SwitchState(newState);
    }
}