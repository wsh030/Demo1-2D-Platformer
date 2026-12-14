

using UnityEngine;

[RequireComponent(typeof(Collider2D))]//提示Unity:地面检测类需要所属GameObject有碰撞器组件
public class PlayerGroundCheck : MonoBehaviour
{
    [Header("地面检测")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Vector2 boxSize = new Vector2(0.5f, 0.06f);
    [SerializeField] private float footOffset = 0.02f;

    public bool isTouchingGround { get; private set; }
    public PlatformMove Platform { get; private set; }//检测是否有平台，有则拿平台对象


    private Collider2D col;


    private void Awake()
    {
        col = this.GetComponent<Collider2D>();
    }


    public void Tick()
    {
        //检测框
        Vector2 origin = new Vector2(col.bounds.center.x, col.bounds.min.y+footOffset);
        Collider2D hit = Physics2D.OverlapBox(origin, boxSize, 0f, groundLayer);

        isTouchingGround = hit!=null;

        Platform = hit ? hit.GetComponent<PlatformMove>() : null;
        

    }

    //Scene窗口绘制可视框
    private void OnDrawGizmosSelected()
    {
        if (!col) col = GetComponent<Collider2D>();
        if (!col) return;

        Vector2 origin = new Vector2(col.bounds.center.x, col.bounds.min.y + footOffset);
        Gizmos.color = isTouchingGround ? Color.green : Color.red;
        Gizmos.DrawWireCube(new Vector3(origin.x, origin.y, 0f), boxSize);
    }


}
