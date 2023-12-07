using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class RefreshRateSettings : MonoBehaviour
{
    [SerializeField] TMP_Text CurRefreshRateText;

    int TargetRefreshRateIndex;
    int CurrentRefreshRateIndex;

    List<int> RefreshRateOptions;

    private void Awake() {
        RefreshRateOptions = new List<int> {
            DisplayData.GetTargetRefreshRate()
        };
        for(int i = 0; i < Screen.resolutions.Length; i++) {
            Resolution resolution = Screen.resolutions[i];
            RefreshRateOptions.Add(resolution.refreshRate);
        }
        RefreshRateOptions.Sort();
        RefreshRateOptions = RefreshRateOptions.Distinct().ToList();

        int startingIndex = RefreshRateOptions.FindIndex((int i) => { return i == DisplayData.GetTargetRefreshRate(); });

        if(startingIndex == -1) {
            startingIndex = 0;
            Application.targetFrameRate = RefreshRateOptions[0];
        }
        TargetRefreshRateIndex = startingIndex;
        CurrentRefreshRateIndex = startingIndex;
    }
    private void Update() {
        CurRefreshRateText.text = GetRefreshRateString(RefreshRateOptions[TargetRefreshRateIndex]);
    }

    string GetRefreshRateString(int rate) {
        return $"{rate}Hz";
    }
    public void UndoChanges() {
        TargetRefreshRateIndex = CurrentRefreshRateIndex;
    }
    public void ApplyChanges() {
        CurrentRefreshRateIndex = TargetRefreshRateIndex;
        DisplayData.SetRefreshRate(RefreshRateOptions[CurrentRefreshRateIndex]);
    }
    public void CycleRefreshRate(int amt) {
        int newId = TargetRefreshRateIndex + amt;
        if(newId < 0)
            newId += RefreshRateOptions.Count;
        TargetRefreshRateIndex = newId % RefreshRateOptions.Count;
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
    }
}
