
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMotor : MonoBehaviour//物理运动执行类
{
    PlayerInput input;
    PlayerJump jump;
    PlayerGroundCheck ground;
    PlayerWallCheck wall;


    [Header("人物移动")]
    [SerializeField] private float moveSpeed = 6f;
    //[SerializeField] private float wallJumpPushSpeed = 7f;


    [Header("重力")]
    [SerializeField] private float riseGravity = 29f;//上升重力
    [SerializeField] private float fallGravity = 52f;//下落重力
    [SerializeField] private float maxFallSpeed = 22f;//下落速度最大值
    [Header("跳跃截断")]
    [SerializeField] private float jumpCutMultiplier = 0.45f;
    [Header("顶点滞空")]//起跳-允许滞空-最高点-执行滞空
    [SerializeField] private float apexSpeed = 1.5f;//rb.vy小于它，说明接近顶点了
    [SerializeField] private float apexHangTime = 0.1f;//滞空持续时间
    [SerializeField, Range(0f, 1f)] private float apexGravityScale = 0.25f;//滞空时重力倍率

    [Header("攀墙下坠")]
    [SerializeField] private float inWallSpeed = 3f;
    [SerializeField] private float maxInWallTime = 1f;//维持不动最大时间

    private Rigidbody2D rb;
    private bool jumpCutDone;
    private float InWallTimer;

    private bool apexAvailable;//是否允许滞空
    private bool apexUsed;//起跳后是否触发使用
    private float apexTimer;
    private JumpKind lastJumpKind;

    //public float VerticalSpeed => rb.velocity.y;//对外暴露y轴速度，权限只读
    bool grounded => ground.isTouchingGround && !jump.IsGroundLocked;
    private void Awake()
    {
        rb = this.GetComponent<Rigidbody2D>();
        //在rb里关引擎重力 scale = 0;
        input = this.GetComponent<PlayerInput>();
        jump = this.GetComponent<PlayerJump>();
        ground = this.GetComponent<PlayerGroundCheck>();
        wall = this.GetComponent<PlayerWallCheck>();
    }

    public void Tick()//物理运动都放这
    {
        

        float vx = input.MoveX * moveSpeed;
        float vy = rb.velocity.y;

        //此处处理人物运动时候的Y轴速度
        if (jump.HasJump)//跳跃时
        {
            vy = jump.Result.UpSpeed;
            jumpCutDone = false;

            //每次跳跃都有滞空
            apexAvailable = true;
            apexUsed = false;
            apexTimer = 0f;

            if (jump.Result.HorizontalSpeed > 0f)
                vx = jump.Result.HorizontalDir * jump.Result.HorizontalSpeed;
        }
        else if (grounded)//地面时
        {
            vy = 0f;
            jumpCutDone = false;
            InWallTimer = 0f;

            //地面不参与滞空相关，落地清除
            apexAvailable = false;
            apexUsed = false;
            apexTimer = 0f;
        }
        else if (wall.IsPressingTowardWall(input.MoveX)&& !jump.IsWallJumpLocked)//墙上时
        {

            vy = 0f;
            InWallTimer += Time.fixedDeltaTime;
            if (InWallTimer > maxInWallTime)
            {
                vy = -inWallSpeed;
            }



            apexAvailable = false;
            apexTimer = 0f;
        }
        else//在空中
        {
            if (jump.IsWallJumpLocked) vx = jump.Result.HorizontalDir * jump.Result.HorizontalSpeed;

            if (!input.IsHoldingJump && vy > 0f && !jumpCutDone)//松开跳跃键，上升途中
            {
                vy=vy*jumpCutMultiplier;//效果：速度明显变缓，因jumpCutDone，上升期间只发生一次
                jumpCutDone = true;
            }

            //是否最高点，快到最高点消费滞空，如何消费：重力衰减
            if (apexAvailable && !apexUsed&&Mathf.Abs(vy) <= apexSpeed)
            {
                apexUsed = true;
                apexTimer = apexHangTime;
            }

            float g = vy > 0f ? riseGravity : fallGravity;
            if (apexTimer > 0f)
            {
                apexTimer -= Time.fixedDeltaTime;
                g = g * apexGravityScale;
            }

            vy -= g * Time.fixedDeltaTime;

            if (vy < -maxFallSpeed) vy = -maxFallSpeed;
        }

        

        //平台速度叠加
        bool onPlatform = grounded && ground.Platform != null && !jump.HasJump;
        if (onPlatform)
        {
            Vector2 pv = ground.Platform.PlatformSpeed;
            vx += pv.x;//为了可以左右移动，速度叠加
            vy = pv.y;//竖直方向只能跳，速度跟随
            //print("检测到平台");
        }
        
        rb.velocity = new Vector2(vx, vy);
    }
}
