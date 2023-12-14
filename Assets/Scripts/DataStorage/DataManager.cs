using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public static class DataManager
{
    #region HighScore
    public static int GetHighScore(GameMode mode) {
        return PlayerPrefs.GetInt(GetHighscoreID(mode));
    }
    public static int GetHighScore() {
        return GetHighScore(GameManager.Instance.CurrentGameSettings.GameMode);
    }
    public static void SetHighscore(GameMode mode, int score) {
        if(score < GetHighScore(mode)) {
            return;
        }
        PlayerPrefs.SetInt(GetHighscoreID(mode), score);
    }

    static string GetHighscoreID(GameMode mode) {
        return $"highscore_{mode}";
    }
    #endregion
}
public static class DisplayData {
    public static Vector2Int GetTargetResolution() {
        return new Vector2Int(
            PlayerPrefs.GetInt("game_res_x", Screen.width),
            PlayerPrefs.GetInt("game_res_y", Screen.height)
        );
    }

    public static int GetTargetRefreshRate() {
        return PlayerPrefs.GetInt("game_refresh_rate", 60);
    }
    public static bool GetFullscreen() {
        return PlayerPrefsWrapper.GetBool("game_fullscreen");
    }
    public static void SetPostProcessEffect(PostProcessEffect effect, bool enabled) {
        PlayerPrefsWrapper.SetBool($"pp_{effect}_enabled", enabled);
    }
    public static bool GetPostProcessEffect(PostProcessEffect effect) {
        return PlayerPrefsWrapper.GetBool($"pp_{effect}_enabled");
    }
}
public enum PostProcessEffect {
    VHS,
    Bloom,
    LensDistortion
}
public enum GameMode {
    Regular,
    Large,
    Chaos,
    Shapes,
    Hardcore,
    Bouncy,
    Heavy,
    Autodrop,
    Classic
}

