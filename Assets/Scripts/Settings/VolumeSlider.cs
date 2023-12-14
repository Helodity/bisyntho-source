using UnityEngine;
using UnityEngine.UI;
//Todo: use SettingsSlider
public class VolumeSlider : MonoBehaviour {
    [SerializeField] Slider SliderObject;

    [Header("Visuals")]
    [SerializeField] Image MuteImage;
    [SerializeField] Sprite UnmutedSprite;
    [SerializeField] Sprite MutedSprite;

    public AudioVolumeSettings VolumeSettings;

    public void ToggleMute() {
        VolumeSettings.IsMuted = !VolumeSettings.IsMuted;
        MuteImage.sprite = VolumeSettings.IsMuted ? MutedSprite : UnmutedSprite;
        OnChangeSettings();
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
    }

    public void UseSlider() {
        VolumeSettings.Volume = SliderObject.value;
        OnChangeSettings();
    }

    void OnChangeSettings() {
        VolumeSettings.UpdatePlayerPrefs();
    }

    public void Init(VolumeTypes type) {
        AudioVolumeSettings settings = AudioData.GetAudioVolumeSettings(type);
        Init(settings);
    }
    public void Init(AudioVolumeSettings settings) {
        VolumeSettings = settings;
        SliderObject.value = settings.Volume;
        MuteImage.sprite = settings.IsMuted ? MutedSprite : UnmutedSprite;
    }
}
