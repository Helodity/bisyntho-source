using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpriteStyler : MonoBehaviour
{
    SpriteRenderer img;
    [SerializeField] StylerColor colorType;
    void Start()
    {
        img = GetComponent<SpriteRenderer>();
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
