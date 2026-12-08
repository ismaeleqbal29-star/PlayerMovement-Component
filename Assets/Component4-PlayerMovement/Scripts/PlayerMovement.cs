using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float force = 5f;
    private Vector2 direction;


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
        jump.action.performed -= Jump;
        move.action.performed -= Move; 
        move.action.canceled -= Move;
    }

    private void Jump(InputAction.CallbackContext context)
    {
        rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);
    }

    private void Move(InputAction.CallbackContext context)
    {
        direction = context.ReadValue<Vector2>();
        //Debug.Log($"move{context.ReadValue<Vector2>()}");
    }

    private void FixedUpdate()
    {
        Vector2 linearVelocity = rb.linearVelocity;
        rb.linearVelocity = direction * speed;
        rb.linearVelocity = linearVelocity;
    }
}
