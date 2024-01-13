public class ControllerSensitivitySlider : SettingsSlider
{
    protected override float GetStartingValue() {
        return ControllerData.GetSensitivity();
    }

    protected override void UpdateSave() {
        ControllerData.SetSensitivity(Value);
    }
}
