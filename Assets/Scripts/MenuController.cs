using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    List<GameObject> MenuTabs;

    List<List<Selectable>> MenuSelectables;
    GameObject LastInteractedSelectable;
    private void Awake() {
        MenuTabs = new List<GameObject>();
        MenuSelectables = new List<List<Selectable>>();
        InputManager.Instance.CurrentInputSystem.onControlsChanged += OnControlsChanged;
        SetControlScheme(InputManager.Instance.CurrentInputSystem.currentControlScheme);
    }
    public void Update() {
        if(EventSystem.current.currentSelectedGameObject)
            LastInteractedSelectable = EventSystem.current.currentSelectedGameObject;
    }

    private void OnDisable() {
        InputManager.Instance.CurrentInputSystem.onControlsChanged -= OnControlsChanged;
    }
    public void RegisterTab(GameObject tab) {
        //Check if already registered
        if(MenuTabs.Contains(tab))
            return;

        List<GameObject> toSearch = new List<GameObject> { tab };
        List<Selectable> foundSelectables = new List<Selectable>();
        while(toSearch.Count > 0) {
            GameObject curSearch = toSearch.First();
            for(int i = 0; i < curSearch.transform.childCount; i++) {
                toSearch.Add(curSearch.transform.GetChild(i).gameObject);
            }
            Selectable curSelectable = curSearch.GetComponent<Selectable>();
            if(curSelectable)
                foundSelectables.Add(curSelectable);
            toSearch.RemoveAt(0);
        }
        MenuSelectables.Add(foundSelectables);
        MenuTabs.Add(tab);
    }

    public void RegisterTabs(List<GameObject> tabs) {
        for(int i = 0; i < tabs.Count; i++) {
            RegisterTab(tabs[i]);
        }
    }

    public void SelectTab(GameObject tab) {
        for(int i = 0; i < MenuTabs.Count; i++) {
            bool enabled = false;
            if(MenuTabs[i] == tab) { 
                enabled = true;
            }
            MenuSelectables[i].ForEach((Selectable s) => { s.interactable = enabled; });
            if(enabled) {
                Selectable newSelected = MenuSelectables[i].FirstOrDefault();
                if(newSelected) {
                    LastInteractedSelectable = newSelected.gameObject;
                    if(InputManager.Instance.CurrentInputSystem.currentControlScheme != "Keyboard&Mouse") {
                        EventSystem.current.SetSelectedGameObject(newSelected.gameObject);
                    } 
                }
            }
        }
    }

    public void OnControlsChanged(PlayerInput input) {
        SetControlScheme(input.currentControlScheme);
    }

    void SetControlScheme(string controlScheme) {
        if(controlScheme == "Keyboard&Mouse") {
            EventSystem.current.SetSelectedGameObject(null);
        }
        if(controlScheme == "PS" || controlScheme == "XInput") {
            EventSystem.current.SetSelectedGameObject(LastInteractedSelectable);
        }
    }

}
