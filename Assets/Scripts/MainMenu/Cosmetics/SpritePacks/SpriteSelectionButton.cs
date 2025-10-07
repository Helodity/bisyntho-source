public class SpriteSelectionButton : SkinSelectionButton<SpritePackSO>
{
    public delegate void ShowPackDelegate(SpritePackSO pack);
    public static event ShowPackDelegate OnShowSpritePack;

    private void Awake() {
        CosmeticManager.OnSkinUpdate += UpdatePreview;
    }

    private void UpdatePreview() {
        PreviewSettings = new SkinSettings(Item, CosmeticManager.Instance.GetCurrentColorPack());
        Preview.SetSkin(PreviewSettings);
    }

    public override void SetContents(SpritePackSO skin) {
        if(!skin) return;
        Item = skin;
        UpdatePreview();
    }

    protected override bool ItemIsEquipped() {
        return Item == CosmeticManager.Instance.GetCurrentSpritePack();
    }

    public override void EquipItem() {
        CosmeticManager.Instance.SetSpritePack(Item);
    }

    public override void ShowPack() {
        OnShowSpritePack?.Invoke(Item);
    }
}
