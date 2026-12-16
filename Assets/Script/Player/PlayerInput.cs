
using UnityEngine;


public class PlayerInput : MonoBehaviour
{
    [Header("跳跃指令最大留存时间（s）")]
    [SerializeField] private float jumpBufferTime = 0.1f;
    //[SerializeField] private HoldButton leftButton;
    //[SerializeField] private HoldButton rightButton;
    [SerializeField] private HoldButton jumpButton;
    [SerializeField] private JoyStickBoxMove boxMove;

    private bool prevJumpHeld;
    public float MoveX { get; private set; }
    public float JumpBufferTimer { get; private set; }

    public bool IsHoldingJump { get; private set; }//是否按住了跳跃键
    public bool HasBufferrdJump => JumpBufferTimer > 0f;
    
    

    public void Tick()//tick翻译为一瞬间，理解为帧
    {
        //触屏逻辑
        float keyX = Input.GetAxisRaw("Horizontal");
        //float touchX = (rightButton.IsHeld ? 1f : 0f) - (leftButton.IsHeld ? 1f : 0f);
       

        //MoveX = Mathf.Abs(touchX) > 0.01f ? touchX : keyX;//keyX是键盘输入，touchX是触屏输入，Abs是取绝对值
        MoveX = boxMove.value!=0?boxMove.value: keyX;
        //
        //MoveX = Input.GetAxisRaw("Horizontal");
        /*
        if (Input.GetKeyDown(KeyCode.K))
        {
            JumpBufferTimer = jumpBufferTime;
            
            
            IsHoldingJump = true;
            
        }
        else if (Input.GetKeyUp(KeyCode.K))
        {
            IsHoldingJump = false;
        }
        JumpBufferTimer -= Time.deltaTime;
        */
        //改成长按判定，不在用按下松开判定
        bool jumpHeld = Input.GetKey(KeyCode.K) || jumpButton.IsHeld;

        if(jumpHeld&& !prevJumpHeld)//按住&&前一逻辑帧未按=>按下的时刻
        {
            JumpBufferTimer = jumpBufferTime;
        }
        IsHoldingJump = jumpHeld;
        prevJumpHeld = jumpHeld;


        JumpBufferTimer -= Time.deltaTime;
    }

    public bool TryConsumJump()//若消费jump，缓冲计时器置零
    {
        if (JumpBufferTimer <= 0f) return false;
        JumpBufferTimer = 0f;
        return true;
    }
}
