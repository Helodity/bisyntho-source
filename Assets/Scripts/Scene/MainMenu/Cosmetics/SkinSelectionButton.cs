public abstract class SkinSelectionButton<T> : PurchasableButton<T> where T : PurchasableSO
{
    protected SkinSettings PreviewSettings;

    public abstract void ShowPack();
}
