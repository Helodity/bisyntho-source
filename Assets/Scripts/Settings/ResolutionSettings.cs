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

    int TargetResolutionIndex;
    int CurrentResolutionIndex;

    bool WantFullScreen;

    List<Vector2Int> ResolutionOptions;


    void Awake()
    {
        WantFullScreen = DisplayData.GetFullscreen();
        ResolutionOptions = new List<Vector2Int> {
            new Vector2Int(Screen.width, Screen.height)
        };
        for(int i = 0; i < Screen.resolutions.Length; i++) {
            Resolution resolution = Screen.resolutions[i];

            int width = resolution.height * 16 / 9;

            ResolutionOptions.Add(new Vector2Int(width, resolution.height));
        }
        ResolutionOptions.Sort((a,b) => a.x.CompareTo(b.x));
        ResolutionOptions = ResolutionOptions.Distinct().ToList();

        int startingIndex = ResolutionOptions.FindIndex((Vector2Int i) => { return i == DisplayData.GetTargetResolution(); });

        if(startingIndex == -1) {
            startingIndex = 0;
        }
        TargetResolutionIndex = startingIndex;
        CurrentResolutionIndex = startingIndex;
    }

    private void Update() {
        CurResolutionText.text = GetResolutionString(ResolutionOptions[TargetResolutionIndex]);
        FullScreenImage.sprite = WantFullScreen ? FSEnabledSprite : FSDisabledSprite;
    }

    string GetResolutionString(Vector2Int resolution) {
        return $"{resolution.x} x {resolution.y}";
    }

    public void CycleResolution(int amt) {
        int newId = TargetResolutionIndex + amt;
        if(newId < 0)
            newId += ResolutionOptions.Count;
        TargetResolutionIndex = newId % ResolutionOptions.Count;
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
    }

    public void ToggleFullScreen() {
        WantFullScreen = !WantFullScreen;
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
    }

    public void UndoChanges() {
        WantFullScreen = DisplayData.GetFullscreen();
        TargetResolutionIndex = CurrentResolutionIndex;
    }

    public void ApplyResolution() {
        CurrentResolutionIndex = TargetResolutionIndex;
        DisplayData.SetScreenSize(ResolutionOptions[CurrentResolutionIndex], WantFullScreen);
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
    }

}