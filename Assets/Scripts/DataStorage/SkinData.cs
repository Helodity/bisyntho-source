public static class SkinData
{
    public static string GetEquippedSkinName() {
        return SaveManager.GetString("equipped_skin");
    }
    public static void SetEquippedSkin(SkinPackSO skin) {
        SaveManager.SetString("equipped_skin", skin.name);
    }
}
