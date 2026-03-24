using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class WinUI : PopupUI
{
    [SerializeField] private Button homeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button claimButton;
    [SerializeField] private Button claimx2Button;
    [SerializeField] private int rewardCount;
    
    private CancellationTokenSource cts;

    private void Awake()
    {
        cts = new CancellationTokenSource();
    }

    private void Start()
    {
        homeButton.onClick.AddListener(OnClickHomeButton);
        restartButton.onClick.AddListener(OnClickRestartButton);
        claimButton.onClick.AddListener(OnClickClaimButton);
        claimx2Button.onClick.AddListener(OnClickClaimx2Button);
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

    private void OnClickClaimButton()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxCollectCoins, 0.85f);
        Claim(rewardCount);
    }

    private void OnClickClaimx2Button()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxCollectCoins, 0.85f);
        Claim(rewardCount * 2);
    }

    private void Claim(int value)
    {
        claimButton.gameObject.SetActive(false);
        claimx2Button.gameObject.SetActive(false);
        
        homeButton.gameObject.SetActive(true);
        restartButton.gameObject.SetActive(true);
        
        GameManager.Instance.ClaimCoin(value);
        //GameplayUIManager.Instance.RewardUI.StartRewardEffect(value);
    }
    
    public override void Show(Action callback = null)
    {
        Time.timeScale = 0;
        
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxVictory);
        claimButton.gameObject.SetActive(false);
        homeButton.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
        claimx2Button.gameObject.SetActive(true);
        
        base.Show(callback);
    }

    protected override void AnimateShow(Action callback = null)
    {
        base.AnimateShow(callback);
        ShowClaimButton().Forget();
    }

    private async UniTaskVoid ShowClaimButton()
    {
        try
        {
            await UniTask.Delay(2000,  ignoreTimeScale: true, cancellationToken: cts.Token);

            claimButton.transform.DOKill();
            claimButton.transform.localScale = Vector3.one * 0.1f;
            claimButton.gameObject.SetActive(true);
            await claimButton.transform.DOScale(Vector3.one, 0.2f)
                .SetEase(Ease.OutSine)
                .SetUpdate(true)
                .SetLink(claimButton.gameObject)
                .ToUniTask(cancellationToken: cts.Token);
        }
        catch(OperationCanceledException){}
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        cts.Cancel();
        cts.Dispose();
    }
}
