//https://steamworks.github.io/steammanager/
#if !UNITY_ANDROID
using Steamworks;
using UnityEngine;
#endif

public class SteamManager : PersistentSingleton<SteamManager> {
#if !UNITY_ANDROID
    bool Initialized = false;

    public override void Awake() {
        base.Awake();
        //Sanity checks
        if(!Packsize.Test()) {
            Debug.LogError("[Steamworks.NET] Packsize Test returned false, the wrong version of Steamworks.NET is being run in this platform.", this);
        }

        if(!DllCheck.Test()) {
            Debug.LogError("[Steamworks.NET] DllCheck Test returned false, One or more of the Steamworks binaries seems to be the wrong version.", this);
        }

        //Start steam and reset if not running
        try {
            if(SteamAPI.RestartAppIfNecessary((AppId_t)2754560)) {
                Application.Quit();
                return;
            }
        } catch(System.DllNotFoundException e) {
            Debug.LogError("[Steamworks.NET] Could not load [lib]steam_api.dll/so/dylib. It's likely not in the correct location. Refer to the README for more details.\n" + e, this);

            Application.Quit();
            return;
        }

        Initialized = SteamAPI.Init();
        if(!Initialized) {
            Debug.LogError("[Steamworks.NET] SteamAPI_Init() failed. Refer to Valve's documentation or the comment above this line for more information.", this);
            return;
        }

        SteamInput.Init(false);
    }
    private void Start() {
        Fruit.OnFruitMerge += OnFruitMerge;
    }

    private void OnFruitMerge(Fruit m1) {
        if(!Initialized)
            return;      
        if(SteamUserStats.GetStat("total_merges", out int currentMerges)) {
            currentMerges++;
            SteamUserStats.SetStat("total_merges", currentMerges);
        }

        if(m1.GetSize() == 11) {
            if(SteamUserStats.GetStat("max_orbs_made", out int maxFruits)) {
                maxFruits++;
                SteamUserStats.SetStat("max_orbs_made", maxFruits);
            }

            if(GameManager.Instance.CurrentGameSettings.EnabledShapes.Count > 1) {
                if(SteamUserStats.GetAchievement("shapes_max", out bool shapesAchieved)) {
                    if(!shapesAchieved) {
                        SteamUserStats.SetAchievement("shapes_max");
                    }
                }
            }
        }

        if(SteamUserStats.GetStat("max_combo", out int maxCombo)) {
            //This runs before the combo is incremented.
            int curCombo = GameplayManager.Instance.Combo + 1;
            if(maxCombo < curCombo) {
                SteamUserStats.SetStat("max_combo", curCombo);
            }
        }

        SteamUserStats.StoreStats();
    }

    private void FixedUpdate() {
        if(!Initialized)
            return;
        SteamAPI.RunCallbacks();
    }

    private void OnDestroy() {
        if(!Initialized) {
            return;
        }
        SteamAPI.Shutdown();
    }
#endif
}