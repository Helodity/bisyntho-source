using UnityEngine;

public class SkinButtonCreator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] SkinSelectionBtn ButtonPrefab;
    [Header("Positioning")]
    [SerializeField] Vector2 TopLeft;
    [SerializeField] Vector2 Spacing;
    [SerializeField] Vector2Int ButtonCount;


    private void Start() {
        CreateButtons();
    }
    void CreateButtons() {
        int skinId = 0;
        for(int y = 0; y < ButtonCount.y; y++) {
            for(int x = 0; x < ButtonCount.x; x++) {
                if(SkinManager.Instance.TryGetSkin(skinId, out SkinPackSO skin)) {
                    SkinSelectionBtn btn = Instantiate(ButtonPrefab, transform);
                    RectTransform rectTransform = btn.GetComponent<RectTransform>();
                    rectTransform.localPosition = GetPosition(x, y);
                    btn.SetSkin(skin);
                }
                skinId++;
            }
        }
    }

    Vector2 GetPosition(int xId, int yId) {
        return new Vector2(TopLeft.x + Spacing.x * xId, TopLeft.y - Spacing.y * yId);
    }

}
