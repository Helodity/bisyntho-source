using TMPro;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] MenuTab SettingsOverlay;
    [SerializeField] MenuTab BaseOverlay;
    [SerializeField] MenuTab CustomGameOverlay;
    [SerializeField] MenuTab CosmeticsOverlay;
    [SerializeField] TMP_Text ToolTip;
    [SerializeField] MenuController Menu;

    [SerializeField] float MinLensScale;
    [SerializeField] float MaxLensScale;
    [SerializeField] float LensScaleEffectDuration;
    [SerializeField] AnimationCurve LensScaleCurve;

    private void Start() {
        Time.timeScale = 1;
        FadeManager.Instance.StartFadeIn(0.1f);
        Menu.RegisterTab(SettingsOverlay);
        Menu.RegisterTab(BaseOverlay);
        Menu.RegisterTab(CustomGameOverlay);
        Menu.RegisterTab(CosmeticsOverlay);
        SetMenuState((int)MainMenuState.Main);
        Menu.SelectTab(BaseOverlay);
    }
    public void OnPlayButtonPress(GameModifierSO gameSettings) {
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
        GameManager.Instance.SetGameSettings(gameSettings);
        FadeManager.Instance.FadeToScene("Gameplay");
    }

    private void Update() {
        LensDistortion d;
        PostProcessManager.Instance.Volume.profile.TryGetSettings(out d);
        if(d != null)
            d.scale.value = Mathf.LerpUnclamped(MinLensScale, MaxLensScale, LensScaleCurve.Evaluate(Time.timeSinceLevelLoad / LensScaleEffectDuration));
    }

    public void OnQuitButtonPress() {
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
        Application.Quit();
    }

    public void PressMenuStateButton(int state) {
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
        SetMenuState(state);
    }

    public void SetTooltipText(string text) {
        ToolTip.text = text;
    }

    void SetMenuState(int state) {
        MainMenuState newState = (MainMenuState)state;
        switch (newState) {
            case MainMenuState.Main:
                BaseOverlay.SetActive(true);
                SettingsOverlay.SetActive(false);
                CustomGameOverlay.SetActive(false);
                CosmeticsOverlay.SetActive(false);
                ToolTip.gameObject.SetActive(true);
                Menu.SelectTab(BaseOverlay);
                break;
            case MainMenuState.Settings:
                BaseOverlay.SetActive(false);
                SettingsOverlay.SetActive(true);
                CustomGameOverlay.SetActive(false);
                CosmeticsOverlay.SetActive(false);
                ToolTip.gameObject.SetActive(false);
                Menu.SelectTab(SettingsOverlay);
                break;
            case MainMenuState.Custom:
                BaseOverlay.SetActive(false);
                SettingsOverlay.SetActive(false);
                CustomGameOverlay.SetActive(true);
                CosmeticsOverlay.SetActive(false);
                ToolTip.gameObject.SetActive(true);
                Menu.SelectTab(CustomGameOverlay);
                break;
            case MainMenuState.Cosmetics:
                BaseOverlay.SetActive(false);
                SettingsOverlay.SetActive(false);
                CustomGameOverlay.SetActive(false);
                CosmeticsOverlay.SetActive(true);
                ToolTip.gameObject.SetActive(false);
                Menu.SelectTab(CosmeticsOverlay);
                break;
        }
    }
}