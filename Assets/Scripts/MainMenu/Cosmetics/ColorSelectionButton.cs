public class ColorSelectionButton : SkinSelectionButton<ColorPackSO>
{
    public delegate void ShowPackDelegate(ColorPackSO pack);
    public static event ShowPackDelegate OnShowColorPack;

    private void Awake() {
        CosmeticManager.OnSkinUpdate += UpdatePreview;
    }

    private void UpdatePreview() {
        PreviewSettings = new SkinSettings(CosmeticManager.Instance.GetCurrentSpritePack(), Item);
        Preview.SetSkin(PreviewSettings);
    }

    public override void SetContents(ColorPackSO skin) {
        if(!skin) return;
        Item = skin;
        UpdatePreview();
    }

    protected override bool ItemIsEquipped() {
        return Item == CosmeticManager.Instance.GetCurrentColorPack();
    }

    public override void EquipItem() {
        CosmeticManager.Instance.SetColorPack(Item);
    }
    public override void ShowPack() {
        OnShowColorPack?.Invoke(Item);
    }
}
