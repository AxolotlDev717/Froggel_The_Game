using System.Collections;
using UnityEngine;

public class WallController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Rigidbody2D rb2d;
    [SerializeField] private JumpController jumpController;
    [SerializeField] private LayerMask JumpLayer;
    [SerializeField] private Transform wallDetector;
    [SerializeField] private AnimationCurve slidingCurve;

    [Header("Atributos")]
    [SerializeField] private Vector3 wallDetectorDimensions;
    [SerializeField] private float slidingSpeed;
    [SerializeField] private float slidingTime;
    [SerializeField] private float actualSlidingSpeed;

    [Header("Atributos de Salto")]
    [SerializeField] private float jumpForceWallX;
    [SerializeField] private float jumpForceWallY;
    [SerializeField] private float jumpWallTime;
    public bool IsJumpingOfWall { get; private set; }

    private float xInput;
    public bool InWall { get; private set; }
    private bool inFloor;
    private bool isJumping;
    public bool isSliding { get; private set; }
    private float slidingTimer;

    private void Awake()
    {
        if (rb2d == null)
        {
            rb2d = GetComponent<Rigidbody2D>();
        }
    }

    private void Update()
    {
        xInput = Input.GetAxisRaw("Horizontal");
        isSliding = false;

        if (Input.GetButtonDown("Jump"))
        {
            isJumping = true;
        }
        if (!jumpController.InFloor && InWall && xInput != 0 )   
        {
            isSliding = true;
        }
    }
    private void FixedUpdate()
    {
        inFloor = jumpController.InFloor;
        
        InWall = Physics2D.OverlapBox(wallDetector.position, wallDetectorDimensions, 0f, JumpLayer);

        if (isSliding && !inFloor)
        {

            slidingTimer += Time.fixedDeltaTime;

            float normalizedTime = Mathf.Clamp01(slidingTimer/slidingTime);

            float curveValue = slidingCurve.Evaluate(normalizedTime);

            actualSlidingSpeed = Mathf.Lerp(0.5f , slidingSpeed, curveValue);

            rb2d.linearVelocity = new Vector2(rb2d.linearVelocityX, Mathf.Clamp(rb2d.linearVelocityY, -actualSlidingSpeed, float.MaxValue));
        
        }else
        {
            slidingTimer = 0f;
        }

        if (isJumping && InWall && isSliding)
        {
            OnWallJumping();
            isJumping = false;
        }
        isJumping = false;
    }

    private void OnWallJumping()
    {
        InWall = false;
        rb2d.linearVelocity = new Vector2(jumpForceWallX * -xInput, jumpForceWallY);
        StartCoroutine(ChangeJumpForce());
    }

    IEnumerator ChangeJumpForce()
    {
        IsJumpingOfWall = true;
        yield return new WaitForSeconds(jumpWallTime);
        IsJumpingOfWall = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.purple;
        Gizmos.DrawWireCube(wallDetector.position, wallDetectorDimensions);
    }
}
