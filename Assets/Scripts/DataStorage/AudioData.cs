using System.Collections.Generic;
using UnityEngine;

public static class AudioData
{
    static Dictionary<VolumeTypes, AudioVolumeSettings> VolumeSettings;

    public static AudioVolumeSettings GetAudioVolumeSettings(VolumeTypes type) {
        string id = type.ToString();
        if(VolumeSettings == null) {
            VolumeSettings = new Dictionary<VolumeTypes, AudioVolumeSettings>();
        }

        if(VolumeSettings.ContainsKey(type)) {
            return VolumeSettings[type];
        }
        AudioVolumeSettings newSettings = new AudioVolumeSettings();
        newSettings.Load(type);
        VolumeSettings.Add(type, newSettings);
        return newSettings;
    }

    public static float GetTotalVolume(VolumeTypes type) {
        AudioVolumeSettings settings = GetAudioVolumeSettings(type);
        float volume = settings.Volume;
        if(settings.IsMuted) {
            volume *= 0;
        }
        if(type != VolumeTypes.Master) {
            volume *= GetAudioVolumeSettings(VolumeTypes.Master).Volume;
        }

        return volume;

    }

}
public enum VolumeTypes {
    None,
    Master,
    Music,
    SFX
}

public class AudioVolumeSettings {
    public float Volume;
    public bool IsMuted;
    VolumeTypes SettingsType = VolumeTypes.None;
    string GetVolumeID() {
        return $"music_{SettingsType}_volume";
    }
    string GetMutedID() {
        return $"music_{SettingsType}_muted";
    }

    public void Load(VolumeTypes type) {
        if(type == VolumeTypes.None)
            return;
        SettingsType = type;
        IsMuted = PlayerPrefsWrapper.GetBool(GetMutedID());     
        Volume = PlayerPrefs.GetFloat(GetVolumeID(), 0.5f);
    }

    public void UpdatePlayerPrefs() {
        if(SettingsType == VolumeTypes.None)
            return;
        PlayerPrefs.SetFloat(GetVolumeID(), Volume);
        PlayerPrefsWrapper.SetBool(GetMutedID(), IsMuted);
    }
}