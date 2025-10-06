using UnityEngine;

public abstract class PurchasableButtonCreator<T> : MonoBehaviour where T : PurchasableSO
{
    [Header("References")]
    [SerializeField] protected PurchasableButton<T> ButtonPrefab;
    [SerializeField] private Canvas CanvasTransform;
    [Header("Positioning")]
    [SerializeField] protected Vector2 TopLeft;
    [SerializeField] protected Vector2 Spacing;
    [SerializeField] protected Vector2Int ButtonCount;

    private void Start() {
        CreateButtons();
    }
    void CreateButtons() {
        int btnID = 0;
        for(int y = 0; y < ButtonCount.y; y++) {
            for(int x = 0; x < ButtonCount.x; x++) {
                int absID = GetAbsoluteID(x, y);
                if(ShouldCreateButtion(absID)) {
                    PurchasableButton<T> btn = Instantiate(ButtonPrefab, transform);
                    RectTransform rectTransform = btn.GetComponent<RectTransform>();
                    rectTransform.localPosition = GetPosition(x, y);
                    btn.SetContents(GetContents(absID));
                }
                btnID++;
            }
        }
    }
    protected Vector2 GetPosition(int xId, int yId) {
        return new Vector2(TopLeft.x + Spacing.x * xId, TopLeft.y - Spacing.y * yId);
    }

    protected int GetAbsoluteID(int xId, int yId) {
        return xId + yId * ButtonCount.x;
    }
    protected abstract T GetContents(int id);
    protected abstract bool ShouldCreateButtion(int id);


    private void OnDrawGizmosSelected()
    {
        if (!CanvasTransform)
        {
            return;
        }

        Gizmos.color = Color.green;
        Gizmos.matrix = CanvasTransform.transform.localToWorldMatrix;
        for (int y = 0; y < ButtonCount.y; y++)
        {
            for (int x = 0; x < ButtonCount.x; x++)
            {
                Gizmos.DrawWireCube(transform.localPosition + (Vector3)GetPosition(x, y), Vector3.one * 150);
            }
        }
        Gizmos.matrix = Matrix4x4.identity;
    }


}
