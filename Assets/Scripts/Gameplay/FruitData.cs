using UnityEngine;

public class FruitData
{
    public int Size;
    public float Scale;
    public float Mass;
    public Color SpriteColor;
    public Sprite Sprite;

    public FruitData(int size, float scale, float mass, Sprite sprite, Color color) {
        Size = size;
        Scale = scale;
        Mass = mass;
        Sprite = sprite;
        SpriteColor = color;
    }
}
