

using UnityEngine;
using UnityEngine.Audio;

public static class GameSettings
{
    private const string MasterKey = "Demo1_Audio_Master";
    private const string AmbientKey = "Demo1_Audio_Ambient";
    private const string CharacterKey = "Demo1_Audio_Character";

    public static float MasterVolume
    {
        get { return PlayerPrefs.GetFloat(MasterKey, 1f); }
        set { PlayerPrefs.SetFloat(MasterKey, Mathf.Clamp01(value)); }//Clamp(value,0,1) [0,1]
    }
    public static float AmbientVolume
    {
        get { return PlayerPrefs.GetFloat(AmbientKey, 1f); }
        set { PlayerPrefs.SetFloat(AmbientKey, Mathf.Clamp01(value)); }
    }
    public static float CharacterVolume
    {
        get { return PlayerPrefs.GetFloat(CharacterKey, 1f); }
        set { PlayerPrefs.SetFloat(CharacterKey, Mathf.Clamp01(value)); }
    }

    public static void Apply(AudioMixer mixer)
    {
        if (mixer == null) return;
        mixer.SetFloat("MasterVolume", ToDecibel(MasterVolume));
        mixer.SetFloat("AmbientVolume", ToDecibel(AmbientVolume));
        mixer.SetFloat("CharacterVolume", ToDecibel(CharacterVolume));
    }

    public static void Save()
    {
        PlayerPrefs.Save();
    }




    // 把 0-1 的滑块值转换成 dB
    private static float ToDecibel(float linear)
    {
        if (linear <= 0.0001f) return -80f;
        return Mathf.Log10(linear) * 20f;
    }
}
