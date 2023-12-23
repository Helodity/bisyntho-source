using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GlyphPreview : MonoBehaviour
{
    [SerializeField] Sprite PCGlyph;
    [SerializeField] Sprite PSGlyph;
    [SerializeField] Sprite XGlyph;
    [SerializeField] float TargetWidth;
    float ScaleFactor;
    Image GlyphImg;

    private void Awake() {
        GlyphImg = GetComponent<Image>();
        ScaleFactor = TargetWidth / GlyphImg.sprite.bounds.extents.x;
        GlyphImg.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, GlyphImg.sprite.bounds.extents.x * ScaleFactor);
        GlyphImg.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, GlyphImg.sprite.bounds.extents.y * ScaleFactor);
    }

    public void OnControlsChanged(PlayerInput input) {
        if(!GlyphImg)
            return;
        //Debug.Log(input.currentControlScheme);
        if(input.currentControlScheme == "Keyboard&Mouse") {
            GlyphImg.sprite = PCGlyph;
        }
        if(input.currentControlScheme == "PS") {
            GlyphImg.sprite = PSGlyph;
        }
        if(input.currentControlScheme == "XInput") {
            GlyphImg.sprite = XGlyph;
        }
        GlyphImg.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, GlyphImg.sprite.bounds.extents.x * ScaleFactor);
        GlyphImg.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, GlyphImg.sprite.bounds.extents.y * ScaleFactor);
    }
}
