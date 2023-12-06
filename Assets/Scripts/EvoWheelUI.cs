using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EvoWheelUI : MonoBehaviour
{
    [SerializeField] EvoWheelElement ElementPrefab;
    [SerializeField] int SizesToShow;
    [SerializeField] float Radius;
    [SerializeField] float StartingScale;
    [SerializeField] float EndingScale;
    [SerializeField] float StartingAngle;
    [SerializeField] float EndingAngle;
    [SerializeField] AnimationCurve AngleCurve;

    private void Start() {
        if(!ElementPrefab)
            return;

        for(int i = 0; i < SizesToShow; i++) {
            EvoWheelElement ele = Instantiate(ElementPrefab, transform);

            ele.transform.localPosition = GetPosition(i);
            ele.transform.localScale = Vector2.one * GetScale(i);
            ele.Setup(i);
        }
    }

    Vector2 GetPosition(int idx) {
        if(idx < 0 || idx >= SizesToShow)
            return Vector2.zero;

        float angle = StartingAngle + (EndingAngle - StartingAngle) * GetRatio(idx);

        return new Vector2(Mathf.Cos(angle) * Radius, Mathf.Sin(angle) * Radius);
    }
    float GetScale(int idx) {
        if(idx < 0 || idx >= SizesToShow)
            return 1;

        return StartingScale + (EndingScale - StartingScale) * GetRatio(idx);
    }

    float GetRatio(int idx) {
        return AngleCurve.Evaluate((float)idx / (SizesToShow - 1));
    }


    private void OnDrawGizmos() {
        for(int i = 0; i < SizesToShow; i++) {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere((Vector2)transform.position + GetPosition(i), GetScale(i) / 2);
        }
    }
}
