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
    string CurrentControlScheme;
    public void Update() {
        if(EventSystem.current.currentSelectedGameObject)
            LastInteractedSelectable = EventSystem.current.currentSelectedGameObject;
    }

    private void Awake() {
        MenuTabs = new List<GameObject>();
        MenuSelectables = new List<List<Selectable>>();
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
        Debug.Log(foundSelectables.Count);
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
            Debug.Log(enabled);
            MenuSelectables[i].ForEach((Selectable s) => { s.interactable = enabled; });
            if(enabled) {
                Selectable newSelected = MenuSelectables[i].FirstOrDefault();
                Debug.Log(newSelected);
                if(newSelected) {
                    LastInteractedSelectable = newSelected.gameObject;
                    if(CurrentControlScheme != "Keyboard&Mouse") {
                        EventSystem.current.SetSelectedGameObject(newSelected.gameObject);
                    } 
                }
            }
        }
    }

    public void OnControlsChanged(PlayerInput input) {
        Debug.Log(input.currentControlScheme);
        CurrentControlScheme = input.currentControlScheme;

        if(input.currentControlScheme == "Keyboard&Mouse") {
            EventSystem.current.SetSelectedGameObject(null);
        }
        if(input.currentControlScheme == "Gamepad") {
            EventSystem.current.SetSelectedGameObject(LastInteractedSelectable);
        }
    }
}
