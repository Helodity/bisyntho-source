public static class PostProcessData
{
    public static bool GetPostProcessEffectEnabled(PostProcessEffect effect) {
        return PlayerPrefsWrapper.GetBool(GetPostProcessID(effect), true);
    }
    public static void SetPostProcessEffectEnabled(PostProcessEffect effect, bool value) {
        PlayerPrefsWrapper.SetBool(GetPostProcessID(effect), value);
    }
    static string GetPostProcessID(PostProcessEffect effect) {
        return $"post_process_{effect}";
    }
}
