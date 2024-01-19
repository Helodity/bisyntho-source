using UnityEngine.InputSystem;

public class InputManager : PersistentSingleton<InputManager>
{
    PlayerInput m_CurrentInputSystem;

    public static PlayerInput CurrentInputSystem { 
        get {
            return Instance.m_CurrentInputSystem;
        }
    }

    public override void Awake() {
        base.Awake();
        m_CurrentInputSystem = GetComponent<PlayerInput>();
    }

    public static InputMode GetInputMode(PlayerInput playerInput) {
        switch(playerInput.currentControlScheme) {
            case "Keyboard":
                return InputMode.Keyboard;
            case "PS":
                return InputMode.DualShock;
            case "XInput":
                return InputMode.XInput;
            case "Mouse":
                return InputMode.Mouse;
            case "Touch":
                return InputMode.Touch;
            default:
                return InputMode.XInput;
        }
    }

    public static InputMode GetCurrentInputMode() {
        return GetInputMode(CurrentInputSystem);
    }


    public bool IsGamepad() {
        return GetCurrentInputMode() != InputMode.Mouse && GetCurrentInputMode() != InputMode.Touch;
    }
}
