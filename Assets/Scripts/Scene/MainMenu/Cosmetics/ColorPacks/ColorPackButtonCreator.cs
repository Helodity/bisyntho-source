public class ColorPackButtonCreator : PurchasableButtonCreator<ColorPackSO>
{
    protected override ColorPackSO GetContents(int id) {
        CosmeticManager.Instance.TryGetColorPack(id, out var pack);
        return pack;
    }

    protected override bool ShouldCreateButtion(int id) {
        return CosmeticManager.Instance.TryGetColorPack(id, out _);
    }

    protected override int GetButtonCount()
    {
        return CosmeticManager.Instance.GetColorPackCount();
    }
}
