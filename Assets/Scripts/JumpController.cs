using System;
using UnityEngine;

public class JumpController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Rigidbody2D rb2d;
    [SerializeField] private Transform floorDetector;
    [SerializeField] private LayerMask JumpLayer;
    [SerializeField] private PlayerStateManager state;


    [Header("Atributos")]
    [SerializeField] private float jumpForce;
    [SerializeField] private Vector2 boxDimensions;
    [SerializeField] private float coyoteTime;
    [SerializeField] private float coyoteTimeCounter;

    [Header("Salto Regulable")]

    [Range(0, 1)]
    [SerializeField] private float jumpMultiplier;
    [SerializeField] private float jumpBufferTime;
    private float JumpBufferCounter;
    private bool isWaitingForLanding;

    [Header("Doble Salto")]
    [SerializeField] private bool IsDoubleJumpActive;
    [SerializeField] private int extraJumps;
    public int RemainingExtraJump { get; private set; }

    private bool isJumping;
    public bool InFloor { get; private set; }

    public static event Action<bool> OnGroundOrWallContact;

    private void OnEnable()
    {
        GrapplingHook.OnGrappleReleased += CheckGroundAfterRelease;
    }

    private void OnDisable()
    {
        GrapplingHook.OnGrappleReleased -= CheckGroundAfterRelease;
    }
    private void CheckGroundAfterRelease(bool value)
    {
        isWaitingForLanding = value;
    }
    
    private void Awake()
    {
        if (rb2d == null)
        {
            rb2d = GetComponent<Rigidbody2D>();
        }
    }

    private void Update()
    {
        InFloor = Physics2D.OverlapBox(floorDetector.position, boxDimensions, 0f, JumpLayer);
        if (InFloor)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (InFloor || state.InWall)
        {
            if (IsDoubleJumpActive)
            RemainingExtraJump = extraJumps;
            else RemainingExtraJump = 0;
        }
        if (Input.GetButtonDown("Jump") && !state.IsClimbing)
        {
            JumpBufferCounter = jumpBufferTime;
        }
        JumpButtonUp();
    }
    private void FixedUpdate()
    {
        PlayerJump();
        
        JumpBufferCounter = Mathf.Max(0f, JumpBufferCounter - Time.fixedDeltaTime);
    }

    private void PlayerJump()
    {
        if (state.IsSliding)
            return;


        CheckLanding();

        DoubleJumpLogic();
    }

    private void CheckLanding()
    {
        if ((InFloor || state.InWall) && (isWaitingForLanding))
        {
            isWaitingForLanding = false;
            OnGroundOrWallContact?.Invoke(InFloor);
        }
    }

    private void DoubleJumpLogic()
    {
        if (JumpBufferCounter <= 0 ) return;

        if (coyoteTimeCounter > 0)
        {
            JumpLogic();
            return;
        }

        if (JumpBufferCounter > 0 && RemainingExtraJump > 0)
        {
            JumpLogic();
            RemainingExtraJump --;
        }
    }

    private void JumpLogic()
    {
        rb2d.linearVelocity = new Vector2(rb2d.linearVelocityX, jumpForce);

        JumpBufferCounter = 0;

        isJumping = true;
    }

    private void JumpButtonUp()
    {
        if (rb2d.linearVelocityY <= 0)
        {
            isJumping = false;
            return;
        }
        if (isJumping && Input.GetButtonUp("Jump"))
        {
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocityX, rb2d.linearVelocityY * jumpMultiplier);
            isJumping = false;
            coyoteTimeCounter = 0;
        }


    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(floorDetector.position, boxDimensions);
    }
}
