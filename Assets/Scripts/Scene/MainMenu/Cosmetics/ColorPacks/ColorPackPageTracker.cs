using UnityEngine;

public class ColorPackPageTracker : StatTracker {
    [SerializeField] ColorPackButtonCreator buttonCreator;

    protected override int GetTargetValue() {
        return buttonCreator.SelectedPage + 1;
    }
}
