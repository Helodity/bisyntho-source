using UnityEngine;

public class DropFollower : MonoBehaviour
{
    private void Update() {
        if(GameplayManager.Instance.CurMenuState == PauseMenuState.Closed)
            transform.position = GameplayManager.Instance.GetDropPosition(GameplayManager.Instance.ToDrop.Data);
    }
}
