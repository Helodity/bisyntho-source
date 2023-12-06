using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ComboText : MonoBehaviour
{
    [SerializeField] Gradient ColorOverTime;
    [SerializeField] float Duration;
    [SerializeField] Vector2 MoveSpeed;
    [SerializeField] TMP_Text Textbox;

    bool Started = false;
    float TimeRemaining;

    void Update() {
        if(!Started) {
            Textbox.color = Color.clear;
            return;
        }

        TimeRemaining -= Time.deltaTime;
        float ratio = TimeRemaining / Duration;
        Textbox.color = ColorOverTime.Evaluate(1 - ratio);
        transform.position += (Vector3)MoveSpeed * Time.deltaTime;

        if(ratio <= 0)
            Destroy(gameObject);
    }

    public void Init(int combo, Vector2 pos) {
        Textbox.text = $"{combo}x!";
        transform.position = pos;
        TimeRemaining = Duration;
        Started = true;
    }
}
