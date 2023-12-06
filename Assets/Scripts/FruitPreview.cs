using UnityEngine;
using UnityEngine.UI;

public class FruitPreview : MonoBehaviour
{
    [SerializeField] int StartingSize;
    [SerializeField] SpriteRenderer PreviewSpriteRenderer;
    [SerializeField] Image PreviewImage;

    public void SetData(FruitData data) {
        if(PreviewSpriteRenderer) {
            PreviewSpriteRenderer.sprite = data.Sprite;
            PreviewSpriteRenderer.color = data.SpriteColor;
        }
        if(PreviewImage) {
            PreviewImage.sprite = data.Sprite;
            PreviewImage.color = data.SpriteColor;
        }
    }
    public void SetData(int size) {
        FruitData data = GameplayManager.Instance.GetFruitDataFromSize(size);
        SetData(data);
    }
}
