using UnityEngine;
using UnityEngine.SceneManagement;

public class FadeManager : PersistentSingleton<FadeManager>
{
    [SerializeField] float FadeDuration;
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

    public void StartFadeIn() {
        FadingOut = false;
        if(FadeTimer != null)
            FadeTimer.StopTimer();
        FadeTimer = new Timer(FadeDuration, null);
        FadeTimer.StartTimer();
    }
    public void StartFadeOut() {
        FadingOut = true;
        if(FadeTimer != null)
            FadeTimer.StopTimer();
        FadeTimer = new Timer(FadeDuration, null);
        FadeTimer.StartTimer();
    }
    public void FadeToScene(string sceneName) {
        StartFadeOut();
        if(FadeTimer != null)
            FadeTimer.StopTimer();
        FadeTimer = new Timer(FadeDuration, () => {
            SceneManager.LoadScene(sceneName);
        });
        FadeTimer.StartTimer();
    }
}
