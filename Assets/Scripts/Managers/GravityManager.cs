using UnityEngine;

public class GravityManager : MonoBehaviour
{
    [SerializeField] private PlayerStateManager state;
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
        if (state.ShouldUseNormalGravity)
        {
            ApplyGravity(GravityMode.Normal);
        }
        else
            if (state.IsGliding || state.IsClimbing)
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

    public void TypeOfMoveMent(MovementMode mode)
    {
        switch (mode)
        {
            case MovementMode.Normal:
                break;
            case MovementMode.Grappling:
                break;
            case MovementMode.MomentumMode:
                break;
        }
    }
}
