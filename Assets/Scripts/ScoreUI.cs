using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    TMP_Text textbox;
    public string preText;
    public ScoreType scoreType;
    public float ValueChangeSpeed;
    float CurScore;
    private void Awake() {
        textbox = GetComponent<TMP_Text>();
    }

    void Update() {
        int targetScore = scoreType == ScoreType.Score ? GameplayManager.Instance.Score : GameplayManager.Instance.HighScore;
        float difference = Mathf.Ceil(targetScore - CurScore);
        float toChange = Mathf.Sign(difference) * Mathf.Abs(difference) * ValueChangeSpeed * Time.unscaledDeltaTime;
        toChange = Mathf.Clamp(toChange, -difference, difference);
        CurScore += toChange;

        textbox.text = preText + "\n" + Mathf.Floor(CurScore);
    }
    public enum ScoreType {
        Score,
        Highscore
    }
}