using System.Collections.Generic;
using UnityEngine;

public class SkinManager : PersistentSingleton<SkinManager> 
{
    [SerializeField] List<SkinPackSO> SkinList;

    public SkinPackSO CurrentSkinPack { get; private set; }

    private void Start() {
        SkinData.SetSkinUnlock(SkinList[0], true);
        int curSkinID = SkinData.GetEquippedSkinName();
        if(!TrySetSkin(curSkinID) || !SkinData.GetSkinUnlocked(CurrentSkinPack)) {
            SetSkin(SkinList[0]);
        }
    }
    public bool TryGetSkin(int skinID, out SkinPackSO skin) {
        for(int i = 0; i < SkinList.Count; i++) {
            if(SkinList[i].ID == skinID) {
                skin = SkinList[i];
                return true;
            }
        }
        skin = null;
        return false;
    }
    public void SetSkin(SkinPackSO skin) {
        if(SkinList == null) {
            Debug.LogError("Skin List not set!");
            return;
        }
        if(!SkinList.Contains(skin)) {
            Debug.LogError("Tried to set skin to one not in the dictionary");
            return;
        }
        CurrentSkinPack = skin;
        SkinData.SetEquippedSkin(skin);
    }

    bool TrySetSkin(int id) {
        foreach(var skin in SkinList) {
            if(skin.ID != id) continue;
            SetSkin(skin);
            return true;
        }
        return false;
    }

}
