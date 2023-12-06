using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour {
    [SerializeField] Slider SliderObject;

    [Header("Visuals")]
    [SerializeField] Image MuteImage;
    [SerializeField] Sprite UnmutedSprite;
    [SerializeField] Sprite MutedSprite;

    public delegate void VolumeChangeDelegate(VolumeSlider obj);
    public static event VolumeChangeDelegate OnVolumeChange;

    public float UnmutedVolume { get; private set; }
    public bool IsMuted { get; private set; }

    public void ToggleMute() {
        IsMuted = !IsMuted;
        MuteImage.sprite = IsMuted ? MutedSprite : UnmutedSprite;
        OnVolumeChange?.Invoke(this);
    }

    public void UseSlider() {
        UnmutedVolume = SliderObject.value;
        OnVolumeChange?.Invoke(this);
    }

    public void Init(float volume, bool muted) {
        UnmutedVolume = volume;
        SliderObject.value = volume;
        IsMuted = muted;
    }

    public float GetTargetVolume() {
        return IsMuted ? 0 : UnmutedVolume;
    }
}
