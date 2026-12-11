using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Rigidbody2D rb2d;
    [SerializeField] private WallController wallController;
    [SerializeField] private JumpController jumpController;


    [Header("Atributos")]
    [SerializeField] private float moveSpeed;
    private Vector2 input;

    [Header("Atributos de movimiento Post-gancho")]
    [SerializeField] private float airAcceleration;
    [SerializeField] private float airBrakeAcceleration;
    [SerializeField] private float airDeceleration;
    [SerializeField] private float maxAirSpeed;
    private bool isGrappled;
    private bool isMomentumActive;

    [Header("Atributos Escalera")]
    [SerializeField] private float climbSpeed;
    [SerializeField] private BoxCollider2D boxCollider2D;
    private float _initialGravityScale;
    public bool IsClimbing { get; private set; }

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
    private void Awake()
    {
        if (rb2d == null)
        {
            rb2d = GetComponent<Rigidbody2D>();
        }
        if (boxCollider2D == null)
        {
            boxCollider2D = GetComponent<BoxCollider2D>();
        }
    }
    private void Start()
    {
        _initialGravityScale = rb2d.gravityScale;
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
        if (isGrappled || wallController.IsJumpingOfWall) return;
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
            rb2d.gravityScale = 0;
            IsClimbing = true;
        }
        else
        {
            rb2d.gravityScale = _initialGravityScale;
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
