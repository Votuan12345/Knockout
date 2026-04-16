using UnityEngine;

public class HomeNavigator : MonoBehaviour
{
    [SerializeField] private HomeMenuPanel homeMenuPanel;
    [SerializeField] private SkinPanel skinPanel;
    [SerializeField] private SettingsUI settingsUI;
    //[SerializeField] private MatchmakingUI matchmakingUI;
    //[SerializeField] private MapSelectUI mapSelectUI;
    [SerializeField] private GachaShopUI gachaShopUI;
    [SerializeField] private CameraRender cameraRender;
    [SerializeField] private BoosterPanel boosterPanel;
    
    private PopupUI _currentPanel;

    public void Init()
    {
        homeMenuPanel.Init(this);
        skinPanel.Init(this, cameraRender);
        settingsUI.Init(this);
        //matchmakingUI.Init(this);
        //mapSelectUI.Init(this);
        gachaShopUI.Init(this, cameraRender);
        boosterPanel.Init(this);
        _currentPanel = homeMenuPanel;
    }

    public void GoToMenu() => SwitchTo(homeMenuPanel, NavigationMode.HideMenu);
    public void GoToSkin() => SwitchTo(skinPanel, NavigationMode.HideMenu);
    public void GoToSettings() => SwitchTo(settingsUI, NavigationMode.KeepMenu);
    public void GoToBooster() => SwitchTo(boosterPanel, NavigationMode.HideMenu);
    //public void GoToMatchmaking() => SwitchTo(matchmakingUI, NavigationMode.KeepMenu);
    public void GoToMapSelect()
    {
        if (_currentPanel != homeMenuPanel)
        {
            _currentPanel?.Hide();
        }
        
        GameManager.Instance.ShowMapSelect(onExit: () =>
        {
            _currentPanel = homeMenuPanel;
        });
    }
    
    public void GoToGachaUI() => SwitchTo(gachaShopUI, NavigationMode.HideMenu);
    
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