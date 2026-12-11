using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Rigidbody2D rb2d;
    [SerializeField] private WallController wallController;
    [SerializeField] private JumpController jumpController;
    [SerializeField] private GrapplingHook hook;


    [Header("Atributos")]
    [SerializeField] private float moveSpeed;
    private Vector2 input;

    [Header("Atributos de movimiento Post-gancho")]
    [SerializeField] private float airAcceleration;
    [SerializeField] private float airBrakeAcceleration;
    [SerializeField] private float airDeceleration;
    [SerializeField] private float maxAirSpeed;
    
    private bool isMomentumActive;

    [Header("Atributos Escalera")]
    [SerializeField] private float climbSpeed;
    [SerializeField] private BoxCollider2D boxCollider2D;
    public bool IsClimbing { get; private set; }

    private void OnEnable()
    {
        GrapplingHook.OnGrappleReleased += InMomentumTime;
        JumpController.OnJustLanding += InFloor;
    }

    private void OnDisable()
    {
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
    private void Awake()
    {
        if (rb2d == null)
        {
            rb2d = GetComponent<Rigidbody2D>();
        }
    }

    void Update()
    {
        PlayerInput();
        PlayerFlip();
    }

    private void FixedUpdate()
    {
        PlayerMovement();
        Climbing();
    }

    private void PlayerInput()
    {
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");
    }

    private void PlayerFlip()
    {
        if (input.x != 0) transform.localScale = new Vector3(input.x, 1, 1);
    }

    private void PlayerMovement()
    {
        if (hook.IsGrappled || wallController.IsJumpingOfWall) return;
        if (wallController.InWall) isMomentumActive = false;
        if (!isMomentumActive )
        {
            rb2d.linearVelocity = new Vector2(input.x * moveSpeed, rb2d.linearVelocityY);
            return;
        }

        MoveOfGrapplingHook();
    }

    private void Climbing()
    {
        if((input.y != 0 || IsClimbing) && (boxCollider2D.IsTouchingLayers(LayerMask.GetMask("Ladder"))))
        {
            Vector2 climbRate = new Vector2(rb2d.linearVelocityX, input.y * climbSpeed);
            rb2d.linearVelocity = climbRate;
            IsClimbing = true;
        }
        else
        {
            IsClimbing = false;
        }

        if (jumpController.InFloor)
        {
            IsClimbing = false;
        }
    }

    private void MoveOfGrapplingHook()
    {
        float deltaTime = Time.fixedDeltaTime;
        float velocityX = rb2d.linearVelocityX;

        if (input.x != 0)
        {
            bool opposing = velocityX * input.x < 0;

            float currentAcceleration = opposing ? airBrakeAcceleration : airAcceleration;

            if (opposing || Mathf.Abs(velocityX) < maxAirSpeed)
            {
                velocityX += input.x * currentAcceleration * deltaTime;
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

    }
}
