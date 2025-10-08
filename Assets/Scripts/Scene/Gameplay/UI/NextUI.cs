using UnityEngine;

public class NextUI : MonoBehaviour
{
    public FruitPreview PreviewObject;

    void Update() {
        PreviewObject.SetVisible(GameManager.Instance.CurrentGameSettings.NextPreviewEnabled);
        PreviewObject.SetData(GameplayManager.Instance.NextFruit);
    }
}
