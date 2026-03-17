using UnityEngine;

public class HomeNavigator : MonoBehaviour
{
    [SerializeField] private HomeMenuPanel homeMenuPanel;
    [SerializeField] private SkinPanel skinPanel;
    [SerializeField] private SettingsUI settingsUI;
    [SerializeField] private MatchmakingUI matchmakingUI;
    [SerializeField] private MapSelectUI mapSelectUI;
    [SerializeField] private PenguinSkinPanel penguinSkinPanel;
    
    private PopupUI _currentPanel;

    public void Init()
    {
        homeMenuPanel.Init(this);
        skinPanel.Init(this);
        settingsUI.Init(this);
        matchmakingUI.Init(this);
        mapSelectUI.Init(this);
        penguinSkinPanel.Init(this);
        
        _currentPanel = homeMenuPanel;
    }

    public void GoToMenu() => SwitchTo(homeMenuPanel, NavigationMode.HideMenu);
    public void GoToSkin() => SwitchTo(skinPanel, NavigationMode.HideMenu);
    public void GoToSettings() => SwitchTo(settingsUI, NavigationMode.KeepMenu);
    public void GoToMatchmaking() => SwitchTo(matchmakingUI, NavigationMode.HideMenu);
    public void GoToMapSelect() => SwitchTo(mapSelectUI, NavigationMode.HideMenu);
    public void GoToPenguinSkin() => SwitchTo(penguinSkinPanel, NavigationMode.HideMenu);
    
    private void SwitchTo(PopupUI panel, NavigationMode mode)
    {
        switch (mode)
        {
            case NavigationMode.HideMenu:
                _currentPanel?.Hide();
                homeMenuPanel.Hide();
                break;

            case NavigationMode.KeepMenu:
                if (_currentPanel != homeMenuPanel)
                    _currentPanel?.Hide();
                break;

            case NavigationMode.Overlay:

                break;
        }

        if (mode != NavigationMode.Overlay)
            _currentPanel = panel;

        panel?.Show();
    }
}