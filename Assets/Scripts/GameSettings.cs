public class GameSettings
{
    public GameMode GameMode;

    public int MaxDropSize;
    public int MinDropSize;

    public GameSettings(GameModifierSO modifiers) {
        GameMode = modifiers.Gamemode;
        LoadDropSizeModifier(modifiers.DropSizeModifier);
    }

    void LoadDropSizeModifier(DropSizeModifier modifier) {
        switch(modifier) {
            case DropSizeModifier.Default:
                MaxDropSize = 5;
                break;
            case DropSizeModifier.Tiny:
                MaxDropSize = 3;
                break;
            case DropSizeModifier.Large:
                MaxDropSize = 6;
                break;
            case DropSizeModifier.Chaos:
                MaxDropSize = 8;
                break;
        }
        MinDropSize = 0;
    }


}
