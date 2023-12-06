using UnityEngine;

public class MainMenuMusic : MonoBehaviour
{
    [SerializeField] AudioSource Source;

    private void Update() {
        Source.volume = AudioData.GetTotalVolume(VolumeTypes.Music);
    }

}
