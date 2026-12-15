# Component 4 - PlayerMovement
## What is it?
This is a component package that contains a script called `Movement`, this script controls the player and makes use of the new Input System to do so.

## How it works?
To make use of the Input System, we need to reference what actions we want to use, in our case, we want to use the `Move` action and the `Jump` action. we then enable these actions in the `OnEnable()` method for when we press the inputs and then make sure to also disable them for when we let go and we do that in the `OnDisable()` method.
```.cs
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
```
In order for the inputs to call these methods, we need them to do something, so within these methods, we read these inputs and multiply them by a value to get another value, in Move, we multiply by `speed` to get `desiredMovement` which is used in the method `FixedUpdate()` to give us actual movement. In fixed update, we subtract the linearVelocity of the rigidbody on the player from the desired movement to give us the `difference`, we then multiply that by acceleration and mass, to get the force we need to give the player in order to move, also making sure that we make the difference.y equal to 0 so that the player gets affected by gravity:

```.cs
 private void FixedUpdate()
    {
        Vector2 difference = desiredMovement - body.linearVelocity;
        difference.y = 0f;
        body.AddForce(difference * acceleration * body.mass);
    }
```

For jump, it's quite similar except we have to multiply Vector2 by jumpPower and mass, making sure that the force we add is in a small burst as opposed to over time like we would for linear movement. 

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


We also have to put it in a `if` statement so that it only happens if the player is on the ground which we can check through a ground check:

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

It just uses a simple `OnCollisionEnter2D` to see when the player hits the ground, when the player is in the air, ground is false and when the player is on the ground, it is true.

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
>[!Note]
here is all of the variables and fields that are needed as well, all of which are mentioned above:

```.cs
[SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private float speed = 5;
    [SerializeField] private float acceleration = 5;
    [SerializeField] private float jumpPower = 5f;
    private Vector2 desiredMovement;
    private bool onGround;
```

## How to use?
Attach the script to the Player and then fill out the necessary fields, like putting the correct input actions in the correct places and putting values for speed, acceleration and jump power and referencing the rigidbody. The only other thing is to tag the floor with a `Ground tag` so that the jump works. ![Movement_in_Inspector](Movement_in_Inspector.png)

## How to Expand?
This script could be expanded by adding features for game feel like coyote time, input buffer and sprinting. Things like this could enhance this script nicely, but it does what it needs to which is move the player in as simple a way as possible.

>[!Note]
See InDepthDoc for more info on the code itself.