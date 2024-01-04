public static class SkinData
{
    public static int GetEquippedSkinName() {
        return SaveManager.GetInt("equipped_skin");
    }
    public static void SetEquippedSkin(SkinPackSO skin) {
        SaveManager.SetInt("equipped_skin", skin.ID);
    }

    public static void SetSkinUnlock(SkinPackSO skin, bool unlocked) {
        SaveManager.SetBool($"skin_{skin.ID}_unlocked", unlocked);
    }
    public static bool GetSkinUnlocked(SkinPackSO skin) {
        return SaveManager.GetBool($"skin_{skin.ID}_unlocked", false);
    }
}
