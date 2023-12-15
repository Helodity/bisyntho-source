using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MultiTintButton : Button
{
    [SerializeField] List<Graphic> ExtraTints = new List<Graphic>();

    protected override void DoStateTransition(SelectionState state, bool instant) {
        base.DoStateTransition(state, instant);

        if(!gameObject.activeInHierarchy || ExtraTints == null)
            return;

        Color tintColor;

        switch(state) {
            case SelectionState.Normal:
                tintColor = colors.normalColor;
                break;
            case SelectionState.Highlighted:
                tintColor = colors.highlightedColor;
                break;
            case SelectionState.Pressed:
                tintColor = colors.pressedColor;
                break;
            case SelectionState.Selected:
                tintColor = colors.selectedColor;
                break;
            case SelectionState.Disabled:
                tintColor = colors.disabledColor;
                break;
            default:
                tintColor = Color.black;
                break;
        }

        if(transition == Transition.ColorTint) {
            for(int i = 0; i < ExtraTints.Count; i++) {
                ExtraTints[i].CrossFadeColor(tintColor, instant ? 0f : colors.fadeDuration, true, true);
            }
        }
    }
}
