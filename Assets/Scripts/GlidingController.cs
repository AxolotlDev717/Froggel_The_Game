using UnityEngine;

public class GlidingController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb2d;
    [SerializeField] WallController wallController;
    [SerializeField] JumpController jumpController;
    [SerializeField] GrapplingHook hook;
    [SerializeField] private float glidingSpeed;
    public bool isGliding { get; private set; }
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
        GlidingLogic();
    }

    private void GlidingLogic()
    {
        isGliding = false;
        if (hook.isGrappled || jumpController.InFloor || wallController.InWall) return;

        var glidingInput = Input.GetButton("Jump");
        if (glidingInput && rb2d.linearVelocityY <= 0)
        {
            isGliding = true;
            rb2d.gravityScale = 0;
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocityX, -glidingSpeed);
        }
        else
        {
            rb2d.gravityScale = _initialGravityScale;
        }
    }
}