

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
        MusicManager.OnMusicSegmentEnd += OnSegmentEnd;
        Source.clip = LayerClip;
    }
    private void OnDisable() {
        MusicManager.OnMusicSegmentEnd += OnSegmentEnd;
    }

    private void Update() {

        //Set volume based on fade time and music settings
        float ratio = 1 - TimeSinceLastChange / FadeTime;

        Source.volume = MusicManager.Instance.GetBaseMusicVolume();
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
