# In Depth Explanation
This doc contains a slightly more in depth explanation to the code, showcasing my process on how I coded this component.
## Example Scene
Open the scene `ExampleForPlayerMovement` inside of the `Scenes` folder inside of the `Component4 - Playermovement` folder. This scene shows a purple square floating above a floor with walls on either end of the floor and a sun in the sky.

## Scripts
### Movement
This script utilises the new Input System in order to get the player to move and jump. First we need a reference to the input system for move and jump so we use `SerializeFields` so that we get fields inside of the inspector where we can reference the input system:
```.cs
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference jump;
```
we also need to reference the `Rigidbody2D` and create fields for the player `speed`, `acceleration` and `jumpforce` as shown:
```.cs
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private float speed = 5;
    [SerializeField] private float acceleration = 5;
    [SerializeField] private float jumpPower = 5f;
```
Now in order to get the player to move, we use the method `OnEnable()` and inside of that we add in lines that say: `move.action.performed` and `move.action.canceled`, what these two lines do, is that they check if any buttons that come under the move section in the input system are pressed or "performed" and when they are released or "canceled" and we do that for jump as well but don't need to check when we let go as we are just looking for a burst of upward momentum:
```.cs
private void OnEnable()
    {
        move.action.performed += Move;
        move.action.canceled += Move;
        jump.action.performed += Jump;
        move.action.Enable();
        jump.action.Enable();
    }
```
Then we just do the exact same for `OnDisable()` as shown:
```.cs
 private void OnDisable()
    {
        move.action.Disable();
        jump.action.Disable();
        move.action.performed -= Move;
        move.action.canceled -= Move;
        jump.action.performed -= Jump;
    }
```
