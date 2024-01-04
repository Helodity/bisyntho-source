using TMPro;
using UnityEngine;

public abstract class StatTracker : MonoBehaviour
{
    TMP_Text textbox;
    public string preText;
    public float ValueChangeSpeed;
    protected float CurValue;

    private void Awake() {
        textbox = GetComponent<TMP_Text>();
    }

    void Update() {
        int targetScore = GetTargetValue();
        float difference = Mathf.Ceil(targetScore - CurValue);
        Debug.Log(difference);
        float toChange = difference * ValueChangeSpeed * Time.unscaledDeltaTime;
        toChange = Mathf.Clamp(toChange, Mathf.Sign(difference) * -difference, Mathf.Sign(difference) * difference);
        CurValue += toChange;
        Debug.Log($"{difference} {toChange}");
        textbox.text = GetText();
    }
    protected virtual string GetText() {
        return preText + Mathf.Floor(CurValue);
    }
    protected abstract int GetTargetValue();
}
