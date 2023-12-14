using UnityEngine;
public class VolumeSlider : SettingsSlider {

    public VolumeTypes Type;

    protected override float GetStartingValue() {
        return AudioData.GetVolume(Type);
    }

    protected override void UpdatePlayerPrefs() {
        AudioData.SetVolume(Type, Value);
    }
}
