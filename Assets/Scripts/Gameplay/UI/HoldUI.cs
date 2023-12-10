using UnityEngine;

public class HoldUI : MonoBehaviour
{
    public FruitPreview PreviewObject;

    void Update() {
        PreviewObject.SetVisible(GameManager.Instance.CurrentGameSettings.HoldEnabled);
        if(GameplayManager.Instance.HeldFruit != null) {
            PreviewObject.SetData(GameplayManager.Instance.HeldFruit.Data);
        }
    }
}
