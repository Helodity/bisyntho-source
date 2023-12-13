using UnityEngine;

public class SettingsMenuManager : MonoBehaviour
{
    [SerializeField] GameObject SectionTabs;
    [SerializeField] GameObject AudioTab;
    [SerializeField] GameObject VideoTab;
    [SerializeField] GameObject ControllerTab;
    [SerializeField] MenuController Controller;

    // Start is called before the first frame update
    void Start()
    {
        Controller.RegisterTab(SectionTabs);
        Controller.RegisterTab(AudioTab);
        Controller.RegisterTab(ControllerTab);
        Controller.RegisterTab(VideoTab);
    }

    public void OpenSettingsMenu() {
        Controller.SelectTab(SectionTabs);
    }

    public void OnSectionTabPress(int idx) {
        ShowSectionTab((SettingsSections)idx);
    }
    void ShowSectionTab(SettingsSections section) {
        switch(section) {
            case SettingsSections.Audio:
                AudioTab.SetActive(true);
                VideoTab.SetActive(false);
                ControllerTab.SetActive(false);
                break;
            case SettingsSections.Video:
                AudioTab.SetActive(false);
                VideoTab.SetActive(true);
                ControllerTab.SetActive(false);
                break;
            case SettingsSections.Controller:
                AudioTab.SetActive(false);
                VideoTab.SetActive(false);
                ControllerTab.SetActive(true);
                break;
        }
    }
}

public enum SettingsSections {
    Audio,
    Video,
    Controller
}
