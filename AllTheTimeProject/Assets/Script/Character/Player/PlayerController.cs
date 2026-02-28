using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    
    [SerializeField] private float cooldownAttack = 0.5f;

    private float nextAttackTime;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movement;

    private NetworkSpriteFlipper spriteFlipper;

    private IKnockbackReceiver damageHandler;

    //movement
    [SerializeField] private float speed = 5f;
    [SerializeField] private int tickRate = 60;
    [SerializeField] private float maxPositionError = 0.5f;
    private int currentTick;
    private float time;
    private float tickTime;

    private const int BUFFERSIZE = 1024;
    [SerializeField] private MovementData[] clientMovementDatas = new MovementData[BUFFERSIZE];


    private void Awake()
    {
        tickTime = 1f/ tickRate;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        spriteFlipper = GetComponent<NetworkSpriteFlipper>();
        damageHandler = GetComponent<IKnockbackReceiver>();
    }
    private void Update()
    {
        if (!IsClient || !IsOwner) return;

        time += Time.deltaTime;

        spriteFlipper.FlipByVelocity(rb.velocity);
        if (Input.GetMouseButtonDown(0) && Time.time > nextAttackTime)
        {
            nextAttackTime = Time.time + cooldownAttack;
            animator.SetTrigger("isAttack");
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        if (!IsClient || !IsOwner) return;
        while (time > tickTime)
        {
            currentTick++;
            time -= tickTime;

            walk();
        }
    }
    
    private void walk()
    {
        float moveHorizontal = Input.GetAxisRaw("Horizontal");
        float moveVertical = Input.GetAxisRaw("Vertical");
        movement = new Vector2(moveHorizontal, moveVertical).normalized;
        rb.velocity = movement * speed;

        clientMovementDatas[currentTick % BUFFERSIZE] = new MovementData
        {
            tick = currentTick,
            movementDirection = movement,
            position = transform.position
        };

        if (currentTick < 2) return;

        MoveServerRPC(clientMovementDatas[currentTick % BUFFERSIZE], clientMovementDatas[(currentTick - 1) % BUFFERSIZE],
                new ServerRpcParams { Receive = new ServerRpcReceiveParams { SenderClientId = OwnerClientId } });
    }

    [ServerRpc]
    private void MoveServerRPC(MovementData currentMovementData, MovementData lastMovementData, ServerRpcParams parameters)
    {
        Vector2 startPosition = transform.position;

        Vector2 moveVector = lastMovementData.movementDirection.normalized * speed;
        Physics.simulationMode = SimulationMode.Script;
        transform.position = lastMovementData.position;
        rb.velocity = moveVector;
        Physics.Simulate(Time.fixedDeltaTime);
        Vector2 correctPosition = transform.position;
        transform.position = startPosition;
        Physics.simulationMode = SimulationMode.FixedUpdate;

        if (Vector2.Distance(correctPosition, currentMovementData.position) > maxPositionError)
        {
            Debug.Log("Position is off");

            ReconciliateClientRPC(currentMovementData.tick, new ClientRpcParams
            {
                Send = new ClientRpcSendParams
                {
                    TargetClientIds = new List<ulong>() { parameters.Receive.SenderClientId }
                }
            });

        }
    }

    [ClientRpc]
    private void ReconciliateClientRPC(int activationTick, ClientRpcParams parameters)
    {
        Vector2 correctPosition = clientMovementDatas[(activationTick - 1) % BUFFERSIZE].position;

        Physics.simulationMode = SimulationMode.Script;
        while (activationTick <= currentTick)
        {
            Vector2 moveVector = clientMovementDatas[(activationTick - 1) % BUFFERSIZE].movementDirection.normalized * speed;
            transform.position = correctPosition;
            rb.velocity = moveVector;
            Physics.Simulate(Time.fixedDeltaTime);
            correctPosition = transform.position;
            clientMovementDatas[activationTick % BUFFERSIZE].position = correctPosition;
            activationTick++;
        }
        Physics.simulationMode = SimulationMode.FixedUpdate;

        transform.position = correctPosition;
    }


    [System.Serializable]
    public class MovementData:INetworkSerializable
    {
        public int tick;
        public Vector2 movementDirection;
        public Vector2 position;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref tick);
            serializer.SerializeValue(ref movementDirection);
            serializer.SerializeValue(ref position);
        }
    }
}
