
using UnityEngine;


public class PlayerInput : MonoBehaviour
{
    [Header("跳跃指令最大留存时间（s）")]
    [SerializeField] private float jumpBufferTime = 0.1f;

    public float MoveX { get; private set; }
    public float JumpBufferTimer { get; private set; }

    public bool IsHoldingJump { get; private set; }//是否按住了跳跃键
    public bool HasBufferrdJump => JumpBufferTimer > 0f;
    
    

    public void Tick()//tick翻译为一瞬间，理解为帧
    {
        MoveX = Input.GetAxisRaw("Horizontal");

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
    }

    public bool TryConsumJump()//若消费jump，缓冲计时器置零
    {
        if (JumpBufferTimer <= 0f) return false;
        JumpBufferTimer = 0f;
        return true;
    }
}
