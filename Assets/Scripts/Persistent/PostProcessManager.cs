using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Video;

public class PostProcessManager : PersistentSingleton<PostProcessManager>
{
    [SerializeField] public PostProcessVolume Volume;
    [SerializeField] VideoPlayer VHSEffect;

    private void Start() {
        UpdateEffects();
    }

    private void Update() {
        VHSEffect.targetCamera = Camera.main;
    }
    public void UpdateEffects() {
        UpdateVHSEffect();
        UpdateBloomEffect();
        UpdateLensDistortionEffect();
    }

    private void UpdateLensDistortionEffect() {
        bool lensDistortionEnabled = PostProcessData.GetPostProcessEffectEnabled(PostProcessEffect.LensDistortion);
        Volume.profile.TryGetSettings(out LensDistortion d);
        //Only set intensity since we use the scale for transitions
        if(d)
            d.intensity.value = lensDistortionEnabled ? 20 : 0;
    }

    private void UpdateBloomEffect() {
        bool bloomEnabled = PostProcessData.GetPostProcessEffectEnabled(PostProcessEffect.Bloom);
        Volume.profile.TryGetSettings(out Bloom b);
        if(b)
            b.active = bloomEnabled;
    }

    private void UpdateVHSEffect() {
        bool vhsEnabled = PostProcessData.GetPostProcessEffectEnabled(PostProcessEffect.VHS);
        VHSEffect.enabled = vhsEnabled;
    }
}