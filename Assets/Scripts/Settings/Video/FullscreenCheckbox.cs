using UnityEngine;

public class FullscreenCheckbox : SettingsCheckbox
{
    protected override bool GetStartEnabled() {
        return PlayerPrefsWrapper.GetBool("game_fullscreen", Screen.fullScreen);
    }

    protected override void UpdatePlayerPrefs() {
        PlayerPrefsWrapper.SetBool("game_fullscreen", CheckboxEnabled);
        Screen.fullScreen = CheckboxEnabled;
    }
}
