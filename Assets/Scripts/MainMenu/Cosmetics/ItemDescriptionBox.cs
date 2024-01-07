using System;
using TMPro;
using UnityEngine;

public class ItemDescriptionBox : MonoBehaviour
{
    PurchasableSO CurrentItem;

    [SerializeField] TMP_Text NameText;
    [SerializeField] TMP_Text DescriptionText;
    [SerializeField] TMP_Text CostText;
    [SerializeField] GameObject PurchasedOverlay;
    [SerializeField] SkinPreview LargePreview;

    private void Awake() {
        SpriteSelectionButton.OnShowSpritePack += ShowSkinPack;
        ColorSelectionButton.OnShowColorPack += ShowColorPack;
    }
    private void OnDestroy() {
        SpriteSelectionButton.OnShowSpritePack -= ShowSkinPack;
        ColorSelectionButton.OnShowColorPack -= ShowColorPack;
    }

    private void ShowSkinPack(SpritePackSO pack) {
        CurrentItem = pack;
        UpdateSkinPreview();
    }
    private void ShowColorPack(ColorPackSO pack) {
        CurrentItem = pack;
        UpdateSkinPreview();
    }
    void UpdateSkinPreview() {
        LargePreview.gameObject.SetActive(true);
        LargePreview.SetSkin(GetSkinPreviewSettings());
    }
    SkinSettings GetSkinPreviewSettings() {
        ColorPackSO color = CurrentItem is ColorPackSO ? (ColorPackSO)CurrentItem : CosmeticManager.Instance.GetCurrentColorPack();
        SpritePackSO sprite = CurrentItem is SpritePackSO ? (SpritePackSO)CurrentItem : CosmeticManager.Instance.GetCurrentSpritePack();
        return new SkinSettings(sprite, color);
    }

    void Update()
    {
        if(!CurrentItem) {
            NameText.text = DescriptionText.text = CostText.text = "";
            LargePreview.gameObject.SetActive(false);
            return;
        }

        NameText.text = CurrentItem.Name;
        DescriptionText.text = CurrentItem.Description;
        CostText.text = CurrentItem.UnlockCost.ToString();

        if(CurrencyData.GetPurchasableUnlocked(CurrentItem)) {
            CostText.gameObject.SetActive(false);
            PurchasedOverlay.SetActive(true);
        } else {
            CostText.gameObject.SetActive(true);
            PurchasedOverlay.SetActive(false);
        }
    }
}
