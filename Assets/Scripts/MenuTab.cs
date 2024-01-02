using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class MenuTab : MonoBehaviour
{
    [HideInInspector] public List<Selectable> Selectables;
    public Button BackButton;

    private void Awake() {
        GetListOfSelectables();
    }
    void GetListOfSelectables() {
        List<GameObject> toSearch = new List<GameObject> { gameObject };
        while(toSearch.Count > 0) {
            GameObject curSearch = toSearch.First();
            for(int i = 0; i < curSearch.transform.childCount; i++) {
                toSearch.Add(curSearch.transform.GetChild(i).gameObject);
            }
            Selectable curSelectable = curSearch.GetComponent<Selectable>();
            if(curSelectable)
                Selectables.Add(curSelectable);
            toSearch.RemoveAt(0);
        }
        Selectables = Selectables.Distinct().ToList();
    }

    public void SetActive(bool active) {
        for(int i = 0; i < Selectables.Count; i++) {
            Selectables[i].interactable = active;
        }
        gameObject.SetActive(active);
    }
}
