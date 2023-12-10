using UnityEngine;

public class EvoWheelElement : MonoBehaviour
{
    [SerializeField] FruitPreview FruitPreview;
    [SerializeField] int UnlockSize;
    public void Setup(int targetSize) {
        GameplayManager.OnDiscoverSize += TryUnlock;
        FruitPreview.SetData(targetSize);
        UnlockSize = targetSize;
        FruitPreview.SetVisible(false);
    }

    private void TryUnlock(int size) {
        if(size != UnlockSize)
            return;
        FruitPreview.SetVisible(true);
    }

    private void OnDisable() {
        GameplayManager.OnDiscoverSize -= TryUnlock;
    }
}
