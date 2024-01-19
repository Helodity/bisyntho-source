using UnityEngine;

public class MobileDependantObject : MonoBehaviour
{
    [SerializeField] bool EnabledOnMobile;
    [SerializeField] bool EnabledOffMobile;
    void Update()
    {
#if !UNITY_ANDROID
        gameObject.SetActive(EnabledOffMobile);
#else
        gameObject.SetActive(EnabledOnMobile);
#endif
    }
}
