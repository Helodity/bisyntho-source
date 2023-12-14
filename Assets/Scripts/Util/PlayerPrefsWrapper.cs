using UnityEngine;

public static class PlayerPrefsWrapper
{
    public static void SetBool(string key, bool value) {
        PlayerPrefs.SetInt(key, value ? 1 : 0);
    }
    public static bool GetBool(string key, bool defaultValue = false) {
        return PlayerPrefs.GetInt(key, defaultValue ? 1 : 0) == 1 ? true : false;
    }
}

public static class PlayerPrefsGetter {
    public static string GetPostProcessString(PostProcessEffect effect) {
        return $"post_process_{effect}";
    }
}
