using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ResolutionList : SettingsList<Vector2Int>
{
    protected override string GetFormattedString(Vector2Int value) {
        return $"{value.x} x {value.y}";
    }

    protected override List<Vector2Int> GetListOptions() {
        List<Vector2Int> options = new List<Vector2Int> {
            new Vector2Int(Screen.width, Screen.height)
        };
        for(int i = 0; i < Screen.resolutions.Length; i++) {
            Resolution resolution = Screen.resolutions[i];

            int width = resolution.height * 16 / 9;

            options.Add(new Vector2Int(width, resolution.height));
        }
        options.Sort((a, b) => a.x.CompareTo(b.x));
        return options.Distinct().ToList();
    }

    protected override int GetStartingIndex() {
        int startingIndex = Options.FindIndex((Vector2Int i) => { return i == new Vector2Int(Screen.width, Screen.height); });

        if(startingIndex == -1) {
            startingIndex = 0;
        }
        return startingIndex;
    }

    protected override void UpdatePlayerPrefs() {
        PlayerPrefs.SetInt("game_res_x", Options[CurrentIndex].x);
        PlayerPrefs.SetInt("game_res_y", Options[CurrentIndex].y);
        Screen.SetResolution(Options[CurrentIndex].x, Options[CurrentIndex].y, Screen.fullScreen);
    }
}
