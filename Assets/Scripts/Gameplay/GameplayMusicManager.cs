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

    private void Start() {
        BassMusicLayer.EnableLayer();
        SegmentTimer = new Timer(ReferenceClip.length, OnSegmentTimerEnd);
        SegmentTimer.SetLoop(true);
        SegmentTimer.StartTimer();
        OnSegmentTimerEnd();
    }

    private void Update() {
        SegmentTimer.Tick(Time.unscaledDeltaTime);
        UpdateLayers();
    }

    void UpdateLayers() {
        if(GameplayManager.Instance.Score > 0) {
            LeadMusicLayer.EnableLayer();
        }

        if(GameplayManager.Instance.FruitsAboveMediumFill() > 0) {
            PercussionMusicLayer.EnableLayer();
        } else {
            PercussionMusicLayer.DisableLayer();
        }
        if(GameplayManager.Instance.FruitsAboveHighFill() > 0) {
            AlarmMusicLayer.EnableLayer();
        } else {
            AlarmMusicLayer.DisableLayer();
        }
    }

    void OnSegmentTimerEnd() {
        OnMusicSegmentEnd?.Invoke();
    }
}

public enum MusicLayers {
    Bass,
    Lead,
    Percussion,
    Alarm
}