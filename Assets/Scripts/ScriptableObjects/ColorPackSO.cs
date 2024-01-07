using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewColorPack", menuName = "ScriptableObjects/ColorPackSO", order = 0)]
public class ColorPackSO : PurchasableSO {

    [Header("Colors")]
    [SerializeField] List<Color> Colors;
    [SerializeField] Color UnmergableColor;
    public Color GetColor(int size, bool mergable = true) {
        if(!mergable)
            return UnmergableColor;
        if(Colors.Count == 0) return Color.white;
        return Colors[size % Colors.Count];
    }
    public override string GetInternalPackName() {
        return "ColorPack";
    }
}
