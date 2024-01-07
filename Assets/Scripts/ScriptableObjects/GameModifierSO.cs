using UnityEngine;

[CreateAssetMenu(fileName = "NewGameModifier", menuName = "ScriptableObjects/GameModifierSO", order = 1)]
public class GameModifierSO : ScriptableObject
{
    public GameMode Gamemode;

    public DropSizeModifier DropSizeModifier;
    public EnabledModifer HoldEnabledModifier;
    public EnabledModifer NextEnabledModifier;
    public ShapesEnabledModifier ShapesEnabledModifier;
    public BouncinessModifier BouncinessModifier;
    public MassModifier MassModifier;
    public EnabledModifer AutoDropModifier;
    public UnmergableFrequencyModifier UnmergableFrequencyModifier;
}