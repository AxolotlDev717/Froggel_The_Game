using System;
using UnityEngine;

public class JumpController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Rigidbody2D rb2d;
    [SerializeField] private Transform floorDetector;
    [SerializeField] private LayerMask JumpLayer;
    private float gravityScale;


    [Header("Atributos")]
    [SerializeField] private float jumpForce;
    [SerializeField] private Vector2 boxDimensions;


    [Header("Salto Regulable")]

    [Range(0, 1)]
    [SerializeField] private float jumpMultiplier;
    [SerializeField] private float gravityMultiplicator;
    [SerializeField] private float jumpBufferTime;
    private float jumpBufferCounter;
    //private bool isGrappled;
    //private bool isWaitingForLanding;

    //Comprobadores
    private bool isJumpButtonReleased = true;
    private bool inFloor;

    //public static event Action<bool> OnJustLanding;

    //private void OnEnable()
    //{
    //    GrapplingHook.OnIsGrappled += ChangeGrappledState;
    //    GrapplingHook.OnGrappleReleased += CheckGroundAfterRelease;
    //}

    //private void OnDisable()
    //{
    //    GrapplingHook.OnIsGrappled -= ChangeGrappledState;
    //    GrapplingHook.OnGrappleReleased -= CheckGroundAfterRelease;
    //}
    //private void CheckGroundAfterRelease(bool value)
    //{
    //    isWaitingForLanding = value;
    //}
    //private void ChangeGrappledState(bool value)
    //{
    //    isGrappled = value;
    //}

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        gravityScale = rb2d.gravityScale;
    }

    private void Update()
    {
        if (Input.GetButtonDown("Jump"))
        {
            jumpBufferCounter = jumpBufferTime;
        }

        if (Input.GetButtonUp("Jump"))
        {
            JumpButtonUp();
        }
    }
    private void FixedUpdate()
    {
        PlayerJump();
    }

    private void PlayerJump()
    {

        jumpBufferCounter -= Time.fixedDeltaTime;
        inFloor = Physics2D.OverlapBox(floorDetector.position, boxDimensions, 0f, JumpLayer);
        
        //if (inFloor && isWaitingForLanding) 
        //{
        //    isWaitingForLanding = false;
        //    OnJustLanding?.Invoke(inFloor);
        //}

        JumpLogic();
        GravityRegulator();
    }

    private void GravityRegulator()
    {
        if (rb2d.linearVelocityY < 0 && isJumpButtonReleased && !inFloor/* && !isGrappled*/)
        {
            rb2d.gravityScale = gravityScale * gravityMultiplicator;
        }
        else
        {
            rb2d.gravityScale = gravityScale;
        }
    }

    private void JumpLogic()
    {
        if (jumpBufferCounter <= 0 || !inFloor) { return; }

        jumpBufferCounter = 0;
        inFloor = false;

        rb2d.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        isJumpButtonReleased = false;

    }

    private void JumpButtonUp()
    {
        if (rb2d.linearVelocityY > 0)
        {
            rb2d.AddForce(Vector2.down * rb2d.linearVelocityY * (1 - jumpMultiplier), ForceMode2D.Impulse);
        }
        isJumpButtonReleased = true;
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(floorDetector.position, boxDimensions);
    }
}
