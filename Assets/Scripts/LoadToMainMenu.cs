using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadToMainMenu : MonoBehaviour
{
    private void Start() {
        SceneManager.LoadScene("MainMenu");
    }
}
