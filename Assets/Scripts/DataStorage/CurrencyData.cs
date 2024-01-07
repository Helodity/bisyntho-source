public static class CurrencyData
{
    public static int GetCurrentCurrency() {
        return SaveManager.GetInt("currency");
    }

    public static void AddCurrency(int amt) {
        int curValue = GetCurrentCurrency();
        SaveManager.SetInt("currency", curValue + amt);
    }

    public static bool CanBuy(int price) {
        return GetCurrentCurrency() >= price;
    }

    public static void SetPurchasableUnlock(PurchasableSO purchasable, bool unlocked) {
        SaveManager.SetBool(GetPurchasableSaveID(purchasable), unlocked);
    }
    public static bool GetPurchasableUnlocked(PurchasableSO purchasable) {
        return SaveManager.GetBool(GetPurchasableSaveID(purchasable), false);
    }
    static string GetPurchasableSaveID(PurchasableSO purchasable) {
        return $"{purchasable.GetInternalPackName()}_{purchasable.InternalName}";
    }
}
