using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public abstract class SettingsCheckbox : MonoBehaviour
{
    [SerializeField] Sprite EnabledSprite;
    [SerializeField] Sprite DisabledSprite;
    [SerializeField] Image CheckboxObject;

    [Header("Events")]
    [SerializeField] UnityEvent<bool> OnValueChanged;

    public bool CheckboxEnabled { get; protected set; }


    private void Awake() {
        CheckboxEnabled = GetStartEnabled();
        UpdateSprite();
    }

    protected abstract bool GetStartEnabled();

    public void Toggle() {
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
        CheckboxEnabled = !CheckboxEnabled;
        UpdateSprite();
        UpdatePlayerPrefs();
        OnValueChanged?.Invoke(CheckboxEnabled);
    }
    public void SetState(bool state) {
        bool fireEv = state != CheckboxEnabled;
        CheckboxEnabled = state;
        UpdateSprite();
        UpdatePlayerPrefs();
        if(fireEv)
            OnValueChanged?.Invoke(CheckboxEnabled);
    }

    void UpdateSprite() {
        CheckboxObject.sprite = CheckboxEnabled ? EnabledSprite : DisabledSprite;
    }
    protected abstract void UpdatePlayerPrefs();
}
