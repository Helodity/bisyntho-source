using UnityEngine;

[CreateAssetMenu(fileName = "NewGameModifier", menuName = "ScriptableObjects/GameModifierSO", order = 1)]
public class GameModifierSO : ScriptableObject
{
    public GameMode Gamemode;

    public DropSizeModifier DropSizeModifier;
    public HoldEnabledModifier HoldEnabledModifier;
    public NextEnabledModifier NextEnabledModifier;
    public ShapesEnabledModifier ShapesEnabledModifier;
    public BouncinessModifier BouncinessModifier;
    public MassModifier MassModifier;
    public AutoDropModifier AutoDropModifier;
    public UnblockableFrequencyModifier UnblockableFrequencyModifier;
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
public enum NextEnabledModifier {
    Enabled,
    Disabled,
}
public enum BouncinessModifier {
    Default,
    Low,
    High,
}
[System.Flags]
public enum ShapesEnabledModifier {
    Circle,
    Square,
    Triangle
}

public enum MassModifier {
    Default,
    Light,
    Heavy,
    Immovable
}

public enum AutoDropModifier {
    Enabled,
    Disabled
}
public enum UnblockableFrequencyModifier {
    None,
    Rare,
    Uncommon,
    Common,
    Overkill
}