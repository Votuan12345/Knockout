using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WinUI : PopupUI
{
    [SerializeField] private Button homeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button claimButton;
    [SerializeField] private Button claimx2Button;
    [SerializeField] private int rewardCount = 100;
    [SerializeField] private GameObject rewardCountObject;
    [SerializeField] private TextMeshProUGUI rewardCountText;
    [SerializeField] private CanvasGroup canvasGroupButton;
    [SerializeField] private NewCardUnlockUI newCardUnlockUI;
    [SerializeField] private GameObject cupGameObject;
    
    private CancellationTokenSource cts;

    private void Start()
    {
        homeButton.onClick.AddListener(OnClickHomeButton);
        restartButton.onClick.AddListener(OnClickRestartButton);
        claimButton.onClick.AddListener(OnClickClaimButton);
        claimx2Button.onClick.AddListener(OnClickClaimx2Button);
        rewardCountText.SetText(ZString.Concat("+", rewardCount));

        canvasGroupButton.blocksRaycasts = false;
        canvasGroupButton.alpha = 0;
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

    private void OnClickClaimButton()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxCollectCoins, 0.7f);
        Claim(rewardCount);
    }

    private void OnClickClaimx2Button()
    {
        ManagerAds.ins.ShowRewarded((x) =>
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxCollectCoins, 0.7f);
            Claim(rewardCount * 2);
        }, "REWARD_CLAIM_X2");
    }

    private void Claim(int value)
    {
        claimButton.gameObject.SetActive(false);
        claimx2Button.gameObject.SetActive(false);
        rewardCountObject.SetActive(false);

        canvasGroupButton.DOFade(1, 0.3f)
            .SetEase(Ease.OutSine)
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnComplete(() => canvasGroupButton.blocksRaycasts = true);

        GameManager.Instance.ClaimCoin(value);
        //GameplayUIManager.Instance.RewardUI.StartRewardEffect(value);
    }

    public override void Show(Action callback = null)
    {
        Time.timeScale = 0;

        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxVictory);
        
        if(cts != null) StopTask();
        cts = new CancellationTokenSource();
        
        rewardCountObject.SetActive(true);
        
        claimButton.gameObject.SetActive(false);
        claimx2Button.gameObject.SetActive(true);
        canvasGroupButton.alpha = 0;
        canvasGroupButton.blocksRaycasts = false;
        
        ShowSequence().Forget();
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
            await UniTask.Delay(2000, ignoreTimeScale: true, cancellationToken: cts.Token);

            claimButton.transform.DOKill();
            claimButton.transform.localScale = Vector3.one * 0.1f;
            claimButton.gameObject.SetActive(true);
            await claimButton.transform.DOScale(Vector3.one, 0.2f)
                .SetEase(Ease.OutSine)
                .SetUpdate(true)
                .SetLink(claimButton.gameObject)
                .ToUniTask(cancellationToken: cts.Token);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private async UniTaskVoid ShowSequence()
    {
        try
        {
            var database = GameManager.Instance.BoosterDatabase;
            var (justUnlocked, nextLocked) = database.GetUnlockInfo(DataManager.Instance.PlayerData.BoosterData);
            
            BoosterCardSO card = null;
            int totalWins = DataManager.Instance.PlayerData.BoosterData.TotalWins;
            int winsPerUnlock = database.GetWinsPerUnlock();
            
            if (nextLocked != null && GetRateCard(nextLocked, winsPerUnlock, totalWins) > 0f)
            {
                card = nextLocked;
            }
            else if (justUnlocked != null && totalWins == justUnlocked.unlockAfterWins)
            {
                card = justUnlocked;
            }
            
            if (card != null)
            {
                cupGameObject.SetActive(false);
                newCardUnlockUI.gameObject.SetActive(true);

                await newCardUnlockUI.ShowCardProgress(
                    card, totalWins, winsPerUnlock, showDuration, cts.Token);
            }
            else
            {
                cupGameObject.SetActive(true);
                newCardUnlockUI.gameObject.SetActive(false);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    private float GetRateCard(BoosterCardSO card, int winsPerUnlock, int totalWins)
    {
        if (card == null) return 0f;
        
        int startWins   = card.unlockAfterWins - winsPerUnlock;
        int winsInCycle = totalWins - startWins;
        return Mathf.Clamp01((float)winsInCycle / winsPerUnlock);
    }
    
    private void StopTask()
    {
        if (cts != null)
        {
            cts.Cancel();
            cts.Dispose();
            cts = null;
        }
    }
    private void OnDisable()
    {
        StopTask();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        StopTask();
    }
}