public class SpritePackButtonCreator : PurchasableButtonCreator<SpritePackSO>
{
    protected override SpritePackSO GetContents(int id) {
        CosmeticManager.Instance.TryGetSpritePack(id, out var spritePack);
        return spritePack;
    }

    protected override bool ShouldCreateButtion(int id) {
        return CosmeticManager.Instance.TryGetSpritePack(id, out _);
    }

    protected override int GetButtonCount()
    {
        return CosmeticManager.Instance.GetSpritePackCount();
    }
}
