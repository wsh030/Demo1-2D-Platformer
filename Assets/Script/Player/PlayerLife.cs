
using UnityEngine;


public class PlayerLife : MonoBehaviour
{
    //public event System.Action Died;
    //public event System.Action Revived;
    [SerializeField] private Transform spawnPoint;//初始点
    Vector2 pos;//检查点坐标位置

    private PlayerController controller;
    private PlayerStateMachine state;

    private Rigidbody2D rb;

    private bool dead;
    private void Awake()
    {
        controller = GetComponent<PlayerController>();
        state = GetComponent<PlayerStateMachine>();
        //input = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody2D>();
        pos =spawnPoint.transform.position;
    }

    //死亡方法，动画、不能动
    public void Die()
    {
        
        if (dead) return;
        dead = true;
        //动画
        //Died?.Invoke();
        state.SetState(PlayerState.dead);   // 播死亡动画
        //物理方面：不能动
        controller.enabled = false;     // 停止移动和输入
        rb.velocity = Vector2.zero;
        rb.simulated = false;           // 冻结

        
        

    }

    //在死亡动画最后一帧插入此方法（事件）
    public void BeginRevive()//返回原始点位，可以动了
    {
        //print("调用Revive()");

        transform.position = pos;

       // Revived?.Invoke();

        rb.position = pos;
        rb.velocity = Vector2.zero;
        Physics2D.SyncTransforms();     // Auto Sync 是关的，必须手动同步
        //rb.simulated = true;
        //controller.enabled = true;

        state.SetState(PlayerState.revive);

        //dead = false;

    }
    //复活动画结束帧插入此方法
    public void EndRevive()     // 重生动画最后一帧
    {
        //input.ClearJumpInput();
        rb.simulated = true;
        controller.enabled = true;
        //state.SetAlive();
        dead = false;
    }

    public void RenewPos(Vector2 v)
    {
        pos = v;
    }
}
