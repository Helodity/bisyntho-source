using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImageStyler : MonoBehaviour
{
    Image img;
    [SerializeField] StylerColor colorType;
    void Start()
    {
        img = GetComponent<Image>();
        UpdateColors();
        CosmeticManager.OnSkinUpdate += UpdateColors;
    }

    private void OnDestroy()
    {
        CosmeticManager.OnSkinUpdate -= UpdateColors;
    }

    private void UpdateColors()
    {
        img.color = CosmeticManager.Instance.GetCurrentColorPack().GetUIColor(colorType);
    }
}
