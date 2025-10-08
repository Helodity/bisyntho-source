using UnityEngine;

public class ScoreUI : StatTracker
{
    public ScoreType scoreType;

    protected override int GetTargetValue() {
        return scoreType == ScoreType.Score ? GameplayManager.Instance.Score : HighscoreData.GetHighScore();
    }
    protected override string GetText() {
        return preText + "\n" + Mathf.Floor(CurValue);
    }
    public enum ScoreType {
        Score,
        Highscore
    }
}