using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{

    private void Start() {
        FadeManager.Instance.StartFadeIn();
    }
    public void OnPlayButtonPress() {
        FadeManager.Instance.FadeToScene("Gameplay");
    }
}
