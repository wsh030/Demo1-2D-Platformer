
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettingsUI : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;

    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider ambientSlider;
    [SerializeField] private Slider characterSlider;

    [SerializeField] private GameObject menuGroup;
    [SerializeField] private GameObject settingsPanel;

    private void Awake()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    private void Start()
    {
        // 先把保存的值填回滑块，不触发事件,注意，如果直接value = GameSettings.MasterVolume,也对，因为此时滑块未绑定事件
        masterSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        ambientSlider.SetValueWithoutNotify(GameSettings.AmbientVolume);
        characterSlider.SetValueWithoutNotify(GameSettings.CharacterVolume);

        // 用代码绑定滑块变化事件
        masterSlider.onValueChanged.AddListener(OnMasterChanged);
        ambientSlider.onValueChanged.AddListener(OnAmbientChanged);
        characterSlider.onValueChanged.AddListener(OnCharacterChanged);

        GameSettings.Apply(mixer);
    }

    public void Open()
    {
        settingsPanel.SetActive(true);
    }

    public void Close()
    {
        settingsPanel.SetActive(false);

        GameSettings.Save();
    }

    private void OnMasterChanged(float value)
    {
        GameSettings.MasterVolume = value;
        GameSettings.Apply(mixer);
    }

    private void OnAmbientChanged(float value)
    {
        GameSettings.AmbientVolume = value;
        GameSettings.Apply(mixer);
    }

    private void OnCharacterChanged(float value)
    {
        GameSettings.CharacterVolume = value;
        GameSettings.Apply(mixer);
    }
}
