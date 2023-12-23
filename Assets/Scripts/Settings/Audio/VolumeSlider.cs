public class VolumeSlider : SettingsSlider {

    public VolumeTypes Type;

    protected override float GetStartingValue() {
        return AudioData.GetVolume(Type);
    }

    protected override void UpdateSave() {
        AudioData.SetVolume(Type, Value);
    }
}
