public class ControllerSensitivitySlider : SettingsSlider
{
    protected override float GetStartingValue() {
        return ControllerData.GetSensitivity();
    }

    protected override void UpdatePlayerPrefs() {
        ControllerData.SetSensitivity(Value);
    }
}
