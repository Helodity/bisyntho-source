using UnityEngine;

public class DropFollower : MonoBehaviour
{
    private void Update() {
        transform.position = GameplayManager.Instance.ToDrop.transform.position;
    }
}
