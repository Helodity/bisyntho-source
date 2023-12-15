using System.Collections.Generic;
using UnityEngine;

public class SFXPlayer : PersistentSingleton<SFXPlayer>
{
    [SerializeField] AudioClip ComboSFX;
    [SerializeField] AudioClip HoldSFX;
    [SerializeField] AudioClip DropSFX;
    [SerializeField] AudioClip ClickSFX;

    List<AudioSource> SourceBank;

    private void Start() {
        SourceBank = new List<AudioSource>();
    }

    private void Update() {
        float volume = AudioData.GetTotalVolume(VolumeTypes.SFX);
        for(int i = 0; i < SourceBank.Count; i++) {
            SourceBank[i].volume = volume;
        }
    }
    public static void PlaySFX(SoundEffectTypes type, int data = 0) {
        Instance.Play(type, data);
    }
    void Play(SoundEffectTypes type, int data = 0) {
        AudioSource source = GetAvailableSource();
        switch(type) {
            case SoundEffectTypes.Combo:
                PlayComboSFX(source, data);
                break;
            case SoundEffectTypes.Hold:
                PlayHoldSFX(source);
                break;
            case SoundEffectTypes.Drop:
                PlayDropSFX(source);
                break;
            case SoundEffectTypes.ButtonClick:
                PlayButtonClickSFX(source);
                break;
        }
    }
    AudioSource GetAvailableSource() {
        for(int i = 0; i < SourceBank.Count; i++) {
            if(!SourceBank[i].isPlaying)
                return SourceBank[i];
        }
        AudioSource newSource = gameObject.AddComponent<AudioSource>();
        SourceBank.Add(newSource);
        return newSource;
    }
    void PlayComboSFX(AudioSource source, int combo) {
        source.pitch = 0.5f + combo * 0.5f;
        source.clip = ComboSFX;
        source.Play();
    }
    void PlayHoldSFX(AudioSource source) {
        source.pitch = 1;
        source.clip = HoldSFX;
        source.Play();
    }
    void PlayDropSFX(AudioSource source) {
        source.pitch = 1;
        source.clip = DropSFX;
        source.Play();
    }
    void PlayButtonClickSFX(AudioSource source) {
        source.pitch = 1;
        source.clip = ClickSFX;
        source.Play();
    }
}
