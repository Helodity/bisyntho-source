using UnityEngine;

public class FillLineAlert : MonoBehaviour
{
    [SerializeField] LineRenderer LineRenderer;
    [SerializeField] float PulseFrequency;
    float LastSafeTime = 0;
    void Start()
    {
        LastSafeTime = Time.unscaledTime;
        LineRenderer.positionCount = 2;
        LineRenderer.SetPosition(0, new Vector2(GameplayManager.Instance.MapXMin, GameplayManager.Instance.LoseY - 0.1f));
        LineRenderer.SetPosition(1, new Vector2(GameplayManager.Instance.MapXMax, GameplayManager.Instance.LoseY - 0.1f));
    }

    // Update is called once per frame
    void Update()
    {
        Color s_color = LineRenderer.startColor;
        Color e_color = LineRenderer.endColor;

        float newAlpha = Mathf.Sin((Time.unscaledTime - LastSafeTime) * PulseFrequency);
        if(GameplayManager.Instance.FruitsAboveHighFill() <= 0 && s_color.a < 0.1f) {
            LastSafeTime = Time.unscaledTime;
            newAlpha = 0;
        }
        s_color.a = newAlpha;
        LineRenderer.startColor = s_color;
        e_color.a = newAlpha;
        LineRenderer.endColor = e_color;
    }
}
