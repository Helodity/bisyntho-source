using UnityEngine;

public class FruitData
{
    public int Size;
    public float Scale;
    public float Mass;
    public Color SpriteColor;
    public Sprite Sprite;
    public FruitShape Shape;

    public FruitData(int size, float scale, float mass, Sprite sprite, Color color, FruitShape shape) {
        Size = size;
        Scale = scale;
        Mass = mass;
        Sprite = sprite;
        SpriteColor = color;
        Shape = shape;
    }
}
