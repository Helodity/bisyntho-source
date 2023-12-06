

using UnityEngine;

public class GameplayMusicLayer : MonoBehaviour {
    [SerializeField] AudioSource Source;
    [SerializeField] AudioClip LayerClip;
    [SerializeField] float FadeTime; //Todo use

    bool CurrentlyPlaying;
    bool WantsToPlay;
    float TimeSinceLastChange;
    AudioSource Reference;

    private void Awake() {
        GameplayMusicManager.OnMusicSegmentEnd += OnSegmentEnd;
        Source.clip = LayerClip;
    }
    private void OnDisable() {
        GameplayMusicManager.OnMusicSegmentEnd += OnSegmentEnd;
    }

    private void Update() {

        //Set volume based on fade time and music settings
        float ratio = 1 - TimeSinceLastChange / FadeTime;

        Source.volume = AudioData.GetTotalVolume(VolumeTypes.Music);
    }

    void OnSegmentEnd() {
        if(WantsToPlay && !CurrentlyPlaying) {
            CurrentlyPlaying = true;
            Source.Play();
            if(Reference)
                Source.time = Reference.time;
        }
        if(!WantsToPlay && CurrentlyPlaying) {
            CurrentlyPlaying = false;
            Source.Stop();
        }
    }

    public void EnableLayer(AudioSource reference) {
        WantsToPlay = true;
        Reference = reference;
    }
    public void DisableLayer() {
        WantsToPlay = false;
    }
    public AudioSource GetSource() {
        return Source;
    }
}
