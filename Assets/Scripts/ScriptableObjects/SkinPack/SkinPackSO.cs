using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkinPack", menuName = "ScriptableObjects/SkinPackSO", order = 0)]
public class SkinPackSO : ScriptableObject
{
    public Sprite CircleSprite;
    public Sprite SquareSprite;
    public Sprite TriangleSprite;
    [SerializeField] List<Sprite> FaceSprites;


    public Sprite GetFaceSprite(int size) {
        if(FaceSprites.Count == 0) return null;
        return FaceSprites[size % FaceSprites.Count];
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
