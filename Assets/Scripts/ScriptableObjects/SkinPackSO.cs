using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkinPack", menuName = "ScriptableObjects/SkinPackSO", order = 0)]
public class SkinPackSO : ScriptableObject
{
    public int ID;

    [Header("Store Info")]
    public int UnlockCost;
    public string Name;
    public string Description;

    [Header("Sprites")]
    [SerializeField] Sprite CircleSprite;
    [SerializeField] Sprite SquareSprite;
    [SerializeField] Sprite TriangleSprite;
    [SerializeField] List<Sprite> FaceSprites;

    [Header("Colors")]
    [SerializeField] List<Color> Colors;
    [SerializeField] Color UnmergableColor;

    public Sprite GetFaceSprite(int size) {
        if(FaceSprites.Count == 0) return null;
        return FaceSprites[size % FaceSprites.Count];
    }
    public Color GetColor(int size, bool mergable = true) {
        if(!mergable)
            return UnmergableColor;
        if(Colors.Count == 0) return Color.white;
        return Colors[size % Colors.Count];
    }
    public Sprite GetFruitSprite(FruitShape shape) {
        switch(shape) {
            case FruitShape.Circle:
                return CircleSprite;
            case FruitShape.Triangle:
                return TriangleSprite;
            case FruitShape.Square:
                return SquareSprite;
            default:
                Debug.Log($"Tried to get sprite for non existent shape: {shape}!");
                return null;
        }
    }
}
