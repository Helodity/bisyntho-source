using System.Collections.Generic;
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

    public int SelectedPage {get; private set;}
    List<GameObject> Pages;


    private void Start() {
        CreateButtons();
        SetPageActive(0);
    }
    void CreateButtons() {
        int totalCount = GetButtonCount();
        int pageCount = (int)Mathf.Ceil(totalCount / (float)(ButtonCount.y * ButtonCount.x));

        Pages = new List<GameObject>();
        for(int i = 0; i < pageCount; i++)
        {
            Pages.Add(Instantiate(new GameObject(), transform));
            for (int y = 0; y < ButtonCount.y; y++)
            {
                for (int x = 0; x < ButtonCount.x; x++)
                {
                    int absID = x + y * ButtonCount.x + i * (ButtonCount.x + ButtonCount.y);
                    if (ShouldCreateButtion(absID))
                    {
                        PurchasableButton<T> btn = Instantiate(ButtonPrefab, Pages[i].transform);
                        RectTransform rectTransform = btn.GetComponent<RectTransform>();
                        rectTransform.localPosition = GetPosition(x, y);
                        btn.SetContents(GetContents(absID));
                    }
                }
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

    protected abstract int GetButtonCount();


    public void ChangePage(int amt)
    {
        int newPage = SelectedPage + amt;

        if(newPage < 0)
        {
            newPage += Pages.Count;
        }
        if (newPage >= Pages.Count)
        {
            newPage -= Pages.Count;
        }

        SetPageActive(newPage);
    }

    void SetPageActive(int pageNumber)
    {
        for (int i = 0; i < Pages.Count; i++) {
            Pages[i].SetActive(pageNumber == i);
        }
        SelectedPage = pageNumber;
    }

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
