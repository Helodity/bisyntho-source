public class PixelizationStrengthSlider : SettingsSlider
{
    protected override float GetStartingValue() {
        return SaveManager.GetFloat("post_process_pixel_strength", 1);
    }

    protected override void UpdateSave() {
        SaveManager.SetFloat("post_process_pixel_strength", Value);
    }
}
