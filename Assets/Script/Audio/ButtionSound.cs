
using UnityEngine;
using UnityEngine.Audio;

public class ButtionSound : MonoBehaviour
{
    [SerializeField] private AudioClip buttonClip;
    [SerializeField] private AudioMixerGroup outputGroup;
    private static AudioSource clickSource;

    private static AudioSource GetClickSource()
    {
        if (clickSource != null) return clickSource;

        GameObject go = new GameObject("ButtonClickAudio");
        DontDestroyOnLoad(go);
        clickSource =  go.AddComponent<AudioSource>();

        clickSource.playOnAwake = false;
        clickSource.loop = false;
        clickSource.spatialBlend = 0f;

        return clickSource;

    }
    public void PlayClick()//°ó¶¨°´¼üµã»÷
    {
        AudioSource source = GetClickSource();

        source.outputAudioMixerGroup = outputGroup;

        source.PlayOneShot(buttonClip,0.5f);
    }

}
