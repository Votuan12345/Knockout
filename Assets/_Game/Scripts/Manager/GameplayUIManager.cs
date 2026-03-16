using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Sirenix.OdinInspector;

public class GameplayUIManager : Singleton<GameplayUIManager>
{
    [SerializeField] private InGameUI inGameUI;
    [SerializeField] private FadeUI fadeUI;
    [SerializeField] private ReviveUI reviveUI;
    [SerializeField] private LoseUI loseUI;
    [SerializeField] private WinUI winUI;
    [SerializeField] private GachaShopUI gachaShopUI;
    
    public GachaShopUI GachaShopUI => gachaShopUI;
    public ReviveUI ReviveUI => reviveUI;
    public InGameUI InGameUI => inGameUI;
    public FadeUI FadeUI => fadeUI;
    public  WinUI WinUI => winUI;
    public  LoseUI LoseUI => loseUI;
    
    private void Start()
    {
        gachaShopUI.Init();
    }

    public void PlaySFXButton()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
    }

    public void RestartGameUI()
    {
        fadeUI.FadeIn(duration: 0.4f, onComplete:() =>
        {
            GameplayManager.Instance.SetUpRestartGame();
            fadeUI.FadeOut(duration: 0.4f, delay: 0.15f, onComplete: () => GameplayManager.Instance.RestartGame());
        });
    }
    
    public void OnReviveDecisionUI(bool acceptRevive)
    {
        GameplayManager.Instance.OnReviveDecision(acceptRevive);
    }

    [Button("Test Gacha")]
    public void TestGacha()
    {
        gachaShopUI.Show();
    }
}
