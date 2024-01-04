using System.Collections.Generic;
using UnityEngine;

public class SkinManager : PersistentSingleton<SkinManager> 
{
    [SerializeField] List<SkinPackSO> SkinDictionary;
    public SkinPackSO CurrentSkinPack { get; private set; }

    private void Start() {
        string savedSkin = SkinData.GetEquippedSkinName();
        if(!TrySetSkin(savedSkin)) {
            SetSkin(SkinDictionary[0]);
        }
    }

    public void SetSkin(SkinPackSO skin) {
        if(SkinDictionary == null) {
            Debug.LogError("Skin Dictionary not set!");
            return;
        }
        if(!SkinDictionary.Contains(skin)) {
            Debug.LogError("Tried to set skin to one not in the dictionary");
            return;
        }
        CurrentSkinPack = skin;
        SkinData.SetEquippedSkin(skin);
    }

    bool TrySetSkin(string name) {
        foreach(var skin in SkinDictionary) {
            if(skin.name != name) continue; 
            CurrentSkinPack = skin;
            return true;
        }
        return false;
    }

}
