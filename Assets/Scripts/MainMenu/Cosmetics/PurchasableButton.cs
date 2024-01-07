using UnityEngine;

public abstract class PurchasableButton<T> : MonoBehaviour where T : PurchasableSO
{
    [Header("References")]
    [SerializeField] protected GameObject SelectedOverlay;
    [SerializeField] protected SkinPreview Preview;
    [SerializeField] protected GameObject LockedOverlay;

    protected T Item;

    // Update is called once per frame
    private void Update() {
        if(!Item)
            return;
        bool itemUnlocked = CurrencyData.GetPurchasableUnlocked(Item);
        bool skinEquipped = ItemIsEquipped();
        LockedOverlay.SetActive(!itemUnlocked);
        SelectedOverlay.SetActive(skinEquipped && itemUnlocked);
    }

    public virtual void OnPress() {
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
        if(!Item) return;
        if(CurrencyData.GetPurchasableUnlocked(Item)) {
            EquipItem();
        } else {
            if(CurrencyData.CanBuy(Item.UnlockCost)) {
                CurrencyData.AddCurrency(-Item.UnlockCost);
                CurrencyData.SetPurchasableUnlock(Item, true);
                EquipItem();
            }
        }
    }
    public abstract void SetContents(T contents);
    protected abstract bool ItemIsEquipped();

    public abstract void EquipItem();
}
