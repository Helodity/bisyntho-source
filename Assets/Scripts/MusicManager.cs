using UnityEngine;

public class MusicManager : MonoBehaviour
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

    [Header("UI")]
    [SerializeField] VolumeSlider MasterVolumeSlider;
    [SerializeField] VolumeSlider MusicVolumeSlider;
    [SerializeField] VolumeSlider SFXVolumeSlider;

    public static MusicManager Instance;

    private void Awake() {
        Instance = this;
        Init();
    }

    private void OnDisable() {
        VolumeSlider.OnVolumeChange -= OnSliderChange;
        GameplayManager.OnDropPiece -= GameManager_OnDropPiece;
    }

    private void GameManager_OnDropPiece(int size) {
        LeadMusicLayer.EnableLayer(BassMusicLayer.GetSource());
    }
    private void Update() {
        SegmentTimer.Tick(Time.deltaTime);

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
        VolumeSlider.OnVolumeChange += OnSliderChange;
        GameplayManager.OnDropPiece += GameManager_OnDropPiece;
        LoadPlayerPrefs();

        BassMusicLayer.EnableLayer(null);
        SegmentTimer = new Timer(ReferenceClip.length, OnSegmentTimerEnd);
        SegmentTimer.SetLoop(true);
        SegmentTimer.StartTimer();
        OnSegmentTimerEnd();
    }

    void OnSegmentTimerEnd() {
        Debug.Log("timer end");
        OnMusicSegmentEnd?.Invoke();
    }

    void OnSliderChange(VolumeSlider slider) {
        UpdateVolume();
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
    void UpdateVolume() {
        float masterVolume = MasterVolumeSlider.GetTargetVolume();

        SoundEffectSource.volume = masterVolume * SFXVolumeSlider.GetTargetVolume();
    }

    public float GetBaseMusicVolume() {
       return MasterVolumeSlider.GetTargetVolume() * MusicVolumeSlider.GetTargetVolume();
    }

    public void LoadPlayerPrefs() {
        MasterVolumeSlider.Init(
            PlayerPrefs.GetFloat("master_volume", 0.5f), 
            PlayerPrefsWrapper.GetBool("master_muted")
        );
        MusicVolumeSlider.Init(
            PlayerPrefs.GetFloat("music_volume", 1), 
            PlayerPrefsWrapper.GetBool("music_muted")
        );
        SFXVolumeSlider.Init(
            PlayerPrefs.GetFloat("sfx_volume", 1), 
            PlayerPrefsWrapper.GetBool("sfx_muted")
        );
        UpdateVolume();
    }

    public void UpdatePlayerPrefs() {
        PlayerPrefs.SetFloat("master_volume", MasterVolumeSlider.UnmutedVolume);
        PlayerPrefsWrapper.SetBool("master_muted", MasterVolumeSlider.IsMuted);

        PlayerPrefs.SetFloat("music_volume", MusicVolumeSlider.UnmutedVolume);
        PlayerPrefsWrapper.SetBool("music_muted", MusicVolumeSlider.IsMuted);

        PlayerPrefs.SetFloat("sfx_volume", SFXVolumeSlider.UnmutedVolume);
        PlayerPrefsWrapper.SetBool("sfx_muted", SFXVolumeSlider.IsMuted);
    }

}

public enum SoundEffectTypes {
    Combo,
    Hold
}