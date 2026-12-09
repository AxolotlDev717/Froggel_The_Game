using System;
using UnityEngine;

public class JumpController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Rigidbody2D rb2d;
    [SerializeField] private Transform floorDetector;
    [SerializeField] private LayerMask JumpLayer;
    [SerializeField] private WallController wallController;
    [SerializeField] private GlidingController glidingController;
    private float gravityScale;


    [Header("Atributos")]
    [SerializeField] private float jumpForce;
    [SerializeField] private Vector2 boxDimensions;


    [Header("Salto Regulable")]

    [Range(0, 1)]
    [SerializeField] private float jumpMultiplier;
    [SerializeField] private float gravityMultiplicator;
    [SerializeField] private float jumpBufferTime;
    public float JumpBufferCounter { get; private set; }
    private bool isGrappled;
    private bool isWaitingForLanding;

    private bool isJumping;
    public bool InFloor { get; private set; }

    public static event Action<bool> OnJustLanding;

    private void OnEnable()
    {
        GrapplingHook.OnIsGrappled += ChangeGrappledState;
        GrapplingHook.OnGrappleReleased += CheckGroundAfterRelease;
    }

    private void OnDisable()
    {
        GrapplingHook.OnIsGrappled -= ChangeGrappledState;
        GrapplingHook.OnGrappleReleased -= CheckGroundAfterRelease;
    }
    private void CheckGroundAfterRelease(bool value)
    {
        isWaitingForLanding = value;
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
    }
    void Start()
    {
        gravityScale = rb2d.gravityScale;
    }

    private void Update()
    {
        if (Input.GetButtonDown("Jump"))
        {
            JumpBufferCounter = jumpBufferTime;
        }

        JumpButtonUp();
    }
    private void FixedUpdate()
    {
        PlayerJump();
    }

    private void PlayerJump()
    {
        if (wallController.isSliding)
        {
            rb2d.gravityScale = gravityScale;
            return; 
        }
        InFloor = Physics2D.OverlapBox(floorDetector.position, boxDimensions, 0f, JumpLayer);

        if (InFloor && isWaitingForLanding)
        {
            isWaitingForLanding = false;
            OnJustLanding?.Invoke(InFloor);
        }

        JumpLogic();
        GravityRegulator();
        
        JumpBufferCounter -= Time.fixedDeltaTime;
    }

    private void JumpLogic()
    {
        if (JumpBufferCounter <= 0 || !InFloor) { return; }

        JumpBufferCounter = 0;
        InFloor = false;

        rb2d.linearVelocity = new Vector2(rb2d.linearVelocityX, jumpForce);

        isJumping = true;

    }

    private void JumpButtonUp()
    {
        if (rb2d.linearVelocityY <= 0) 
        {
            isJumping = false;
            return;
        }

        if (isJumping && !Input.GetButton("Jump"))
        {
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocityX, rb2d.linearVelocityY * jumpMultiplier);
            isJumping = false;
        }
        
    }
    private void GravityRegulator()
    {
        if (wallController.IsJumpingOfWall || glidingController.isGliding)
        {
            rb2d.gravityScale = gravityScale;
            return;
        }
        bool buttonReleased = !Input.GetButton("Jump");

        if (rb2d.linearVelocityY < 0 && buttonReleased && !InFloor && !isGrappled)
        {
            rb2d.gravityScale = gravityScale * gravityMultiplicator;
        }
        else
        {
            rb2d.gravityScale = gravityScale;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(floorDetector.position, boxDimensions);
    }
}
