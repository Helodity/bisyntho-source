using UnityEngine;

public static class ControllerData
{
    public static float GetSensitivity() {
        return SaveManager.GetFloat("gamepad_sensitivity", 1);
    }
    public static void SetSensitivity(float value) {
        SaveManager.SetFloat("gamepad_sensitivity", value);
    }

    public static bool GetGlyphsEnabled() {
        return SaveManager.GetBool("game_glyphs_visible", true);
    }
    public static void SetGlyphsEnabled(bool value) {
        SaveManager.SetBool("game_glyphs_visible", value);
    }
}
