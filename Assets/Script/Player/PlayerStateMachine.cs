
using Unity.VisualScripting;
using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    PlayerInput input;
    PlayerJump jump;
    PlayerGroundCheck ground;
    PlayerWallCheck wall;
    Rigidbody2D rb;
    public PlayerState Current = PlayerState.Idle;
    //public bool isDoubleJump { get; private set; }
    public event System.Action<PlayerState> StateChanged;

    private void Awake()
    {
        
        input = this.GetComponent<PlayerInput>();
        jump = this.GetComponent<PlayerJump>();
        ground = this.GetComponent<PlayerGroundCheck>();
        wall = this.GetComponent<PlayerWallCheck>();
        rb = this.GetComponent<Rigidbody2D>();
    }

    public void Tick()
    {
        bool grounded = ground.isTouchingGround && !jump.IsGroundLocked;

        if (jump.HasJump)//可以让跳跃动画响应及时
        {
            if (jump.Result.Kind !=JumpKind.Air)
            {
                SetState(PlayerState.Jump);
            }
            
            
            return;
        }
        if (grounded)
        {
            SetState(input.MoveX != 0f ? PlayerState.Run : PlayerState.Idle);
        }
        else
        {
            SetState(rb.velocity.y > 0.1f ? PlayerState.Jump : PlayerState.Fall);

            if (wall.IsPressingTowardWall(input.MoveX)&& !jump.IsWallJumpLocked)
                SetState(PlayerState.Wall);
        }
        
    }
    public void SetState(PlayerState s)
    {
        if (Current == s) return;
        Current = s;
        StateChanged?.Invoke(s);
    }
}
