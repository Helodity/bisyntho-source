using TMPro;
using UnityEngine;

public class SkinSelectionBtn : MonoBehaviour
{
    [SerializeField] SkinPackSO Skin;
    [SerializeField] TMP_Text SelectedText;
    [SerializeField] SkinPreview Preview;
    private void Start() {
        Preview.SetSkin(Skin);
    }


    private void Update() {
        bool skinEquipped = SkinManager.Instance.CurrentSkinPack == Skin;
        SelectedText.gameObject.SetActive(skinEquipped);
    }

    public void OnSelectSkin() {
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
        SkinManager.Instance.SetSkin(Skin);
    }
}
