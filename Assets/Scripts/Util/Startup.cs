using UnityEngine;
using UnityEngine.SceneManagement;

public class Startup : MonoBehaviour
{
    private void Start() {
        VerifyResolution();
        SceneManager.LoadScene("MainMenu");
    }

    void VerifyResolution() {
        int width = Screen.height * 16 / 9;
        Screen.SetResolution(width, Screen.height, Screen.fullScreen);
    }
}
