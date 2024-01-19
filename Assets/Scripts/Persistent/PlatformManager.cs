using UnityEngine;

public class PlatformManager : PersistentSingleton<PlatformManager>
{
    [SerializeField] PlatformType platformType;

    [SerializeField] SteamManager Steam;


    public override void Awake() {
        base.Awake();
        if(Application.isEditor)
            platformType = PlatformType.Standalone;
        switch (platformType) {
            case PlatformType.Steam:
                Steam.gameObject.SetActive(true); 
                break;
            case PlatformType.Playstore:
                //Steam.gameObject.SetActive(true);
                break;
        }

    }
}
public enum PlatformType {
    Standalone,
    Steam,
    Playstore
}
