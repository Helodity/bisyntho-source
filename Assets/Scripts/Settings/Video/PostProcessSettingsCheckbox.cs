using UnityEngine;

public class PostProcessSettingsCheckbox : SettingsCheckbox
{
    [SerializeField] PostProcessEffect Effect;
    protected override bool GetStartEnabled() {
        return PlayerPrefsWrapper.GetBool(GetPostProcessString(Effect), true);
    }

    protected override void UpdatePlayerPrefs() {
        PlayerPrefsWrapper.SetBool(GetPostProcessString(Effect), CheckboxEnabled);
        PostProcessManager.Instance.UpdateEffects();
    }
    string GetPostProcessString(PostProcessEffect effect) {
        return $"post_process_{effect}";
    }
}
