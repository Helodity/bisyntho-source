using System;

public class Timer
{
    float Duration;
    float TimeRemaining;
    public bool IsRunning { get; private set; }
    public bool IsPaused { get; private set; }

    bool Loops;

    Action OnEnd;


    public Timer(float seconds, Action onEnd) {
        Duration = seconds;
        OnEnd = onEnd;
    }

    public void StartTimer(bool restartIfRunning = false) {
        if(IsPaused) IsPaused = false;
        if(IsRunning && !restartIfRunning) return;

        IsRunning = true;
        TimeRemaining = Duration;
    }

    public void StopTimer() {
        IsRunning = false;
        TimeRemaining = Duration;
    }

    public void PauseTimer() {
        IsPaused = true;
    }

    public void SetLoop(bool loop) {
        Loops = loop;
    }

    public void Tick(float deltaTime) {
        if(!IsRunning || IsPaused) return;
        TimeRemaining -= deltaTime;

        if(TimeRemaining <= 0) {
            OnEnd?.Invoke();
            if(!Loops) {
                IsRunning = false;
            } else {
                TimeRemaining = Duration;
            }
        }
    }
    public float GetTimeRemaining() {       
        return TimeRemaining;
    }

    public float GetTimeRatioRemaining() {
        return TimeRemaining / Duration;
    }
}
