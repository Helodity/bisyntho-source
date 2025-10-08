using UnityEngine;

public class FruitData
{
    public int Size;
    public float Scale;
    public float Mass;
    public Color SpriteColor;
    public Sprite FaceSprite;
    public Sprite BodySprite;
    public FruitShape Shape;
    public bool Mergable;

    public FruitData(int size, float scale, float mass, Sprite faceSprite, Sprite bodySprite, Color color, FruitShape shape, bool mergable = true) {
        Size = size;
        Scale = scale;
        Mass = mass;
        FaceSprite = faceSprite;
        BodySprite = bodySprite;
        SpriteColor = color;
        Shape = shape;
        Mergable = mergable;
    }
    public FruitData(int size, float scale, float mass, SkinSettings skin, FruitShape shape, bool mergable = true) {
        Size = size;
        Scale = scale;
        Mass = mass;
        FaceSprite = skin.SpritePack.GetFaceSprite(size);
        BodySprite = skin.SpritePack.GetFruitSprite(shape);
        SpriteColor = skin.ColorPack.GetFruitColor(size, mergable);
        Shape = shape;
        Mergable = mergable;
    }
}
