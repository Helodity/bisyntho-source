using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoldUI : MonoBehaviour
{
    public FruitPreview PreviewObject;
    public Sprite NoHoldSprite;
    void Update() {
        if(GameplayManager.Instance.HeldFruit == null) {
            return;
        }
        PreviewObject.SetData(GameplayManager.Instance.HeldFruit);
    }
}
