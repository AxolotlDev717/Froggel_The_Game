using UnityEngine;

public class GravityManager : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private JumpController jumpController;
    [SerializeField] private GlidingController glidingController;
    [SerializeField] private GrapplingHook hook;
    [SerializeField] private WallController wallController;
    [SerializeField] private Rigidbody2D rb2d;
    [SerializeField] private float gravityMultiplicator;

    private float _initialGravity;

    private void Awake()
    {
        if (rb2d == null)
            rb2d = GetComponent<Rigidbody2D>();

        _initialGravity = rb2d.gravityScale;
    }
    private void FixedUpdate()
    {
        if (hook.IsGrappled || jumpController.InFloor || wallController.InWall || wallController.IsJumpingOfWall || wallController.isSliding)
        {
            ApplyGravity(GravityMode.Normal);
        }
        else
            if (glidingController.isGliding || playerController.IsClimbing)
            {
                ApplyGravity(GravityMode.Gravedad0);
            }
            else
                if (rb2d.linearVelocityY < 0)
                {
                    ApplyGravity(GravityMode.Falling);
                }else
                {
                    ApplyGravity(GravityMode.Normal);
                }
    }

    public void ApplyGravity(GravityMode mode)
    {
        switch (mode)
        {
            case GravityMode.Normal:
                rb2d.gravityScale = _initialGravity;
                break;
            case GravityMode.Falling:
                rb2d.gravityScale = _initialGravity * gravityMultiplicator;
                break;
            case GravityMode.Gravedad0:
                rb2d.gravityScale = 0f;
                break;
        }
    }
}
