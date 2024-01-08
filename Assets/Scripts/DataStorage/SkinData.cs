using UnityEngine;

public static class SkinData
{
    public static string GetSavedSpritePack() {
        return SaveManager.GetString("equipped_spritepack");
    }
    public static string GetSavedColorPack() {
        return SaveManager.GetString("equipped_colorpack");
    }
    public static void SetEquippedSkin(SkinSettings skin) {
        SaveManager.SetString("equipped_spritepack", skin.SpritePack.InternalName);
        SaveManager.SetString("equipped_colorpack", skin.ColorPack.InternalName);
    }
}
