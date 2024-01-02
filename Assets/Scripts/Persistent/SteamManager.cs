using Steamworks;
using UnityEngine;
//https://steamworks.github.io/steammanager/
public class SteamManager : PersistentSingleton<SteamManager> {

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
        if(!Initialized)
            return;
        Fruit.OnFruitMerge += OnFruitMerge;
    }

    private void Update() {
        if(!Initialized) return;
    }

    private void OnFruitMerge(Fruit m1) {
        if(!Initialized)
            return;

        if(SteamUserStats.GetStat("total_merges", out int currentMerges)) {
            currentMerges++;
            SteamUserStats.SetStat("total_merges", currentMerges);
            SteamUserStats.StoreStats();
        }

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

}