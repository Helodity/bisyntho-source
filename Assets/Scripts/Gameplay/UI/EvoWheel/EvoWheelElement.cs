using UnityEngine;

public class EvoWheelElement : MonoBehaviour
{
    [SerializeField] LockedUI LockUI;
    [SerializeField] FruitPreview FruitPreview;

    public void Setup(int targetSize) {
        LockUI.UnlockSize = targetSize;
        FruitPreview.SetData(targetSize);
    }
}
