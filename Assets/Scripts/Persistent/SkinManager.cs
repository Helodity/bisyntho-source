using System.Collections.Generic;
using UnityEngine;

public class SkinManager : PersistentSingleton<SkinManager> 
{
    [SerializeField] List<SkinPackSO> SkinDictionary;
    public SkinPackSO CurrentSkinPack { get; private set; }

    private void Start() {
        SkinData.SetSkinUnlock(SkinDictionary[0], true);
        int curSkinID = SkinData.GetEquippedSkinName();
        if(!TrySetSkin(curSkinID) || !SkinData.GetSkinUnlocked(CurrentSkinPack)) {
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

    bool TrySetSkin(int id) {
        foreach(var skin in SkinDictionary) {
            if(skin.ID != id) continue;
            SetSkin(skin);
            return true;
        }
        return false;
    }

}
