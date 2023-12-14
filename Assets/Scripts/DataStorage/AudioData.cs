using UnityEngine;

public static class AudioData
{
    public static float GetTotalVolume(VolumeTypes type) {
        bool muted = GetMuted(type);

        float volume = muted ? 0 : GetVolume(type);
        if(type != VolumeTypes.Master) {
            volume *= GetVolume(VolumeTypes.Master);
            volume *= GetMuted(VolumeTypes.Master) ? 0 : 1;
        }
        return volume;
    }

    public static float GetVolume(VolumeTypes volumeType) {
        return PlayerPrefs.GetFloat(GetVolumeID(volumeType), 0.5f);
    }
    public static void SetVolume(VolumeTypes volumeType, float value) {
        PlayerPrefs.SetFloat(GetVolumeID(volumeType), value);
    }

    public static bool GetMuted(VolumeTypes volumeType) {
        return PlayerPrefsWrapper.GetBool(GetMutedID(volumeType), false);
    }
    public static void SetMuted(VolumeTypes volumeType, bool value) {
        PlayerPrefsWrapper.SetBool(GetMutedID(volumeType), value);
    }

    static string GetVolumeID(VolumeTypes volumeType) {
        return $"music_{volumeType}_volume";
    }
    static string GetMutedID(VolumeTypes volumeType) {
        return $"music_{volumeType}_muted";
    }
}