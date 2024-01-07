using TMPro;
using UnityEngine;

public class SkinDescriptionBox : MonoBehaviour
{
    SkinPackSO CurrentPack;

    [SerializeField] TMP_Text NameText;
    [SerializeField] TMP_Text DescriptionText;
    [SerializeField] TMP_Text CostText;
    [SerializeField] GameObject PurchasedOverlay;
    [SerializeField] SkinPreview LargePreview;

    private void Awake() {
        SkinSelectionBtn.OnShowPack += ShowPack;
        ShowPack(SkinManager.Instance.CurrentSkinPack);
    }
    private void OnDestroy() {
        SkinSelectionBtn.OnShowPack -= ShowPack;
    }

    private void ShowPack(SkinPackSO skin) {
        CurrentPack = skin;
        LargePreview.gameObject.SetActive(true);
        LargePreview.SetSkin(skin);
    }

    void Update()
    {
        if(!CurrentPack) {
            NameText.text = DescriptionText.text = CostText.text = "";
            LargePreview.gameObject.SetActive(false);
            return;
        }

        NameText.text = CurrentPack.Name;
        DescriptionText.text = CurrentPack.Description;
        CostText.text = CurrentPack.UnlockCost.ToString();

        if(SkinData.GetSkinUnlocked(CurrentPack)) {
            CostText.gameObject.SetActive(false);
            PurchasedOverlay.SetActive(true);
        } else {
            CostText.gameObject.SetActive(true);
            PurchasedOverlay.SetActive(false);
        }
    }
}
