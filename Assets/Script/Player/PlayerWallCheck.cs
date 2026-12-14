
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PlayerWallCheck : MonoBehaviour//射线检测法实现检测 
{
    [Header("墙体检测")]
    [SerializeField] private float checkDistance = 0.1f;
    public LayerMask WallLayer;
    [SerializeField] private float wallCoyoteTime = 0.1f;


    private Collider2D col;
    

    public bool IsTouchingWall { get; private set; }//正贴着墙
    public int WallSide { get; private set; }  //墙在-1左1右0无边
    public int LastWallSide { get; private set; }//土狼时间//,-1 1 即有效的墙方向判定
    public bool IsWallCoyote => !IsTouchingWall && coyoteTimer > 0f;
    public bool IsWalled => IsTouchingWall || IsWallCoyote;//跳墙判定
    public bool IsPressingTowardWall(float moveX)
    {
        return IsWalled && moveX != 0f && moveX == LastWallSide;
    }

    private float coyoteTimer;

    private void Awake()
    {
        col = this.GetComponent<Collider2D>();
        
    }


    public void Tick()//检测是否碰到墙壁,以及是哪边碰到的
    {


        //单射线-边缘发射点
        Bounds bound = col.bounds;

        bool right = Physics2D.Raycast(new Vector2(bound.max.x, bound.center.y), Vector2.right, checkDistance, WallLayer);
        bool left = Physics2D.Raycast(new Vector2(bound.min.x, bound.center.y), Vector2.left, checkDistance, WallLayer);

        IsTouchingWall = left || right;
        WallSide = right ? 1 : (left ? -1 : 0);

        if (IsTouchingWall)
        {
            //IsTouchingWall = true;

            LastWallSide = WallSide;//最后有效墙体朝向

            coyoteTimer = wallCoyoteTime;
        }
        else
        {
           // IsTouchingWall = false;

            coyoteTimer -= Time.fixedDeltaTime;
        }
    }


    
    /*private void OnDrawGizmosSelected()
    {
        if (!col) col = GetComponent<Collider2D>();
        if (!col) return;

        Vector3 origin = new Vector3(col.bounds.max.x, col.bounds.center.y,0);
        Vector3 end = new Vector3(col.bounds.max.x+checkDistance, col.bounds.center.y, 0);
        Gizmos.color = IsWalled ? Color.green : Color.red;
        Gizmos.DrawLine(origin,end);
        
    }*/
}
