using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoldUI : MonoBehaviour
{
    public FruitPreview PreviewObject;
    public Sprite NoHoldSprite;
    void Update() {
        if(GameplayManager.Instance.HeldSize == -1) {
            return;
        }
        PreviewObject.SetData(GameplayManager.Instance.HeldSize);
    }
}
