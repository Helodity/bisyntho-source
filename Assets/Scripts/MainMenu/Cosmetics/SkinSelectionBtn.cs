using TMPro;
using UnityEngine;

public class SkinSelectionBtn : MonoBehaviour
{
    [SerializeField] int UnlockCost;
    [Header("References")]
    [SerializeField] SkinPackSO Skin;
    [SerializeField] TMP_Text SelectedText;
    [SerializeField] TMP_Text CostText;
    [SerializeField] SkinPreview Preview;
    [SerializeField] GameObject LockedOverlay;


    private void Start() {
        if(!Skin) {
            Debug.LogError("Skin not set!");
            return;
        }
        Preview.SetSkin(Skin);
        CostText.text = $"x {UnlockCost}";
    }

    private void Update() {
        bool skinUnlocked = SkinData.GetSkinUnlocked(Skin);
        bool skinEquipped = SkinManager.Instance.CurrentSkinPack == Skin;
        LockedOverlay.SetActive(!skinUnlocked);
        SelectedText.gameObject.SetActive(skinEquipped && skinUnlocked);
    }


    public void OnPress() {
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
        if(!Skin) return;
        if(SkinData.GetSkinUnlocked(Skin)) {
            SkinManager.Instance.SetSkin(Skin);
        } else {
            if(CurrencyData.CanBuy(UnlockCost)) {
                CurrencyData.AddCurrency(-UnlockCost);
                SkinData.SetSkinUnlock(Skin, true);
                SkinManager.Instance.SetSkin(Skin);
            }
        }
    }
}
