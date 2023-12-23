using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GlyphPreview : MonoBehaviour
{
    [SerializeField] Sprite PCGlyph;
    [SerializeField] Sprite PSGlyph;
    [SerializeField] Sprite XGlyph;
    [SerializeField] bool Width;
    [SerializeField] float TargetSize;
    float ScaleFactor;
    Image GlyphImg;

    private void Awake() {
        GlyphImg = GetComponent<Image>();
        ScaleFactor = TargetSize / (Width ? GlyphImg.sprite.bounds.extents.x : GlyphImg.sprite.bounds.extents.y);
        GlyphImg.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, GlyphImg.sprite.bounds.extents.x * ScaleFactor);
        GlyphImg.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, GlyphImg.sprite.bounds.extents.y * ScaleFactor);
    }
    private void Start() {
        InputManager.Instance.CurrentInputSystem.onControlsChanged += OnControlsChanged;
        ShowGlyph(InputManager.Instance.CurrentInputSystem.currentControlScheme);
    }
    private void OnDisable() {
        InputManager.Instance.CurrentInputSystem.onControlsChanged -= OnControlsChanged;
    }
    public void OnControlsChanged(PlayerInput input) {
        ShowGlyph(input.currentControlScheme);
    }

    void ShowGlyph(string controlSchemeName) {
        if(!GlyphImg)
            return;
        if(controlSchemeName == "Keyboard&Mouse") {
            GlyphImg.sprite = PCGlyph;
        }
        if(controlSchemeName == "PS") {
            GlyphImg.sprite = PSGlyph;
        }
        if(controlSchemeName == "XInput") {
            GlyphImg.sprite = XGlyph;
        }
        GlyphImg.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, GlyphImg.sprite.bounds.extents.x * ScaleFactor);
        GlyphImg.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, GlyphImg.sprite.bounds.extents.y * ScaleFactor);
    }

}
