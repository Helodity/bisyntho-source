using UnityEngine;

public class AudioMuteCheckbox : SettingsCheckbox
{
    [SerializeField] VolumeTypes Type;

    protected override bool GetStartEnabled() {
        return AudioData.GetMuted(Type);
    }

    protected override void UpdatePlayerPrefs() {
        AudioData.SetMuted(Type, CheckboxEnabled);
    }
}
