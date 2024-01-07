using UnityEngine;

public class SkinSelectionBtn : MonoBehaviour
{
    public delegate void ShowSkinDelegate(SkinPackSO skin);
    public static event ShowSkinDelegate OnShowPack;

    [Header("References")]
    [SerializeField] GameObject SelectedOverlay;
    [SerializeField] SkinPreview Preview;
    [SerializeField] GameObject LockedOverlay;

    SkinPackSO Skin;

    private void Update() {
        if(!Skin)
            return;
        bool skinUnlocked = SkinData.GetSkinUnlocked(Skin);
        bool skinEquipped = SkinManager.Instance.CurrentSkinPack == Skin;
        LockedOverlay.SetActive(!skinUnlocked);
        SelectedOverlay.SetActive(skinEquipped && skinUnlocked);
    }

    public void SetSkin(SkinPackSO skin) {
        if(!skin) return;
        Skin = skin;
        Preview.SetSkin(Skin);
    }

    public void OnPress() {
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
        if(!Skin) return;
        if(SkinData.GetSkinUnlocked(Skin)) {
            SkinManager.Instance.SetSkin(Skin);
        } else {
            if(CurrencyData.CanBuy(Skin.UnlockCost)) {
                CurrencyData.AddCurrency(-Skin.UnlockCost);
                SkinData.SetSkinUnlock(Skin, true);
                SkinManager.Instance.SetSkin(Skin);
            }
        }
    }

    public void ShowPack() {
        OnShowPack?.Invoke(Skin);
    }

}
