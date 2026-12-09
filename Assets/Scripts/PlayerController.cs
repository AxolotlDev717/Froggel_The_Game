using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Rigidbody2D rb2d;
    [SerializeField] private WallController wallController;
    



    [Header("Atributos")]
    [SerializeField] private float moveSpeed;

    [Header("Atributos de movimiento Post-gancho")]
    [SerializeField] private float airAcceleration;
    [SerializeField] private float airBrakeAcceleration;
    [SerializeField] private float airDeceleration;
    [SerializeField] private float maxAirSpeed;
    private bool isGrappled;
    private bool isMomentumActive;



    private float horizontalInput;

    private void OnEnable()
    {
        GrapplingHook.OnIsGrappled += ChangeGrappledState;
        GrapplingHook.OnGrappleReleased += InMomentumTime;
        JumpController.OnJustLanding += InFloor;
    }

    private void OnDisable()
    {
        GrapplingHook.OnIsGrappled -= ChangeGrappledState;
        GrapplingHook.OnGrappleReleased -= InMomentumTime;
        JumpController.OnJustLanding -= InFloor;
    }
    private void InFloor(bool value)
    {
        isMomentumActive = !value;
    }
    private void InMomentumTime(bool value)
    {
        isMomentumActive = value;
    }

    private void ChangeGrappledState(bool value)
    {
        isGrappled = value;
    }
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        PlayerInput();
        PlayerFlip();
    }

    private void FixedUpdate()
    {
        PlayerMovement();
    }

    private void PlayerInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
    }

    private void PlayerFlip()
    {
        if (horizontalInput != 0) transform.localScale = new Vector3(horizontalInput, 1, 1);
    }

    private void PlayerMovement()
    {
        if (isGrappled || wallController.isJumpingOfWall) return;
        if (wallController.inWall) isMomentumActive = false;
        if (!isMomentumActive )
        {
            rb2d.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb2d.linearVelocityY);
            return;
        }

        MoveOfGrapplingHook();

    }

    private void MoveOfGrapplingHook()
    {
        float deltaTime = Time.deltaTime;
        float velocityX = rb2d.linearVelocityX;
        
        if (horizontalInput != 0)
        {
            bool opposing = velocityX * horizontalInput < 0;

            float currentAcceleration = opposing ? airBrakeAcceleration : airAcceleration;

            if (opposing || Mathf.Abs(velocityX) < maxAirSpeed)
            {
                velocityX += horizontalInput * currentAcceleration * deltaTime;
                if (!opposing && Mathf.Abs(velocityX) > maxAirSpeed)
                {
                    velocityX = Mathf.Sign(velocityX) * maxAirSpeed;
                }
            }
        }
        else
        {
            velocityX *= Mathf.Exp(-airDeceleration * deltaTime);
        }
        rb2d.linearVelocity = new Vector2(velocityX, rb2d.linearVelocityY);
        //float velocityX = rb2d.linearVelocityX;
        //if (horizontalInput != 0)
        //{
        //    float targetSpeed = moveSpeed * horizontalInput;
        //    bool opposing = velocityX * horizontalInput < 0;
        //    bool alreadyFaster = !opposing && Mathf.Abs(velocityX) >= moveSpeed;


        //    if (opposing)
        //    {
        //        velocityX = Mathf.MoveTowards(velocityX, targetSpeed, brakeAcceleration * Time.fixedDeltaTime);
        //    }
        //    else if (!alreadyFaster)
        //    {
        //        velocityX = Mathf.MoveTowards(velocityX, targetSpeed, acceleration * Time.fixedDeltaTime);
        //    }
        //}
        //rb2d.linearVelocity = new Vector2(velocityX, rb2d.linearVelocityY);
    }
}
