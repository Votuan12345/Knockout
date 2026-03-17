using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseUI : PopupUI
{
    [SerializeField] private Button homeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button resumeButton;
    
    private void Start()
    {
        homeButton.onClick.AddListener(OnClickHomeButton);
        restartButton.onClick.AddListener(OnClickRestartButton);
        resumeButton.onClick.AddListener(OnClickResumeButton);
    }

    private void OnClickHomeButton()
    {
        Time.timeScale = 1;
        Hide();
        GameplayManager.Instance.ReturnToHome();
    } 

    private void OnClickRestartButton()
    {
        Time.timeScale = 1;
        Hide();
        GameplayUIManager.Instance.RestartGameUI();
    }

    private void OnClickResumeButton()
    {
        Time.timeScale = 1;
        Hide();
    }
    
    public override void Show(System.Action callback = null)
    {
        Time.timeScale = 0;
        base.Show(callback);
    }
}
