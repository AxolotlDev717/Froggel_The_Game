using UnityEngine;

public class GlidingController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb2d;
    [SerializeField] WallController wallController;
    [SerializeField] JumpController jumpController;
    [SerializeField] GrapplingHook hook;
    [SerializeField] private float glidingSpeed;
    public bool isGliding { get; private set; }
    private bool glidingInput;
    private float _initialGravityScale;
    private void Awake()
    {
        if (rb2d == null)
        {
            rb2d = GetComponent<Rigidbody2D>();
        }
    }
    private void Start()
    {
        _initialGravityScale = rb2d.gravityScale;
    }
    void Update()
    {
        if (jumpController.RemainingExtraJump <= 0)
        {
            if (Input.GetButtonDown("Jump"))
            {
                glidingInput = true;
            }
            if (Input.GetButtonUp("Jump"))
            {
                glidingInput = false;
            }
        }
    }

    private void FixedUpdate()
    {
        if (hook.IsGrappled || jumpController.InFloor || wallController.InWall || wallController.IsJumpingOfWall)
        {
            isGliding = false;
            rb2d.gravityScale = _initialGravityScale;
            return;
        }
        if (glidingInput && rb2d.linearVelocityY <= 0)
        {
            isGliding = true;
            GlidingLogic();
        }else
        {
            isGliding=false;
        }
    }

    private void GlidingLogic()
    {
        rb2d.gravityScale = 0;
        rb2d.linearVelocity = new Vector2(rb2d.linearVelocityX, -glidingSpeed);
    }
}