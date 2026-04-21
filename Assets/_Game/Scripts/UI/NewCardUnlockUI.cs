using System;
using System.Threading;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewCardUnlockUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image           cardIcon;
    [SerializeField] private TextMeshProUGUI progressTxt;  // "2/3"
    [SerializeField] private Image           progressBar;  // fillAmount
    
    // =============================================
    // Public API
    // =============================================
    
    public async UniTask ShowCardProgress(
        BoosterCardSO nextCard,
        int totalWins,
        int winsPerUnlock,
        float delay,
        CancellationToken token)
    {
        if (nextCard == null) return;

        int startWins   = nextCard.unlockAfterWins - winsPerUnlock;
        int winsInCycle = totalWins - startWins;
        float progress  = Mathf.Clamp01((float)winsInCycle / winsPerUnlock);
        int targetRate  = Mathf.RoundToInt(progress * 100);
        
        cardIcon.sprite = nextCard.iconWin;
        progressTxt.gameObject.SetActive(true);
        progressTxt.SetText(ZString.Concat(0, "%"));

        if (progressBar != null) progressBar.fillAmount = 1f;

        await UniTask.Delay(
            System.TimeSpan.FromSeconds(delay),
            ignoreTimeScale: true,
            cancellationToken: token);
        
        var tweenDuration = 0.4f;
        float current = 0f;

        var fillTween = progressBar != null
            ? progressBar
                .DOFillAmount(1 - progress, tweenDuration)
                .SetEase(Ease.OutCubic)
                .SetUpdate(true)
            : null;
        
        var textTween = DOTween
            .To(() => current,
                x =>
                {
                    current = x;
                    progressTxt.SetText(
                        ZString.Concat(Mathf.RoundToInt(current), "%"));
                },
                targetRate,
                tweenDuration)
            .SetEase(Ease.OutCubic)
            .SetUpdate(true);
        
        if (fillTween != null)
        {
            await DOTween.Sequence()
                .Join(fillTween)
                .Join(textTween)
                .SetUpdate(true)
                .ToUniTask(cancellationToken: token);
        }
        else
        {
            await textTween
                .ToUniTask(cancellationToken: token);
        }
        
        progressTxt.SetText(ZString.Concat(targetRate, "%"));

        if (targetRate == 100)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(0.5f), ignoreTimeScale: true, cancellationToken: token);
            progressTxt.SetText(string.Empty);
        }
    }

    private void OnDisable()
    {
        transform.DOKill();
    }
}