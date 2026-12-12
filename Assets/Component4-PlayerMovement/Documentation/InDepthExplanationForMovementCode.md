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
[Note] The `+=` means that whatever is on the left of this sign gets added to method on the left, for example `move.action.performed` gets added to method `Move` and the sign `-=` means the opposite that whatever is on the left of it gets removed from the method, for example `jump.action.performed` gets removed from the method `Jump`.

Next we create a reference for `Vector2` as it will help us make the movement that goes in the above mentioned methods, this reference is as shown:

```.cs
    private Vector2 desiredMovement;
```
Then inside the method `FixedUpdate()` we create the movement. We take the rigidbody of the player and add a force to it and that force is comprised of the `difference` in force, the `acceleration` and the `mass` of the player. The `difference` is the `linearVelocity` subtracted from the desired movement.

```.cs
 private void FixedUpdate()
    {
        Vector2 difference = desiredMovement - body.linearVelocity;
        difference.y = 0f;
        body.AddForce(difference * acceleration * body.mass);
    }
```

The final thing to do is to make sure that the y value is still affected by gravity and not by the movement velocity and we can do that by just saying:
```.cs
 difference.y = 0;
```
Inside of the `Move()` method, we read the input from the player using the input system and multiply it by the value of speed which in our case is 5, this gives us our `desiredMovement` as shown:
```.cs
 private void Move(InputAction.CallbackContext context)
    {
        desiredMovement = context.ReadValue<Vector2>() * speed;
        //Debug.Log($"move{context.ReadValue<Vector2>()}");
    }
```
Then for jumping, it is a little bit more complicated, first we need a `bool` called `onGround`, this will help us do a ground check later so that we can only jump when we are touching the ground so we can't infinitly jump into the sky. Then in the `Jump()` method we do body.AddForce which is comprised of `Vector2.up` multiplied by `jumpPower`, mulitplied by the `mass` of the player and make sure that the force added is in a small burst as opposed to over time. We make sure we do this line inside an `if` statment so that we can make it so that if the player is on the ground, call this line as shown:

```.cs
 private void Jump(InputAction.CallbackContext context)
    {
        if (onGround)
        {
            body.AddForce(Vector2.up * jumpPower * body.mass, ForceMode2D.Impulse);
            onGround = false;
        } 
    }
```

As shown, underneath adding force to the jump, we set onGround to be false so we can't keep jumping even though we are in the air.

Last thing to do is make it so that when the player hits the ground, onGround is set to true so we can jump again and that is done with a simple `OnCollisionEnter2D` as shown:

```.cs
 private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("collide");
        if (collision.collider.CompareTag("Ground"))
        {
            Debug.Log("ground");
            onGround = true;
        }
    }
```

Finally, to aid another script, we add a `SetJump()` method and a `SetSpeed()` which allows us to change the speed and jump height of the player which is activated through a Unity Event from a different script, but it isn't needed for basic movement:
```.cs
 public void SetSpeed(float speed)
    {
        this.speed = speed;
    }

    public void SetJump(float jumpPower)
    {
        this.jumpPower = jumpPower;
    }
```