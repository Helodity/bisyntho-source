using UnityEngine;

public class AudioMuteCheckbox : SettingsCheckbox
{
    [SerializeField] VolumeTypes Type;

    protected override bool GetStartEnabled() {
        return AudioData.GetMuted(Type);
    }

    protected override void UpdateSave() {
        AudioData.SetMuted(Type, CheckboxEnabled);
    }
}
