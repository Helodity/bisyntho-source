using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PulsateScale : MonoBehaviour
{
    Vector3 BaseScale;
    [SerializeField] float Amplitude;
    [SerializeField] float Frequency;

    private void Awake() {
        BaseScale = transform.localScale;
    }
    private void Update() {
        transform.localScale = BaseScale + Vector3.one * (Mathf.Sin(Time.time * Frequency) * Amplitude);
    }

}
