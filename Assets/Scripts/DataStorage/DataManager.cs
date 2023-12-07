using System.Collections.Generic;
using UnityEngine;

public static class DataManager
{
    #region HighScore
    static Dictionary<GameModes, int> HighScores;
    public static int GetHighScore(GameModes mode) {
        if(HighScores == null) {
            HighScores = new Dictionary<GameModes, int>();
        }

        if(HighScores.ContainsKey(mode)) {
            return HighScores[mode];
        }
        int loadedScore = PlayerPrefs.GetInt(GetHighscoreID(mode));
        HighScores.Add(mode, loadedScore);
        return loadedScore;
    }

    public static void SetHighscore(GameModes mode, int score) {
        if(score < GetHighScore(mode)) {
            return;
        }

        HighScores[mode] = score;
        PlayerPrefs.SetInt(GetHighscoreID(mode), score);
    }

    static string GetHighscoreID(GameModes mode) {
        return $"highscore_{mode}";
    }
    #endregion

    public static int GetTargetFramerate() {
        return PlayerPrefs.GetInt("framerate", 60);
    }
    public static void SetTargetFramerate(int fps) {
        PlayerPrefs.SetInt("framerate", fps);
        Application.targetFrameRate = fps;
    }

}
public enum GameModes {
    Classic
}

