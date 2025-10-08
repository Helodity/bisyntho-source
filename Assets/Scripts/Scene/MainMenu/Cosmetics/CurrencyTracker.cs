public class CurrencyTracker : StatTracker {
    protected override int GetTargetValue() {
        return CurrencyData.GetCurrentCurrency();
    }
}
