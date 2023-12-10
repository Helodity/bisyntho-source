using UnityEngine;

public class PersistentSingleton<T> : MonoBehaviour where T: Component
{
    public static T Instance { get; private set; }

    public virtual void Awake() {
        if(Instance == null) {
            Instance = this as T;
            DontDestroyOnLoad(gameObject);
        } else {
            Debug.LogError($"Multiple {typeof(T)} found!");
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
    }
}
