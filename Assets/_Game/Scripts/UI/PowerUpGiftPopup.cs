using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PowerUpGiftPopup : MonoBehaviour
{
    [Header("References")] 
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Button confirmButton;

    [SerializeField] private List<GiftCardSlot> cardSlots;

    [Header("Animation")] 
    [SerializeField] private float fadeInDuration = 0.4f;
    [SerializeField] private float cardStaggerDelay = 0.15f;

    private UniTaskCompletionSource _confirmTcs;

    public void Init()
    {
        panelRoot.SetActive(false);
        confirmButton.onClick.AddListener(OnConfirmClicked);
    }

    // =============================================
    // Public API
    // =============================================

    public async UniTask ShowAsync(
        List<BoosterCardSO> defaultCards,
        CancellationToken token)
    {
        // Setup cards
        for (int i = 0; i < cardSlots.Count; i++)
        {
            if (i < defaultCards.Count)
                cardSlots[i].Setup(defaultCards[i]);
            else
                cardSlots[i].gameObject.SetActive(false);
        }

        canvasGroup.alpha = 0f;
        panelRoot.SetActive(true);
        confirmButton.gameObject.SetActive(false);

        await canvasGroup
            .DOFade(1f, fadeInDuration)
            .SetEase(Ease.OutSine)
            .SetUpdate(true)
            .ToUniTask(cancellationToken: token);

        for (int i = 0; i < cardSlots.Count; i++)
        {
            if (!cardSlots[i].gameObject.activeSelf) continue;
            cardSlots[i].PlayEnterAnimation();
            await UniTask.Delay(
                System.TimeSpan.FromSeconds(cardStaggerDelay),
                ignoreTimeScale: true,
                cancellationToken: token);
        }

        await UniTask.Delay(300, ignoreTimeScale: true, cancellationToken: token);
        confirmButton.gameObject.SetActive(true);

        _confirmTcs = new UniTaskCompletionSource();
        await _confirmTcs.Task.AttachExternalCancellation(token);

        // Fade out
        await canvasGroup
            .DOFade(0f, fadeInDuration)
            .SetEase(Ease.InSine)
            .SetUpdate(true)
            .ToUniTask(cancellationToken: token);

        panelRoot.SetActive(false);
    }

    private void OnConfirmClicked()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
        _confirmTcs?.TrySetResult();
    }
}