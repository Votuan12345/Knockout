using System;
using UnityEngine;
using UnityEngine.UI;

public class LoseUI :PopupUI
{
    [SerializeField] private Button homeButton;
    [SerializeField] private Button restartButton;

    private void Start()
    {
        homeButton.onClick.AddListener(OnClickHomeButton);
        restartButton.onClick.AddListener(OnClickRestartButton);
    }

    private void OnClickHomeButton()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
        Time.timeScale = 1;
        Hide();
        GameplayManager.Instance.ReturnToHome();    
    }

    private void OnClickRestartButton()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
        Time.timeScale = 1;
        Hide();
        GameplayUIManager.Instance.RestartGameUI();
    }

    public override void Show(Action callback = null)
    {
        Time.timeScale = 0;
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxLose);
        base.Show(callback);
    }
}