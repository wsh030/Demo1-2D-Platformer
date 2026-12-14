
using UnityEngine;

public enum JumpKind { Ground, Air, Wall }
public struct JumpResult
{
    public JumpKind Kind;
    public float UpSpeed;//向上速度
    public int HorizontalDir;//-1，1，0
    public float HorizontalSpeed;//跳墙横向速度
}
public class PlayerJump : MonoBehaviour
{
    private PlayerInput input;
    private PlayerGroundCheck ground;
    private PlayerWallCheck wall;



    [Header("跳跃速度")]
    [SerializeField] private float groundjumpSpeed = 8.5f;
    [SerializeField] private float airJumpSpeed = 7.2f;//二段跳速度
    [SerializeField] private float wallJumpSpeed = 7.2f;//攀墙跳速度
    [SerializeField] private float wallJumpPushSpeed = 7.2f;//攀墙跳水平速度

    [Header("跳跃容错")]
    [SerializeField] private float coyoteTime = 0.1f;//土狼时间
    [SerializeField] private float groundJumpLockTime = 0.05f;
    [SerializeField] private float wallJumpLockTime = 0.15f;

    [Header("跳跃次数限制")]
    [SerializeField] private int maxAirJumps = 1;
    [SerializeField] private int maxWallJumps = 1;

    public bool HasJump { get; private set; }
    public JumpResult Result { get; private set; }
    public bool IsGroundLocked => groundLockTimer > 0f;
    public bool IsWallJumpLocked => wallJumpLockTimer > 0f;

    public event System.Action<JumpResult> Jumped;

    private float groundCoyoteTimer;
    private float groundLockTimer;
    private float wallJumpLockTimer;
    private int airJumpsLeft;
    private int wallJumpsLeft;
    

    private void Awake()
    {
        input = GetComponent<PlayerInput>();
        ground = GetComponent<PlayerGroundCheck>();
        wall = GetComponent<PlayerWallCheck>();
        //rb = GetComponent<Rigidbody2D>();
    }

    public void Tick()//是否跳跃
    {
        

        if (groundLockTimer > 0f) groundLockTimer -= Time.fixedDeltaTime;
        if (wallJumpLockTimer > 0f) wallJumpLockTimer -= Time.fixedDeltaTime;
        //土狼时间-可理解为宽松的【人物处于地面】判定
        bool touchingGround = ground.isTouchingGround && !IsGroundLocked;
        if (touchingGround)
        {
            groundCoyoteTimer = coyoteTime;
            airJumpsLeft = maxAirJumps;//落地补满次数
            wallJumpsLeft = maxWallJumps;
        }
        else
        {
            groundCoyoteTimer -= Time.fixedDeltaTime;
        }

        //跳跃条件优先级
        //一段跳：此刻或片刻前触地了
        //攀墙跳：在墙上，且
        //空中跳跃才是二段跳：不是地上跳并且有跳跃次数
        //最后，必须按k才跳
        bool clickedJump=  input.HasBufferrdJump;

        bool canGroundJump = touchingGround || groundCoyoteTimer > 0f;
        bool towardWall = wall.IsPressingTowardWall(input.MoveX);
        bool canAirJump = !canGroundJump&&airJumpsLeft > 0&&!towardWall;
        
        bool canWallJump = !canGroundJump&&towardWall&&wallJumpsLeft>0
            &&!IsWallJumpLocked;//?LastWallSide没用啊，沾了墙后就再也不为0了。

        HasJump =clickedJump&&( canGroundJump || canAirJump || canWallJump);
        if (HasJump)
        {
            if (canGroundJump)
            {
                Result = new JumpResult
                {
                    Kind = JumpKind.Ground,
                    UpSpeed = groundjumpSpeed

                };
                groundCoyoteTimer = 0f;//土狼时间消费完毕
                groundLockTimer = groundJumpLockTime;
            }
            else if (canAirJump)
            {
                Result = new JumpResult
                {
                    Kind = JumpKind.Air,
                    UpSpeed = airJumpSpeed
                };
                airJumpsLeft--;
                //wallJumpsLeft--;
            }
            else if (canWallJump)
            {
                Result = new JumpResult
                {
                    Kind = JumpKind.Wall,
                    UpSpeed = wallJumpSpeed,
                    HorizontalDir = -wall.LastWallSide,
                    HorizontalSpeed = wallJumpPushSpeed
                };
                wallJumpLockTimer = wallJumpLockTime;
                airJumpsLeft--;//设计为墙跳后不可二段跳
                wallJumpsLeft--;
            }



            //print(canGroundJump+" "+canAirJump+" "+canWallJump);
            input.TryConsumJump();//jumpBufferTimer缓冲计时器置零

            Jumped?.Invoke(Result);//被订阅才创建，Invoke广播出去
        }
        
    }


    public void JumpAgain()
    {
        airJumpsLeft = maxAirJumps;
    }

}
