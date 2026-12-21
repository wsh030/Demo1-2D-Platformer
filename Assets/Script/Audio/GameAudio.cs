
using UnityEngine;

public class GameAudio : MonoBehaviour
{
    public static GameAudio Instance;

    [SerializeField] private AudioClip appleClip;
    [SerializeField] private AudioClip coinClip;

    private AudioSource source;

    private void Awake()
    {
        Instance = this;
        source = GetComponent<AudioSource>();
        //source.playOnAwake = false;
        //source.loop = false;
    }

    public void PlayApple()
    {
        source.PlayOneShot(appleClip,0.5f);//非独占的播放形式
    }
    public void PlayCoin()
    {
        
        source.PlayOneShot(coinClip,0.2f);
        
    }
}
