using UnityEngine;

public class DropFollower : MonoBehaviour
{
    private void Update() {
        if(GameplayManager.Instance.CurMenuState == GameplayMenuState.Closed)
            transform.position = GameplayManager.Instance.GetDropPosition(GameplayManager.Instance.ToDrop.Data);
    }
}
