using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReviveUI : PopupUI
{
    [SerializeField] private Button noThanksButton;
    [SerializeField] private Button reviveButton;
    
    private void Start()
    {
        noThanksButton.onClick.AddListener(() => OnClickNoThanksButton());
        reviveButton.onClick.AddListener(() => OnClickReviveButton());
    }

    private void OnClickNoThanksButton()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
        Time.timeScale = 1;
        Hide();
        GameplayUIManager.Instance.OnReviveDecisionUI(false);
    }

    private void OnClickReviveButton()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
        Time.timeScale = 1; 
        Hide();
        GameplayUIManager.Instance.OnReviveDecisionUI(true);
    }

    public override void Show(Action callback = null)
    {
        Time.timeScale = 0;
        base.Show(callback);
    }
    
}
