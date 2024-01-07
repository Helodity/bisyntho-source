public class CurrencyChangeUI : StatTracker
{
    protected override int GetTargetValue() {
        return GameplayManager.Instance.GetCurrencyReward();
    }
}
