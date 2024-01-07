using System.Collections.Generic;
using UnityEngine;

public class CosmeticManager : PersistentSingleton<CosmeticManager> 
{
    public delegate void SkinChangeDelegate();
    public static event SkinChangeDelegate OnSkinUpdate;


    [SerializeField] List<SpritePackSO> SpriteList;
    [SerializeField] List<ColorPackSO> ColorList;
    public SkinSettings CurrentSkinSettings { get; private set; }
    public SpritePackSO GetCurrentSpritePack() {
        return CurrentSkinSettings.SpritePack;
    }
    public ColorPackSO GetCurrentColorPack() {
        return CurrentSkinSettings.ColorPack;
    }
    private void Start() {
        CurrentSkinSettings = new SkinSettings(SpriteList[0], ColorList[0]);
        LoadSpritePack();
        LoadColorPack();
    }

    void LoadColorPack() {
        CurrencyData.SetPurchasableUnlock(ColorList[0], true);
        TrySetColorPack(SkinData.GetSavedColorPack());
    }
    void LoadSpritePack() {
        CurrencyData.SetPurchasableUnlock(SpriteList[0], true);
        TrySetSpritePack(SkinData.GetSavedSpritePack());
    }

    public bool TryGetSpritePack(int skinID, out SpritePackSO skin) {
        if(skinID < SpriteList.Count) {
            skin = SpriteList[skinID];
            return true;
        }
        skin = null;
        return false;
    }
    public bool TryGetColorPack(int skinID, out ColorPackSO skin) {
        if(skinID < ColorList.Count) {
            skin = ColorList[skinID];
            return true;
        }
        skin = null;
        return false;
    }
    public void SetSpritePack(SpritePackSO pack) {
        if(SpriteList == null) {
            Debug.LogError("Skin List not set!");
            return;
        }
        if(!SpriteList.Contains(pack)) {
            Debug.LogError("Tried to set skin to one not in the dictionary");
            return;
        }
        CurrentSkinSettings.SpritePack = pack;
        SkinData.SetEquippedSkin(CurrentSkinSettings);
        OnSkinUpdate?.Invoke();
    }
    public void SetColorPack(ColorPackSO pack) {
        if(ColorList == null) {
            Debug.LogError("Skin List not set!");
            return;
        }
        if(!ColorList.Contains(pack)) {
            Debug.LogError("Tried to set skin to one not in the dictionary");
            return;
        }
        CurrentSkinSettings.ColorPack = pack;
        SkinData.SetEquippedSkin(CurrentSkinSettings);
        OnSkinUpdate?.Invoke();
    }

    bool TrySetSpritePack(string name) {
        foreach(var skin in SpriteList) {
            if(skin.Name != name) continue;
            SetSpritePack(skin);
            return true;
        }
        return false;
    }
    bool TrySetColorPack(string name) {
        foreach(var skin in ColorList) {
            if(skin.Name != name) continue;
            SetColorPack(skin);
            return true;
        }
        return false;
    }
}
