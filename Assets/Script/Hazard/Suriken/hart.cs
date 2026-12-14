
using UnityEngine;

public class hart : MonoBehaviour
{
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
