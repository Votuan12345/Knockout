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
        rewardCountObject.SetActive(true);

        claimButton.gameObject.SetActive(false);
        claimx2Button.gameObject.SetActive(true);
        canvasGroupButton.alpha = 0;
        canvasGroupButton.blocksRaycasts = false;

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
            var nextCard = database.GetNextLockedCard(
                DataManager.Instance.PlayerData.BoosterData);

            if (nextCard != null)
            {
                int totalWins = DataManager.Instance.PlayerData.BoosterData.TotalWins;
                int winsPerUnlock = database.GetWinsPerUnlock();

                await newCardUnlockUI.ShowNextCardProgress(
                    nextCard, totalWins, winsPerUnlock, cts.Token);
            }

            await UniTask.Delay(500, ignoreTimeScale: true, cancellationToken: cts.Token);

            claimButton.transform.DOKill();
            claimButton.transform.localScale = Vector3.one * 0.1f;
            claimButton.gameObject.SetActive(true);

            await claimButton.transform
                .DOScale(Vector3.one, 0.2f)
                .SetEase(Ease.OutSine)
                .SetUpdate(true)
                .SetLink(claimButton.gameObject)
                .ToUniTask(cancellationToken: cts.Token);
        }
        catch (OperationCanceledException)
        {
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        cts.Cancel();
        cts.Dispose();
    }
}