
using System.Collections;

using UnityEngine;

public class JumpAgain : MonoBehaviour
{
    [SerializeField] private float T=2;
    private bool available = true;
    private SpriteRenderer sr;
    private Collider2D col;


    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (!available) return;
        if (collision.CompareTag("Player"))
        {

            //玩家刷新跳跃空中次数s
            PlayerJump jump = collision.GetComponent<PlayerJump>();
            jump.JumpAgain();

            if (GameAudio.Instance != null)
            {
                GameAudio.Instance.PlayCoin();
            }
            //硬币消失，不可交互，一段时间后重现
            StartCoroutine(CooldownAndRespawn());
        }
       
            
    }
    private IEnumerator CooldownAndRespawn()
    {
        available = false;

        //视觉消失，不可交互
        sr.enabled = false;
        col.enabled = false;

        yield return new WaitForSeconds(T);

        //重现
        sr.enabled = true;
        col.enabled = true;
        available = true;
    }
}
