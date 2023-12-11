using UnityEngine;
using UnityEngine.SceneManagement;

public class FadeManager : PersistentSingleton<FadeManager>
{
    [SerializeField] float DefaultFadeDuration;
    Timer FadeTimer;
    [SerializeField] CanvasGroup FadeOverlay;
    bool FadingOut;

    private void Update() {
        if(FadeTimer == null) {
            return;
        }
        FadeTimer.Tick(Time.unscaledDeltaTime);

        float ratio = FadeTimer.GetTimeRatioRemaining();
     
        FadeOverlay.alpha = FadingOut ? 1 - ratio : ratio;
        FadeOverlay.interactable = FadeOverlay.alpha > 0.1f;
        FadeOverlay.blocksRaycasts = FadeOverlay.alpha > 0.1f;
    }
    public void StartFadeIn(float duration = -1) {
        if(duration == -1)
            duration = DefaultFadeDuration;
        FadingOut = false;
        if(FadeTimer != null)
            FadeTimer.StopTimer();
        FadeTimer = new Timer(duration, null);
        FadeTimer.StartTimer();
    }
    public void StartFadeOut(float duration = -1) {
        if(duration == -1)
            duration = DefaultFadeDuration;
        FadingOut = true;
        if(FadeTimer != null)
            FadeTimer.StopTimer();
        FadeTimer = new Timer(duration, null);
        FadeTimer.StartTimer();
    }
    public void FadeToScene(string sceneName, float duration = -1) {
        StartFadeOut(duration);
        if(FadeTimer != null)
            FadeTimer.StopTimer();
        FadeTimer = new Timer(DefaultFadeDuration, () => {
            SceneManager.LoadScene(sceneName);
            Time.timeScale = 1;
        });
        FadeTimer.StartTimer();
    }
}
