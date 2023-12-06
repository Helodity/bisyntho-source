using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LoseUI : MonoBehaviour
{
    TMP_Text textbox;
    [SerializeField] Color PausedColor = Color.gray;
    [SerializeField] Color CountingColor = Color.red;

    private void Awake() {
        textbox = GetComponent<TMP_Text>();
    }

    void Update() {
        UpdateVisibility();
        UpdateText();
        UpdateColor();
    }
    void UpdateVisibility() {
        float time = GameplayManager.Instance.LoseTimer.GetTimeRemaining();
        bool visible = time < 5;
        textbox.alpha = visible ? 1 : 0;
    }
    void UpdateText() {
        float time = GameplayManager.Instance.LoseTimer.GetTimeRemaining();
        float roundedTime = Mathf.Round(time * 10) / 10;
        textbox.text = roundedTime.ToString();
    }
    void UpdateColor() {
        Color c = CountingColor;
        if(GameplayManager.Instance.ComboTimer.IsRunning) {
            float comboPauseRatio = GameplayManager.Instance.ComboTimer.GetTimeRatioRemaining();
            c = Color.Lerp(CountingColor, PausedColor, comboPauseRatio);
        }
        c.a = textbox.alpha;
        textbox.color = c;
    }
}
