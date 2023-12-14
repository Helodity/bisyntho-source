using UnityEngine;

public class VolumeSettings : MonoBehaviour
{
    [SerializeField] VolumeSlider MasterVolumeSlider;
    [SerializeField] VolumeSlider MusicVolumeSlider;
    [SerializeField] VolumeSlider SFXVolumeSlider;
    void Start()
    {
        MasterVolumeSlider.Init(VolumeTypes.Master);
        MusicVolumeSlider.Init(VolumeTypes.Music);
        SFXVolumeSlider.Init(VolumeTypes.SFX);
    }
}
