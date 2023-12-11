using System.Collections.Generic;

public class GameSettings
{
    public GameMode GameMode;

    public int MaxDropSize;
    public int MinDropSize;
    public bool NextPreviewEnabled;
    public bool HoldEnabled;
    public BouncinessModifier BouncinessModifier;
    public MassModifier MassModifier;
    public bool AutoDrop;
    public float UnblockableDropChance;

    public List<FruitShape> EnabledShapes;
    public GameSettings(GameModifierSO modifiers) {
        GameMode = modifiers.Gamemode;
        LoadDropSizeModifier(modifiers.DropSizeModifier);
        LoadEnabledShapesModifier(modifiers.ShapesEnabledModifier);
        LoadUnblockableChanceModifier(modifiers.UnblockableFrequencyModifier);
        NextPreviewEnabled = modifiers.NextEnabledModifier == NextEnabledModifier.Enabled;
        HoldEnabled = modifiers.HoldEnabledModifier == HoldEnabledModifier.Enabled;
        BouncinessModifier = modifiers.BouncinessModifier;
        MassModifier = modifiers.MassModifier;
        AutoDrop = modifiers.AutoDropModifier == AutoDropModifier.Enabled;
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
    void LoadEnabledShapesModifier(ShapesEnabledModifier modifier) { 
        EnabledShapes = new List<FruitShape>();
        if(modifier.HasFlag(ShapesEnabledModifier.Circle))
            EnabledShapes.Add(FruitShape.Circle);
        if(modifier.HasFlag(ShapesEnabledModifier.Square))
            EnabledShapes.Add(FruitShape.Square);
        if(modifier.HasFlag(ShapesEnabledModifier.Triangle))
            EnabledShapes.Add(FruitShape.Triangle);
    }
    void LoadUnblockableChanceModifier(UnblockableFrequencyModifier modifier) {
        switch(modifier) {
            case UnblockableFrequencyModifier.None:
                UnblockableDropChance = 0;
                break;
            case UnblockableFrequencyModifier.Rare:
                UnblockableDropChance = 0.1f;
                break;
            case UnblockableFrequencyModifier.Uncommon:
                UnblockableDropChance = 0.25f;
                break;
            case UnblockableFrequencyModifier.Common:
                UnblockableDropChance = 0.5f;
                break;
            case UnblockableFrequencyModifier.Overkill:
                UnblockableDropChance = 0.66f;
                break;
        }
    }
}
