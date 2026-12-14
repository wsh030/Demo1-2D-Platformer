
using UnityEngine;

public class CheckPlayer : MonoBehaviour//检测是否有玩家路过
{
    private Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            //print("碰到旗子");
            

            //触发动画方法
            anim.SetBool("isChecked", true);
            //调用方法：检查点更新
            PlayerLife life = collision.GetComponent<PlayerLife>();
            life.RenewPos(this.transform.position);

        }
    }
}
