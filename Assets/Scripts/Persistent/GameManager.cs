public class GameManager : PersistentSingleton<GameManager> {
    public GameSettings CurrentGameSettings { get; private set; }

    public void SetGameSettings(GameSettings newGameSettings) {
        CurrentGameSettings = newGameSettings;
    }
    public void SetGameSettings(GameModifierSO newGameSettings) {
        GameSettings settings = new GameSettings(newGameSettings);
        CurrentGameSettings = settings;
    }
}
