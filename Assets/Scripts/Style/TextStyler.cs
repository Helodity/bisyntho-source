using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TextStyler : MonoBehaviour
{
    TMP_Text textbox;

    [SerializeField] StylerColor colorType;

    void Start()
    {
        textbox = GetComponent<TMP_Text>();
        UpdateColors();
        CosmeticManager.OnSkinUpdate += UpdateColors;
    }

    private void OnDestroy()
    {
        CosmeticManager.OnSkinUpdate -= UpdateColors;
    }

    private void UpdateColors()
    {
        textbox.color = CosmeticManager.Instance.GetCurrentColorPack().GetUIColor(colorType);
    }
}
