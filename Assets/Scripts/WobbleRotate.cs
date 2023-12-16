using UnityEngine;

public class WobbleRotate : MonoBehaviour
{
    [SerializeField] float Amplitude;
    [SerializeField] float Frequency;
    Quaternion BaseRotation;
    private void Awake() {
        BaseRotation = transform.localRotation;
    }
    void Update()
    {
        float value = (Mathf.Sin(Time.unscaledTime * Frequency) * Amplitude);
        transform.localRotation = new Quaternion(BaseRotation.x, BaseRotation.y, BaseRotation.z + value, BaseRotation.w);
    }
}
