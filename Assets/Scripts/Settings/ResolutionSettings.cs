using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResolutionSettings : MonoBehaviour
{
    [SerializeField] TMP_Text CurResolutionText;
    [SerializeField] Image FullScreenImage;
    [SerializeField] Sprite FSEnabledSprite;
    [SerializeField] Sprite FSDisabledSprite;


    List<Vector2Int> ResolutionOptions;

    int SelectedIndex;
    bool WantFullScreen;
    void Awake()
    {
        Resolution[] resolutions = Screen.resolutions;
        ResolutionOptions = new List<Vector2Int>();
        for(int i = 0; i < resolutions.Length; i++) {
            ResolutionOptions.Add(new Vector2Int(resolutions[i].width, resolutions[i].height));
        }
        ResolutionOptions = ResolutionOptions.Distinct().ToList();
        ScreenSettings curResolution = GetTargetScreenSettings();

        SelectedIndex = ResolutionOptions.FindIndex((Vector2Int v) => { return v == curResolution.Resolution; });
        if(SelectedIndex == -1) {
            ResolutionOptions.Add(curResolution.Resolution);
            ResolutionOptions.Sort((a, b) => a.x.CompareTo(b.x));
            SelectedIndex = ResolutionOptions.FindIndex((Vector2Int v) => { return v == curResolution.Resolution; });
        }
        WantFullScreen = Screen.fullScreen;
        UpdateResolutionText();
        UpdateFullscreenCheckbox();
    }

    private void Update() {
        CurResolutionText.text = GetResolutionString(ResolutionOptions[SelectedIndex]);
        FullScreenImage.sprite = WantFullScreen ? FSEnabledSprite : FSDisabledSprite;
    }

    string GetResolutionString(Vector2Int resolution) {
        return $"{resolution.x} x {resolution.y}";
    }

    void UpdateResolutionText() {
        CurResolutionText.text = GetResolutionString(ResolutionOptions[SelectedIndex]);
    }
    void UpdateFullscreenCheckbox() {
        FullScreenImage.sprite = WantFullScreen ? FSEnabledSprite : FSDisabledSprite;
    }

    public static ScreenSettings GetTargetScreenSettings() {
        return new ScreenSettings(Screen.width, Screen.height, Screen.fullScreen);
    }
    public void CycleResolution(int amt) {
        int newId = SelectedIndex + amt;
        if(newId < 0)
            newId += ResolutionOptions.Count;
        SelectedIndex = newId % ResolutionOptions.Count;
        UpdateResolutionText();
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
    }
    public void ToggleFullScreen() {
        WantFullScreen = !WantFullScreen;
        UpdateFullscreenCheckbox();
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
    }
    public void UndoChanges() {
        WantFullScreen = Screen.fullScreen;

        ScreenSettings curResolution = GetTargetScreenSettings();
        SelectedIndex = ResolutionOptions.FindIndex((Vector2Int v) => { return v == curResolution.Resolution; });
        UpdateResolutionText();
        UpdateFullscreenCheckbox();
    }
    public void ApplyResolution() {
        Vector2Int res = ResolutionOptions[SelectedIndex];
        Screen.SetResolution(res.x, res.y, WantFullScreen);
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
    }

}

public struct ScreenSettings {
    public Vector2Int Resolution { get; private set; }
    public bool Fullscreen { get; private set; }

    public ScreenSettings(int w, int h, bool fs) {
        Resolution = new Vector2Int(w, h);
        Fullscreen = fs;
    }
}
