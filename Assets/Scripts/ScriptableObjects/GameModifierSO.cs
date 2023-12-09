using UnityEngine;

[CreateAssetMenu(fileName = "NewGameModifier", menuName = "ScriptableObjects/GameModifierSO", order = 1)]
public class GameModifierSO : ScriptableObject
{
    public GameMode Gamemode;

    public DropSizeModifier DropSizeModifier;
    public HoldEnabledModifier HoldEnabledModifier;
}

public enum DropSizeModifier {
    Default,
    Tiny,
    Large,
    Chaos
}
public enum HoldEnabledModifier {
    Enabled,
    Disabled,
}