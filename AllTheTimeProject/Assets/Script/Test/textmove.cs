using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class textmove : MonoBehaviour
{
    private Rigidbody2D rb;
    private MovementSystem movementSystem;
    private Vector2 movement;
    public float speed = 5;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        movementSystem = GetComponent<MovementSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveHorizontal = Input.GetAxisRaw("Horizontal");
        float moveVertical = Input.GetAxisRaw("Vertical");
        movement = new Vector2(moveHorizontal, moveVertical).normalized;
    }
    private void FixedUpdate()
    {
        movementSystem.ApplyForce(ForceSourceType.Move, movement * speed, ForceApplyMode.Constant);
    }
}
