using UnityEngine;

public class FillLineAlert : MonoBehaviour
{
    [SerializeField] LineRenderer LineRenderer;
    [SerializeField] float PulseFrequency;
    void Start()
    {
        LineRenderer.positionCount = 2;
        LineRenderer.SetPosition(0, new Vector2(GameplayManager.Instance.MapXMin, GameplayManager.Instance.LoseY));
        LineRenderer.SetPosition(1, new Vector2(GameplayManager.Instance.MapXMax, GameplayManager.Instance.LoseY));
    }

    // Update is called once per frame
    void Update()
    {
        float newAlpha = 0;
        if(GameplayManager.Instance.FruitsAboveHighFill() > 0) {
            newAlpha = Mathf.Sin(Time.unscaledTime * PulseFrequency);
        }

        Color s_color = LineRenderer.startColor;
        s_color.a = newAlpha;
        LineRenderer.startColor = s_color;
        Color e_color = LineRenderer.endColor;
        e_color.a = newAlpha;
        LineRenderer.endColor = e_color;
    }
}
