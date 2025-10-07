using UnityEngine;

public class EvoWheelElement : MonoBehaviour
{
    [SerializeField] FruitPreview FruitPreview;
    public void Setup(int targetSize) {
        FruitPreview.SetData(targetSize);
    }
}
