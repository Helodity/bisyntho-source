using System.Collections.Generic;
using UnityEngine;

public class SkinPreview : MonoBehaviour
{
    [SerializeField] List<FruitPreview> Objects;
    [SerializeField] List<int> Sizes;

    public void SetSkin(SkinSettings skin) {
        for(int i = 0; i < Objects.Count && i < Sizes.Count; i++) {
            FruitData data = GameManager.Instance.GetFruitData(Sizes[i], skinpack: skin);
            Objects[i].SetData(data);
        }
    }
}
