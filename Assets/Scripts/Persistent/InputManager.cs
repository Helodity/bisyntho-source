using UnityEngine.InputSystem;

public class InputManager : PersistentSingleton<InputManager>
{
    public PlayerInput CurrentInputSystem { get; private set; }

    public override void Awake() {
        base.Awake();
        CurrentInputSystem = GetComponent<PlayerInput>();
    }
}
