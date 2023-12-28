using UnityEngine;

public class NoDropZone : MonoBehaviour
{
    [SerializeField] Vector2 TopLeft;
    [SerializeField] Vector2 BottomRight;
    public bool PointInRange(Vector2 pos) {
        Debug.Log(pos);
        pos -= (Vector2)transform.position;
        return pos.y > BottomRight.y &&
           pos.y < TopLeft.y &&
           pos.x > BottomRight.x &&
           pos.x < TopLeft.x;
    }

    private void OnDrawGizmos() {
        Vector2 center = (Vector2)transform.position + (TopLeft + BottomRight) / 2;
        Vector2 size = TopLeft - BottomRight;
        Gizmos.DrawWireCube(center, size);
    }

}
