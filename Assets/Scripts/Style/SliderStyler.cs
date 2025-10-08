using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SliderStyler : MonoBehaviour
{
    Slider slider;
    void Start()
    {
        slider = GetComponent<Slider>();
        UpdateColors();
        CosmeticManager.OnSkinUpdate += UpdateColors;
    }

    private void OnDestroy()
    {
        CosmeticManager.OnSkinUpdate -= UpdateColors;
    }

    private void UpdateColors()
    {
        ColorBlock newBlock = slider.colors;
        ColorPackSO curColor = CosmeticManager.Instance.GetCurrentColorPack();
        newBlock.highlightedColor = curColor.GetUIColor(StylerColor.HightlightColor);
        newBlock.selectedColor = curColor.GetUIColor(StylerColor.HightlightColor);
        newBlock.normalColor = curColor.GetUIColor(StylerColor.PrimaryColor);
        newBlock.pressedColor = curColor.GetUIColor(StylerColor.PrimaryColor) * 0.8f;
        newBlock.disabledColor = curColor.GetUIColor(StylerColor.PrimaryColor) * 0.8f;
        slider.colors = newBlock;
    }
}
