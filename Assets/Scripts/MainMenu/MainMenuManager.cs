using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] GameObject SettingsOverlay;
    [SerializeField] GameObject BaseOverlay;
    [SerializeField] MenuController Menu;
    private void Start() {
        FadeManager.Instance.StartFadeIn();
        ToggleSettingsVisibility(false);
        Menu.RegisterTab(SettingsOverlay);
        Menu.RegisterTab(BaseOverlay);
        Menu.SelectTab(BaseOverlay);
    }
    public void OnPlayButtonPress(GameModifierSO gameSettings) {
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
        GameManager.Instance.SetGameSettings(gameSettings);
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

        Menu.SelectTab(enabled ? SettingsOverlay : BaseOverlay);
    }
}
