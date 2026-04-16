using Cysharp.Text;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HomeMenuPanel : PopupUI
{
    [SerializeField] private Button settingButton;
    [SerializeField] private Button playButton;
    [SerializeField] private Button shopSkinButton;
    [SerializeField] private Button skinPenguinButton;
    [SerializeField] private Button removeAdsButton;
    [SerializeField] private Button bookButton;
    [SerializeField] private TextMeshProUGUI coinTxt;
    
    private HomeNavigator homeNavigator;
    private PlayerData playerData => DataManager.Instance.PlayerData;

    public void Init(HomeNavigator homeNavigator)
    {
        this.homeNavigator = homeNavigator;
    }

    private void Start()
    {
        settingButton.onClick.AddListener(OnClickSettings);
        playButton.onClick.AddListener(OnClickPlay);
        shopSkinButton.onClick.AddListener(OnClickSkinShop);
        skinPenguinButton.onClick.AddListener(OnClickSkinPenguin);
        removeAdsButton.onClick.AddListener(OnClickRemoveAds);
        bookButton.onClick.AddListener(OnClickBook);
        
        SetCoinTxt();
    }

    private void OnClickSettings()
    {
        ButtonSfx();
        homeNavigator.GoToSettings();
    }

    private void OnClickPlay()
    {
        ButtonSfx();
        homeNavigator.GoToMapSelect();
    }

    private void OnClickRemoveAds()
    {
        ButtonSfx();
    }

    private void OnClickSkinPenguin()
    {
        ButtonSfx();
        homeNavigator.GoToGachaUI();
    }

    private void OnClickSkinShop()
    {
        ButtonSfx();
        homeNavigator.GoToSkin();
    }

    private void OnClickBook()
    {
        ButtonSfx();
        homeNavigator.GoToBooster();
    }

    public override void Show(Action callback = null)
    {
        panel.SetActive(true);
        SetCoinTxt();
    }

    public override void Hide(Action callback = null)
    {
        panel.SetActive(false);
    }

    public void SetCoinTxt()
    {
        int value = playerData.Money;

        using(var sb = MoneyFormatter.Format(value))
        {
            coinTxt.SetText(sb);
        }
    }

    public void ButtonSfx()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
    }
}
