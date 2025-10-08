using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewColorPack", menuName = "ScriptableObjects/ColorPackSO", order = 0)]
public class ColorPackSO : PurchasableSO {

    [Header("Shape Colors")]
    [SerializeField] List<Color> Colors;
    [SerializeField] Color UnmergableColor;

    [Header("UI Colors")]
    [SerializeField] Color PrimaryColor;
    [SerializeField] Color SecondaryColor;
    [SerializeField] Color HighlightColor;

    public Color GetFruitColor(int size, bool mergable = true) {
        if (!mergable)
            return UnmergableColor;
        if (Colors.Count == 0) return Color.white;
        return Colors[size % Colors.Count];
    }


    public Color GetUIColor(StylerColor c)
    {
        switch (c)
        {
            case StylerColor.SecondaryColor:
                return SecondaryColor;
            case StylerColor.HightlightColor:
                return HighlightColor;
            default:
                return PrimaryColor;
        }
    }

    public override string GetInternalPackName() {
        return "ColorPack";
    }
}
