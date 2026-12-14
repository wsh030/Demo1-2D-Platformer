using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trap : MonoBehaviour//陷阱脚本，检测是否有玩家触发陷阱
{
    private Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
        col.enabled = false;
    }

    // 供动画事件调用：开伤害
    public void OpenDamage()
    {
        col.enabled = true;
    }

    // 供动画事件调用：关伤害
    public void CloseDamage()
    {
        col.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            //print("Plyaer死了");
            //调用PlyaerLife脚本的方法Die()
            PlayerLife life = collision.GetComponent<PlayerLife>();
            life.Die();
        }
    }



}
