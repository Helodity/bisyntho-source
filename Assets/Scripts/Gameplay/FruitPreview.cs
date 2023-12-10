using UnityEngine;

public class FruitPreview : MonoBehaviour
{
    [SerializeField] int StartingSize;
    [SerializeField] SpriteRenderer ShapeRenderer;
    [SerializeField] SpriteRenderer FaceRenderer;

    public void SetData(FruitData data) {
        FaceRenderer.sprite = data.Sprite;
        switch(data.Shape) {
            case FruitShape.Circle:
                ShapeRenderer.sprite = GameplayManager.Instance.CircleSprite;
                break;
            case FruitShape.Triangle:
                ShapeRenderer.sprite = GameplayManager.Instance.TriangleSprite;
                break;
            case FruitShape.Square:
                ShapeRenderer.sprite = GameplayManager.Instance.SquareSprite;
                break;
        }
        ShapeRenderer.color = data.SpriteColor;
    }
    public void SetData(int size) {
        FruitData data = GameplayManager.Instance.GetFruitData(size);
        SetData(data);
    }
}
