using UnityEngine;

public class NextUI : MonoBehaviour
{
    public FruitPreview PreviewObject;

    void Update() {
        PreviewObject.SetData(GameplayManager.Instance.NextFruit);
    }
}
