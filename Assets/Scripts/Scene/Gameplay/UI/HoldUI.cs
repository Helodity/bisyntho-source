using UnityEngine;

public class HoldUI : MonoBehaviour
{
    public FruitPreview PreviewObject;
    [SerializeField] Sprite EmptySprite;
    [SerializeField] GlyphPreview ControlPreview;

    private void Awake() {
        if(!GameManager.Instance.CurrentGameSettings.HoldEnabled) {
            ControlPreview.gameObject.SetActive(false);
        }
    }

    void Update() {
        PreviewObject.SetVisible(GameManager.Instance.CurrentGameSettings.HoldEnabled);
        if(GameplayManager.Instance.HeldFruit != null) {
            PreviewObject.SetData(GameplayManager.Instance.HeldFruit.Data);
        } else {
            FruitData emptyData = GameManager.Instance.GetFruitData(0);
            emptyData.SpriteColor = Color.white;
            emptyData.FaceSprite = null;
            emptyData.BodySprite = EmptySprite;
            PreviewObject.SetData(emptyData);
        }

    }
}
