using UnityEngine;

public class GameplayMusicManager : MonoBehaviour
{
    public delegate void MusicLoopDelegate();
    public static event MusicLoopDelegate OnMusicSegmentEnd;

    [Header("Music")]
    [SerializeField] AudioClip ReferenceClip;
    [SerializeField] GameplayMusicLayer BassMusicLayer;
    [SerializeField] GameplayMusicLayer LeadMusicLayer;
    [SerializeField] GameplayMusicLayer PercussionMusicLayer;
    [SerializeField] GameplayMusicLayer AlarmMusicLayer;
    Timer SegmentTimer;

    [Header("SFX")]
    [SerializeField] AudioSource SoundEffectSource;
    [SerializeField] AudioClip ComboSFX;
    [SerializeField] AudioClip HoldSFX;

    private void Awake() {
        GameplayManager.OnDropPiece += GameManager_OnDropPiece;
    }

    private void Start() {
        Init();
    }

    private void OnDisable() {
        GameplayManager.OnDropPiece -= GameManager_OnDropPiece;
    }

    private void GameManager_OnDropPiece(int size) {
        LeadMusicLayer.EnableLayer(BassMusicLayer.GetSource());
    }
    private void Update() {
        SegmentTimer.Tick(Time.unscaledDeltaTime);

        SoundEffectSource.volume = AudioData.GetTotalVolume(VolumeTypes.SFX);


        if(GameplayManager.Instance.FruitsAboveMediumFill() > 0) {
            PercussionMusicLayer.EnableLayer(BassMusicLayer.GetSource());
        } else {
            PercussionMusicLayer.DisableLayer();
        }
        if(GameplayManager.Instance.FruitsAboveHighFill() > 0) {
            AlarmMusicLayer.EnableLayer(BassMusicLayer.GetSource());
        } else {
            AlarmMusicLayer.DisableLayer();
        }

    }
    void Init() {
        BassMusicLayer.EnableLayer(null);
        SegmentTimer = new Timer(ReferenceClip.length, OnSegmentTimerEnd);
        SegmentTimer.SetLoop(true);
        SegmentTimer.StartTimer();
        OnSegmentTimerEnd();
    }

    void OnSegmentTimerEnd() {
        OnMusicSegmentEnd?.Invoke();
    }
    public void PlaySFX(SoundEffectTypes type, int data = 0) {

        switch(type) {
            case SoundEffectTypes.Combo:
                PlayComboSFX(data); 
            break;

            case SoundEffectTypes.Hold:
                PlayHoldSFX();
            break;
        }
    }
    //Todo: priority system or smth
    void PlayComboSFX(int combo) {
        SoundEffectSource.pitch = 0.5f + combo * 0.5f;
        SoundEffectSource.clip = ComboSFX;
        SoundEffectSource.Play();
    }
    void PlayHoldSFX() {
        SoundEffectSource.pitch = 1;
        SoundEffectSource.clip = HoldSFX;
        SoundEffectSource.Play();
    }
}

public enum SoundEffectTypes {
    Combo,
    Hold
}