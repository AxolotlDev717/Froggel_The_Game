using UnityEngine;

public class GlidingController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb2d;
    [SerializeField] private PlayerStateManager state;
    [SerializeField] private float glidingSpeed;
    public bool IsGliding { get; private set; }
    private bool glidingInput;

    private void Awake()
    {
        if (rb2d == null)
        {
            rb2d = GetComponent<Rigidbody2D>();
        }
    }
   
    void Update()
    {
        if (state.RemainingExtraJump <= 0)
        {
            if (Input.GetButtonDown("Jump"))
            {
                glidingInput = true;
            }
            
        }
        if (Input.GetButtonUp("Jump") || state.RemainingExtraJump > 0)
        {
            glidingInput = false;
        }
    }

    private void FixedUpdate()
    {
        if (state.ShouldUseNormalGravity)
        {
            IsGliding = false;
            return;
        }

        if (glidingInput && rb2d.linearVelocityY <= 0)
        {
            IsGliding = true;
            GlidingLogic();
        }else
        {
            IsGliding=false;
        }
    }

    private void GlidingLogic()
    {
        
        rb2d.linearVelocity = new Vector2(rb2d.linearVelocityX, -glidingSpeed);
    }
}