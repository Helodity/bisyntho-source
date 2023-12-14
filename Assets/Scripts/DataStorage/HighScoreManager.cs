using UnityEngine;

public static class HighScoreManager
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

