using UnityEngine;

public class FruitPreview : MonoBehaviour
{

    [SerializeField] Sprite DisabledSprite;
    [SerializeField] Color DisabledSpriteColor;
    [SerializeField] SpriteRenderer ShapeRenderer;
    [SerializeField] SpriteRenderer FaceRenderer;

    FruitData CurrentData;
    bool Enabled = true;
    public void SetVisible(bool enabled) {
        Enabled = enabled;
        UpdateRenderers();
    }

    public void SetData(FruitData data) {
        CurrentData = data;
        UpdateRenderers();
    }

    void UpdateRenderers() {
        FaceRenderer.enabled = Enabled;
        if(Enabled) {
            if(CurrentData == null) return;
            FaceRenderer.sprite = CurrentData.Sprite;
            ShapeRenderer.color = CurrentData.SpriteColor;
            switch(CurrentData.Shape) {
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
        } else {
            ShapeRenderer.sprite = DisabledSprite;
            ShapeRenderer.color = DisabledSpriteColor;
        }


    }

    public void SetData(int size) {
        FruitData data = GameplayManager.Instance.GetFruitData(size);
        SetData(data);
    }
}
