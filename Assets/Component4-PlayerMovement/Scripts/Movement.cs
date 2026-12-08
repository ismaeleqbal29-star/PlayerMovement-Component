using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private float speed = 5;
    [SerializeField] private float acceleration = 5;
    [SerializeField] private float jumpPower = 5f;
    private Vector2 desiredMovement;
    private bool onGround;
    public void SetSpeed(float speed)
    {
        this.speed = speed;
    }

    public void SetJump(float jumpPower)
    {
        this.jumpPower = jumpPower;
    }

    private void OnEnable()
    {
        move.action.performed += Move;
        move.action.canceled += Move;
        jump.action.performed += Jump;
        move.action.Enable();
        jump.action.Enable();
    }

    private void OnDisable()
    {
        move.action.Disable();
        jump.action.Disable();
        move.action.performed -= Move;
        move.action.canceled -= Move;
        jump.action.performed -= Jump;
    }

    private void Move(InputAction.CallbackContext context)
    {
        desiredMovement = context.ReadValue<Vector2>() * speed;
        //Debug.Log($"move{context.ReadValue<Vector2>()}");

    }
    private void Jump(InputAction.CallbackContext context)
    {
        if (onGround)
        {
            body.AddForce(Vector2.up * jumpPower * body.mass, ForceMode2D.Impulse);
            onGround = false;
        } 
    }

    private void FixedUpdate()
    {
        Vector2 difference = desiredMovement - body.linearVelocity;
        difference.y = 0f;
        body.AddForce(difference * acceleration * body.mass);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("collide");
        if (collision.collider.CompareTag("Ground"))
        {
            Debug.Log("ground");
            onGround = true;
        }
    }
}
