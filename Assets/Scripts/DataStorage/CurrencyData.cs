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
}
