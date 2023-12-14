using UnityEngine;

public class PostProcessSettingsCheckbox : SettingsCheckbox
{
    [SerializeField] PostProcessEffect Effect;
    protected override bool GetStartEnabled() {
        return PlayerPrefsWrapper.GetBool(PlayerPrefsGetter.GetPostProcessString(Effect), true);
    }

    protected override void UpdatePlayerPrefs() {
        PlayerPrefsWrapper.SetBool(PlayerPrefsGetter.GetPostProcessString(Effect), CheckboxEnabled);
        PostProcessManager.Instance.UpdateEffects();
    }
}
