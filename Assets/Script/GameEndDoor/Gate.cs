
using UnityEngine;

public class Gate : MonoBehaviour
{
    //private Collider2D col;
    private Animator anim;

    bool opened;
   
    private void Awake()
    {
       // col = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();
        opened = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //print("ddd");
        if (opened) return;
        if (collision.CompareTag("Player"))
        {
            ///print("sss");
            opened = true;
            anim.SetBool("isEnd", true);
        }

    }

    // ★ 在开门动画的最后一帧挂 Animation Event，调用这个方法
    public void OnDoorOpened()
    {
        GameFlow.Instance.Win();                                  // 通知通关
    }
}
