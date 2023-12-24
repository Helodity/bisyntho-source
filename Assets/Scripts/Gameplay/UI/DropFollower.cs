using UnityEngine;

public class DropFollower : MonoBehaviour
{
    private void Update() {
        transform.position = GameplayManager.Instance.GetDropPosition(GameplayManager.Instance.ToDrop.Data);
    }
}
