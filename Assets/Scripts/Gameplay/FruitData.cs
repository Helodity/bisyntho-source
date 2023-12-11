using UnityEngine;

public class FruitData
{
    public int Size;
    public float Scale;
    public float Mass;
    public Color SpriteColor;
    public Sprite Sprite;
    public FruitShape Shape;
    public bool Mergable;

    public FruitData(int size, float scale, float mass, Sprite sprite, Color color, FruitShape shape, bool mergable = true) {
        Size = size;
        Scale = scale;
        Mass = mass;
        Sprite = sprite;
        SpriteColor = color;
        Shape = shape;
        Mergable = mergable;
    }
}
