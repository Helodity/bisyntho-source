using TMPro;
using UnityEngine;

public class VersionText : MonoBehaviour
{
    TMP_Text text;
    void Start()
    {
        text = GetComponent<TMP_Text>();
        text.text = "v" + Application.version;
    }
}
