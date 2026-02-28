using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class TestPlayerController : NetworkBehaviour
{

    [SerializeField] private float cooldownAttack = 0.5f;
    [SerializeField] private float speed = 5f;

    private float nextAttackTime;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movement;

    private NetworkSpriteFlipper spriteFlipper;
    private MovementSystem movementSystem;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteFlipper = GetComponent<NetworkSpriteFlipper>();
        movementSystem = GetComponent<MovementSystem>();
    }
    private void Update()
    {
        if ( !IsOwner) return;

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
        if (!IsOwner) return;
        walk();
    }

    private void walk()
    {
        float moveHorizontal = Input.GetAxisRaw("Horizontal");
        float moveVertical = Input.GetAxisRaw("Vertical");
        movement = new Vector2(moveHorizontal, moveVertical).normalized;
        movementSystem.ApplyForce(ForceSourceType.Move, movement * speed, ForceApplyMode.Constant);
    }
}
