using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SettingsUI : PopupUI
{
    [SerializeField] private SettingsButton musicButton;
    [SerializeField] private SettingsButton soundButton;
    [SerializeField] private SettingsButton vibrateButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private TextMeshProUGUI versionTxt;

    private PlayerData PlayerData => DataManager.Instance.PlayerData;

    private HomeNavigator navigator;

    protected void Start()
    {
        RegisterEvents();

        versionTxt.SetText("Version " + Application.version);
        exitButton.onClick.AddListener(OnClickExit);
    }

    public void Init(HomeNavigator navigator)
    {
        this.navigator = navigator;

        // Set state WITHOUT animation
        soundButton.SetState(PlayerData.IsSoundOn);
        musicButton.SetState(PlayerData.IsMusicOn);
        vibrateButton.SetState(PlayerData.IsVibrateOn);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        UnregisterEvents();
    }

    private void RegisterEvents()
    {
        soundButton.OnValueChanged += OnSoundChanged;
        musicButton.OnValueChanged += OnMusicChanged;
        vibrateButton.OnValueChanged += OnVibrateChanged;
    }

    private void UnregisterEvents()
    {
        soundButton.OnValueChanged -= OnSoundChanged;
        musicButton.OnValueChanged -= OnMusicChanged;
        vibrateButton.OnValueChanged -= OnVibrateChanged;
    }

    private void OnClickExit()
    {
        navigator.GoToMenu();
    }

    #region Callbacks

    private void OnSoundChanged(bool isOn)
    {
        AudioManager.Instance.SetSound(isOn);
    }

    private void OnMusicChanged(bool isOn)
    {
        AudioManager.Instance.SetMusic(isOn);
    }

    private void OnVibrateChanged(bool isOn)
    {
        GameManager.Instance.VibrationManager.VibateChanged(isOn);
    }

    #endregion
}