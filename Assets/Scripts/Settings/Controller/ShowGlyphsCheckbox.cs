public class ShowGlyphsCheckbox : SettingsCheckbox
{
    protected override bool GetStartEnabled() {
        return ControllerData.GetGlyphsEnabled();
    }

    protected override void UpdateSave() {
        ControllerData.SetGlyphsEnabled(CheckboxEnabled);
    }
}
