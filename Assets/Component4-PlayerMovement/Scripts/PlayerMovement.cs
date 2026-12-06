using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference move;

    private void OnEnable()
    {
       move.action.performed += Move; 
       //move.action.cancelled += Move;
    }

    private void OnDisable()
    {
        move.action.performed -= Move; 
       //move.action.cancelled -= Move;
    }

    private void Move(InputAction.CallbackContext context)
    {
        Debug.Log($"move{context.ReadValue<Vector2>()}");
    }
}
