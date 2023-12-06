using UnityEngine;

public class LockedUI : MonoBehaviour
{
    public int UnlockSize;
    [SerializeField] SpriteRenderer Renderer;

    private void Awake() {
        GameplayManager.OnDiscoverSize += TryUnlock;
        Renderer.enabled = true;
    }

    private void TryUnlock(int size) {
        if(UnlockSize != size) return;
        Renderer.enabled = false;
    }

    private void OnDisable() {
        GameplayManager.OnDiscoverSize -= TryUnlock;
    }
}
