using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] GameObject SettingsOverlay;

    private void Start() {
        FadeManager.Instance.StartFadeIn();
        ToggleSettingsVisibility(false);
    }
    public void OnPlayButtonPress() {
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
        FadeManager.Instance.FadeToScene("Gameplay");
    }
    public void OnQuitButtonPress() {
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
        Application.Quit();
    }
    public void OnToggleSettingsButtonPress(bool enabled) {
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
        ToggleSettingsVisibility(enabled);
    }

    void ToggleSettingsVisibility(bool enabled) {
        SettingsOverlay.SetActive(enabled);
    }
}
