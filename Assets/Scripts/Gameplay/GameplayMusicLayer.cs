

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
        if(FadingOut) {
            FadeTimeLeft -= Time.unscaledDeltaTime;
        }
        else
        {
            FadeTimeLeft += Time.unscaledDeltaTime;
        }
        FadeTimeLeft = Mathf.Clamp(FadeTimeLeft, 0, FadeTime);
        float volume = AudioData.GetTotalVolume(VolumeTypes.Music);
        float ratio = FadeTimeLeft / FadeTime;
        volume *= ratio;
        Source.volume = volume;
    }

    public void EnableLayer(bool fade = true) {
        if(!FadingOut) return;
        FadingOut = false;
        if(!fade) {
            FadeTimeLeft = FadeTime;
        }
    }
    public void DisableLayer(bool fade = true) {
        if(FadingOut) return;
        FadingOut = true;
        if(!fade) {
            FadeTimeLeft = 0;
        }
    }
    public AudioSource GetSource() {
        return Source;
    }
}
