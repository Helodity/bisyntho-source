using UnityEngine;
using UnityEngine.UI;

public class FruitPreview : MonoBehaviour
{

    [SerializeField] Sprite DisabledSprite;
    [SerializeField] Color DisabledSpriteColor;
    [SerializeField] SpriteRenderer ShapeRenderer;
    [SerializeField] SpriteRenderer FaceRenderer;
    [SerializeField] Image ShapeImage;
    [SerializeField] Image FaceImage;

    FruitData CurrentData;
    bool Enabled = true;
    public void SetVisible(bool enabled) {
        Enabled = enabled;
        UpdateRenderers();
    }

    public void SetData(FruitData data) {
        CurrentData = data;
        if(ShapeRenderer && FaceRenderer)
            UpdateRenderers();
        if(ShapeImage && FaceImage)
            UpdateImages();
    }

    void UpdateRenderers() {
        FaceRenderer.enabled = Enabled;
        if(Enabled) {
            if(CurrentData == null) return;
            FaceRenderer.sprite = CurrentData.FaceSprite;
            ShapeRenderer.color = CurrentData.SpriteColor;
            ShapeRenderer.sprite = CurrentData.BodySprite;
        } else {
            ShapeRenderer.sprite = DisabledSprite;
            ShapeRenderer.color = DisabledSpriteColor;
        }
    }

    void UpdateImages() {
        FaceImage.enabled = Enabled;
        if(Enabled) {
            if(CurrentData == null) return;
            FaceImage.sprite = CurrentData.FaceSprite;
            ShapeImage.color = CurrentData.SpriteColor;
            ShapeImage.sprite = CurrentData.BodySprite;

            FaceImage.enabled = FaceImage.sprite != null;
        } else {
            ShapeImage.sprite = DisabledSprite;
            ShapeImage.color = DisabledSpriteColor;
        }

    }


    public void SetData(int size) {
        FruitData data = GameManager.Instance.GetFruitData(size);
        SetData(data);
    }
}
