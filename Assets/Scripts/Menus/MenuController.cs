using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    List<MenuTab> MenuTabs;
    MenuTab SelectedTab;
    GameObject LastInteractedSelectable;

    private void Awake() {
        MenuTabs = new List<MenuTab>();
        SetControlScheme(InputManager.GetCurrentInputMode());
    }
    public void Update() {
        if(EventSystem.current.currentSelectedGameObject)
            LastInteractedSelectable = EventSystem.current.currentSelectedGameObject;

        for(int i = 0; i < MenuTabs.Count; i++) {
            for(int j = 0; j < MenuTabs[i].Selectables.Count; j++) {
                if(MenuTabs[i].Selectables[j].gameObject == LastInteractedSelectable)
                    SelectedTab = MenuTabs[i];
            }
        }
    }
    private void OnEnable() {
        InputManager.CurrentInputSystem.onControlsChanged += OnControlsChanged;
        EnableInput();
    }
    private void OnDisable() {
        InputManager.CurrentInputSystem.onControlsChanged -= OnControlsChanged;
        DisableInput();
    }
    public void RegisterTab(MenuTab tab) {
        if(MenuTabs.Contains(tab))
            return;
        MenuTabs.Add(tab);
    }

    public void RegisterTabs(List<MenuTab> tabs) {
        for(int i = 0; i < tabs.Count; i++) {
            RegisterTab(tabs[i]);
        }
    }

    public void SelectTab(MenuTab tab) {
        for(int i = 0; i < MenuTabs.Count; i++) {
            bool enabled = false;
            if(MenuTabs[i] == tab) { 
                enabled = true;
                SelectedTab = tab;
            }
            if(enabled) {
                Selectable newSelected = MenuTabs[i].Selectables.FirstOrDefault();
                if(newSelected) {
                    LastInteractedSelectable = newSelected.gameObject;
                    if(InputManager.Instance.IsGamepad()) {
                        EventSystem.current.SetSelectedGameObject(newSelected.gameObject);
                    } 
                }
            }
        }
    }
    public void EnableInput() {
        if(!InputManager.CurrentInputSystem)
            return;
        InputActionMap map = InputManager.CurrentInputSystem.actions.FindActionMap("UI");
        map.FindAction("Cancel").performed += OnInputCancel;
    }

    public void DisableInput() {
        if(!InputManager.CurrentInputSystem)
            return;
        InputActionMap map = InputManager.CurrentInputSystem.actions.FindActionMap("UI");
        map.FindAction("Cancel").performed -= OnInputCancel;
    }

    private void OnInputCancel(InputAction.CallbackContext context) {
        if(!SelectedTab || !SelectedTab.BackButton) {
            return;
        }
        Button BackBtn = SelectedTab.BackButton;

        if(LastInteractedSelectable == BackBtn.gameObject) {
            BackBtn.OnSubmit(new BaseEventData(EventSystem.current));
            return;
        }

        LastInteractedSelectable = BackBtn.gameObject;
        if(InputManager.Instance.IsGamepad()) {
            EventSystem.current.SetSelectedGameObject(BackBtn.gameObject);
        }
    }

    public void OnControlsChanged(PlayerInput input) {
        SetControlScheme(InputManager.GetInputMode(input));
    }

    void SetControlScheme(InputMode scheme) {
        if(scheme == InputMode.Mouse) {
            EventSystem.current.SetSelectedGameObject(null);
        } else {
            EventSystem.current.SetSelectedGameObject(LastInteractedSelectable);
        }
    }

}
