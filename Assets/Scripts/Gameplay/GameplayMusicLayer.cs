

using UnityEngine;

public class GameplayMusicLayer : MonoBehaviour {
    [SerializeField] AudioSource Source;
    [SerializeField] AudioClip LayerClip;
    [SerializeField] float FadeTime;

    float FadeTimeLeft;
    bool FadingOut;

    private void Awake() {
        Source.clip = LayerClip;
        Source.Play();
        DisableLayer(false);
    }

    private void Update() {
        FadeTimeLeft -= Time.unscaledDeltaTime;
        float volume = AudioData.GetTotalVolume(VolumeTypes.Music);
        float ratio = FadingOut ? FadeTimeLeft / FadeTime : 1 - FadeTimeLeft / FadeTime;
        ratio = Mathf.Clamp01(ratio);
        volume *= ratio;
        Source.volume = volume;
    }

    public void EnableLayer(bool fade = true) {
        if(!FadingOut) return;
        FadingOut = false;
        FadeTimeLeft = fade ? FadeTime : 0;
    }
    public void DisableLayer(bool fade = true) {
        if(FadingOut) return;
        FadingOut = true;
        FadeTimeLeft = fade ? FadeTime : 0;
    }
    public AudioSource GetSource() {
        return Source;
    }
}
