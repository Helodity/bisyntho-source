using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResolutionSettings : MonoBehaviour
{
    [Header("Resolution")]
    [SerializeField] TMP_Text CurResolutionText;
    [SerializeField] Image FullScreenImage;
    [SerializeField] Sprite FSEnabledSprite;
    [SerializeField] Sprite FSDisabledSprite;
    [Header("Refresh Rate")]
    [SerializeField] TMP_Text CurRefreshRateText;

    List<Vector2Int> ResolutionOptions;
    List<int> RefreshRateOptions;

    int TargetResolutionIndex;
    int CurrentResolutionIndex;

    int TargetRefreshRateIndex;
    int CurrentRefreshRateIndex;

    bool WantFullScreen;

    void Awake()
    {
        Resolution[] resolutions = Screen.resolutions;
        ResolutionOptions = new List<Vector2Int>();
        RefreshRateOptions = new List<int>();
        for(int i = 0; i < resolutions.Length; i++) {
            Vector2Int newRes = new Vector2Int(resolutions[i].width, (int)(resolutions[i].width * (9f / 16)));
            ResolutionOptions.Add(newRes);
            RefreshRateOptions.Add(resolutions[i].refreshRate);
        }

        ResolutionOptions = ResolutionOptions.Distinct().ToList();
        ScreenSettings curResolution = GetTargetScreenSettings();
        ResolutionOptions.Sort((a, b) => a.x.CompareTo(b.x));
        CurrentResolutionIndex = ResolutionOptions.FindIndex((Vector2Int v) => { return v == curResolution.Resolution; });
        if(CurrentResolutionIndex == -1) {
            CurrentResolutionIndex = ResolutionOptions.Count - 1;
            ApplyResolution();
        }
        TargetResolutionIndex = CurrentRefreshRateIndex;

        RefreshRateOptions = RefreshRateOptions.Distinct().ToList();
        int curRefreshrate = DataManager.GetTargetFramerate();
        RefreshRateOptions.Sort();
        CurrentRefreshRateIndex = RefreshRateOptions.FindIndex((int i) => { return i == curRefreshrate; });
        if(CurrentRefreshRateIndex == -1) {
            RefreshRateOptions.Add(curRefreshrate);
            RefreshRateOptions.Sort();
            CurrentRefreshRateIndex = RefreshRateOptions.FindIndex((int i) => { return i == curRefreshrate; });
        }
        TargetRefreshRateIndex = CurrentRefreshRateIndex;

        WantFullScreen = Screen.fullScreen;
    }

    private void Update() {
        CurResolutionText.text = GetResolutionString(ResolutionOptions[TargetResolutionIndex]);
        CurRefreshRateText.text = GetRefreshRateString(RefreshRateOptions[TargetRefreshRateIndex]);
        FullScreenImage.sprite = WantFullScreen ? FSEnabledSprite : FSDisabledSprite;
    }

    string GetResolutionString(Vector2Int resolution) {
        return $"{resolution.x} x {resolution.y}";
    }
    string GetRefreshRateString(int rate) {
        return $"{rate}Hz";
    }

    public static ScreenSettings GetTargetScreenSettings() {
        return new ScreenSettings(Screen.width, Screen.height, Screen.fullScreen, Application.targetFrameRate);
    }
    public void CycleResolution(int amt) {
        int newId = TargetResolutionIndex + amt;
        if(newId < 0)
            newId += ResolutionOptions.Count;
        TargetResolutionIndex = newId % ResolutionOptions.Count;
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
    }
    public void CycleRefreshRate(int amt) {
        int newId = TargetRefreshRateIndex + amt;
        if(newId < 0)
            newId += RefreshRateOptions.Count;
        TargetRefreshRateIndex = newId % RefreshRateOptions.Count;
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
    }
    public void ToggleFullScreen() {
        WantFullScreen = !WantFullScreen;
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
    }
    public void UndoChanges() {
        WantFullScreen = Screen.fullScreen;
        TargetRefreshRateIndex = CurrentRefreshRateIndex;
        TargetResolutionIndex = CurrentRefreshRateIndex;
    }
    public void ApplyResolution() {
        CurrentRefreshRateIndex = TargetRefreshRateIndex;
        CurrentResolutionIndex = TargetResolutionIndex;

        Vector2Int res = ResolutionOptions[CurrentResolutionIndex];
        Screen.SetResolution(res.x, res.y, WantFullScreen);
        DataManager.SetTargetFramerate(RefreshRateOptions[CurrentRefreshRateIndex]);
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
    }

}

public struct ScreenSettings {
    public Vector2Int Resolution { get; private set; }
    public bool Fullscreen { get; private set; }
    public int RefreshRate { get; private set; }
    public ScreenSettings(int w, int h, bool fs, int refreshRate) {
        Resolution = new Vector2Int(w, h);
        Fullscreen = fs;
        RefreshRate = refreshRate;
    }
}
