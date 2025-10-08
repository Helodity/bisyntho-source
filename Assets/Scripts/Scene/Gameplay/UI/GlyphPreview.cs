using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GlyphPreview : MonoBehaviour
{
    [SerializeField] Sprite KeyboardGlyph;
    [SerializeField] Sprite MouseGlyph;
    [SerializeField] Sprite DualshockGlyph;
    [SerializeField] Sprite XInputGlyph;
    [SerializeField] bool Width;
    [SerializeField] float TargetSize;
    Image GlyphImg;

    private void Awake() {
        GlyphImg = GetComponent<Image>();
        GlyphImg.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, GlyphImg.sprite.bounds.extents.x * GetScaleFactor());
        GlyphImg.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, GlyphImg.sprite.bounds.extents.y * GetScaleFactor());
    }
    private void Start() {
        InputManager.CurrentInputSystem.onControlsChanged += OnControlsChanged;
        ShowGlyph(InputManager.GetCurrentInputMode());
    }

    private void Update() {
        GlyphImg.enabled = ControllerData.GetGlyphsEnabled();
    }

    private void OnDisable() {
        InputManager.CurrentInputSystem.onControlsChanged -= OnControlsChanged;
    }
    public void OnControlsChanged(PlayerInput input) {
        ShowGlyph(InputManager.GetInputMode(input));
    }
    float GetScaleFactor() {
        return TargetSize / (Width ? GlyphImg.sprite.bounds.extents.x : GlyphImg.sprite.bounds.extents.y);
    }
    void ShowGlyph(InputMode mode) {
        if(!GlyphImg)
            return;

        switch(mode) {
            case InputMode.Keyboard:
                GlyphImg.sprite = KeyboardGlyph;
                break;
            case InputMode.Mouse:
                GlyphImg.sprite = MouseGlyph;
                break;
            case InputMode.DualShock:
                GlyphImg.sprite = DualshockGlyph;
                break;
            case InputMode.XInput:
                GlyphImg.sprite = XInputGlyph;
                break;
            default: 
                GlyphImg.sprite = null; 
                break;
        }
        GlyphImg.enabled = ShouldBeEnabled();
        GlyphImg.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, GlyphImg.sprite.bounds.extents.x * GetScaleFactor());
        GlyphImg.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, GlyphImg.sprite.bounds.extents.y * GetScaleFactor());
    }

    bool ShouldBeEnabled() {
        if(!ControllerData.GetGlyphsEnabled()) return false;
        if(GlyphImg.sprite == null) return false;
        return true;
    }

}
