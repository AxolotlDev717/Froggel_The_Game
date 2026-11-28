using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Rigidbody2D rb2d;

    

    [Header("Atributos")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float acceleration;

    

    //private bool isGrappled;
    //private bool isMomentumActive;
    


    private float horizontalInput;

    //private void OnEnable()
    //{
    //    GrapplingHook.OnIsGrappled += ChangeGrappledState;
    //    GrapplingHook.OnGrappleReleased += InMomentumTime;
    //    JumpController.OnJustLanding += InFloor;
    //}

    //private void OnDisable()
    //{
    //    GrapplingHook.OnIsGrappled -= ChangeGrappledState;
    //    GrapplingHook.OnGrappleReleased -= InMomentumTime;
    //    JumpController.OnJustLanding -= InFloor;
    //}
    //private void InFloor(bool value)
    //{
    //    isMomentumActive = !value;
    //}
    //private void InMomentumTime(bool value)
    //{
    //    isMomentumActive = value;
    //}

    //private void ChangeGrappledState(bool value)
    //{
    //    isGrappled = value;
    //}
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
        if (horizontalInput != 0) transform.localScale = new Vector2(horizontalInput, 1);
    }

    private void PlayerMovement()
    {
        //if (isGrappled) return;

        //if (isMomentumActive) 
        //{ 
        //    float targetSpeed = moveSpeed * horizontalInput;
        //    float newX = Mathf.MoveTowards(rb2d.linearVelocityX, targetSpeed, acceleration * Time.fixedDeltaTime);
        //    rb2d.linearVelocity = new Vector2(newX, rb2d.linearVelocityY);
        //}

        //if (!isMomentumActive)
        //{
            rb2d.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb2d.linearVelocityY);
        //}   
    }
    
}
