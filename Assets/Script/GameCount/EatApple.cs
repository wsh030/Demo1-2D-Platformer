

using UnityEngine;

public class EatApple : MonoBehaviour
{
    private int scoreValue = 1;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //print("cf");
        if (collision.CompareTag("Player"))
        {//print("cf2");
            //计分加一，随后消失
            //如何实现计分＋1呢？
            if (CountManager.Instance != null)
            {
                CountManager.Instance.AddScore(scoreValue);
            }
            if (GameAudio.Instance != null)
            {
                GameAudio.Instance.PlayApple();
            }

            Destroy(this.gameObject);
        }
    }
}
