using UnityEngine;

public class FullscreenCheckbox : SettingsCheckbox
{
    protected override bool GetStartEnabled() {
        return SaveManager.GetBool("game_fullscreen", Screen.fullScreen);
    }

    protected override void UpdateSave() {
        SaveManager.SetBool("game_fullscreen", CheckboxEnabled);
        Screen.fullScreen = CheckboxEnabled;
    }
}
