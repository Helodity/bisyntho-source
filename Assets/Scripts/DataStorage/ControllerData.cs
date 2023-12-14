using UnityEngine;

public static class ControllerData
{
    public static float GetSensitivity() {
        return PlayerPrefs.GetFloat("gamepad_sensitivity", 1);
    }
    public static void SetSensitivity(float value) {
        PlayerPrefs.SetFloat("gamepad_sensitivity", value);
    }
}
