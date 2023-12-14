using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RefreshRateList : SettingsList<int>
{
    protected override string GetFormattedString(int value) {
        if(value == -1)
            return "Uncapped";
        return value + "Hz";
    }

    protected override List<int> GetListOptions() {
        List<int> options = new List<int> {
            Application.targetFrameRate
        };
        for(int i = 0; i < Screen.resolutions.Length; i++) {
            Resolution resolution = Screen.resolutions[i];
            options.Add(resolution.refreshRate);
        }
        options.Sort();
        return options.Distinct().ToList();
    }

    protected override int GetStartingIndex() {
        int startingIndex = Options.FindIndex((int i) => { return i == Application.targetFrameRate; });

        if(startingIndex == -1) {
            startingIndex = 0;
        }
        return startingIndex;
    }

    protected override void UpdatePlayerPrefs() {
        PlayerPrefs.SetInt("game_refresh_rate", Options[CurrentIndex]);
        Application.targetFrameRate = Options[CurrentIndex];
    }
}
