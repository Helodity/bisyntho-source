using UnityEngine;

public class SpritePackPageTracker : StatTracker {
    [SerializeField] SpritePackButtonCreator buttonCreator;

    protected override int GetTargetValue() {
        return buttonCreator.SelectedPage + 1;
    }
}
