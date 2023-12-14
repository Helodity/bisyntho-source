using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public abstract class SettingsList<T> : MonoBehaviour
{
    [SerializeField] TMP_Text ValueText;
    protected List<T> Options;
    protected int CurrentIndex;
    protected string Id;

    [Header("Events")]
    [SerializeField] protected UnityEvent OnValueChange;

    private void Awake() {
        Options = GetListOptions();
        CurrentIndex = GetStartingIndex();
        UpdateText();
    }

    protected abstract List<T> GetListOptions();
    protected abstract int GetStartingIndex();

    protected abstract string GetFormattedString(T value);

    protected void UpdateText() {
        ValueText.text = GetFormattedString(Options[CurrentIndex]);
    }

    public void CycleValue(int amt) {
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
        int newId = CurrentIndex + amt;
        if(newId < 0)
            newId += Options.Count;
        CurrentIndex = newId % Options.Count;
        OnValueChange?.Invoke();
        UpdateText();
        UpdatePlayerPrefs();
    }
    protected abstract void UpdatePlayerPrefs();
}
