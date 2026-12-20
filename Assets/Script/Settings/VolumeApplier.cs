
using UnityEngine;
using UnityEngine.Audio;

public class VolumeApplier : MonoBehaviour//Applier:Ó¦ÓÃÆ÷
{
    [SerializeField] private AudioMixer mixer;

    private void Awake()
    {
        GameSettings.Apply(mixer);
    }
}
