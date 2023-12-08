using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameSettings CurrentGameSettings { get; private set; }

    public static GameManager Instance { get; private set; }
    void Awake()
    {
        if(Instance != null) {
            Destroy(this);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetGameSettings(GameSettings newGameSettings) {
        CurrentGameSettings = newGameSettings;
    }
    public void SetGameSettings(GameModifierSO newGameSettings) {
        GameSettings settings = new GameSettings(newGameSettings);
        CurrentGameSettings = settings;
    }
}
