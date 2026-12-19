using UnityEngine;

public class PlayerStateManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private PlayerController moveController;
    [SerializeField] private JumpController jumpController;
    [SerializeField] private WallController wallController;
    [SerializeField] private GlidingController glidingController;
    [SerializeField] private GrapplingHook hook;

    public bool IsClimbing => moveController.IsClimbing;

    public bool InFloor => jumpController.InFloor;
    public int RemainingExtraJump => jumpController.RemainingExtraJump;

    public bool InWall => wallController.InWall;
    public bool IsJumpingOfWall => wallController.IsJumpingOfWall;
    public bool IsSliding => wallController.IsSliding;

    public bool IsGliding => glidingController.IsGliding;

    public bool IsGrappled => hook.IsGrappled;


    public bool ShouldUseNormalGravity => IsGrappled || InFloor || InWall || IsJumpingOfWall || IsSliding;
}
