using UnityEngine;

public class SFXPlayer : MonoBehaviour
{
    [SerializeField] AudioSource Source;
    [SerializeField] AudioClip ComboSFX;
    [SerializeField] AudioClip HoldSFX;
    [SerializeField] AudioClip DropSFX;
    [SerializeField] AudioClip ClickSFX;

    static SFXPlayer Instance;
    public void Awake() {
        if(Instance != null) {
            Destroy(this);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update() {
        Source.volume = AudioData.GetTotalVolume(VolumeTypes.SFX);
    }

    public static void PlaySFX(SoundEffectTypes type, int data = 0) {

        switch(type) {
            case SoundEffectTypes.Combo:
                Instance.PlayComboSFX(data);
                break;
            case SoundEffectTypes.Hold:
                Instance.PlayHoldSFX();
                break;
            case SoundEffectTypes.Drop:
                Instance.PlayDropSFX();
                break;
            case SoundEffectTypes.ButtonClick:
                Instance.PlayButtonClickSFX();
                break;
        }
    }
    void PlayComboSFX(int combo) {
        Source.pitch = 0.5f + combo * 0.5f;
        Source.clip = ComboSFX;
        Source.Play();
    }
    void PlayHoldSFX() {
        Source.pitch = 1;
        Source.clip = HoldSFX;
        Source.Play();
    }
    void PlayDropSFX() {
        Source.pitch = 1;
        Source.clip = DropSFX;
        Source.Play();
    }
    void PlayButtonClickSFX() {
        Source.pitch = 1;
        Source.clip = ClickSFX;
        Source.Play();
    }
}
public enum SoundEffectTypes {
    Combo,
    Hold,
    Drop,
    ButtonClick
}
