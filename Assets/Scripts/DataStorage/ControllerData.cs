using UnityEngine;

public static class ControllerData
{
    public static float GetSensitivity() {
        return SaveManager.GetFloat("gamepad_sensitivity", 1);
    }
    public static void SetSensitivity(float value) {
        SaveManager.SetFloat("gamepad_sensitivity", value);
    }
}
