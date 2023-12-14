using UnityEngine;
using UnityEngine.UI;

public abstract class SettingsSlider : MonoBehaviour
{
    [SerializeField] protected Slider SliderObject;
    protected float Value;

    private void Awake() {
        Value = GetStartingValue();
        SliderObject.value = Value;
    }

    protected abstract float GetStartingValue();
    protected abstract void UpdatePlayerPrefs();

    public void UseSlider() {
        Value = SliderObject.value;
        UpdatePlayerPrefs();
    }
}
