using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PowerUpSelectionUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject        panelRoot;
    [SerializeField] private RectTransform     cardsContainer;
    [SerializeField] private List<BoosterCardSlot> slots;       

    [Header("Slide Animation")]
    [SerializeField] private float slideOffscreenX = -650f;
    [SerializeField] private float slideInDuration  = 0.35f;
    [SerializeField] private float slideOutDuration = 0.3f;

    [Header("Card Use Animation")]
    [SerializeField] private float cardScaleDuration  = 0.25f;
    [SerializeField] private float cardFadeDuration   = 0.3f;

    // Runtime
    private IReadOnlyList<BoosterCardSO> _availableCards; 
    private readonly RerollSystem        _reroll = new();
    private List<BoosterCardSO>          _currentDisplay = new();

    private CancellationTokenSource _animCts;

    public event Action<BoosterCardSO> OnBoosterConfirmed;

    // =============================================
    // Init
    // =============================================

    public void Init(IReadOnlyList<BoosterCardSO> availableCards)
    {
        _availableCards = availableCards;

        foreach (var slot in slots)
            slot.OnSlotClicked += OnSlotClicked;

        panelRoot.SetActive(false);
        cardsContainer.anchoredPosition = new Vector2(slideOffscreenX, cardsContainer.anchoredPosition.y);
    }

    public void ResetForNewMatch()
    {
        _reroll.ResetForNewMatch();
        StopAnim();
        panelRoot.SetActive(false);
        cardsContainer.anchoredPosition = new Vector2(slideOffscreenX, cardsContainer.anchoredPosition.y);
    }

    // =============================================
    // Show / Hide
    // =============================================
    
    public void Show()
    {
        if (_availableCards == null || _availableCards.Count == 0) return;

        RefreshAllSlots();
        panelRoot.SetActive(true);
        SlideIn().Forget();
    }
    
    public async UniTask HideAsync(CancellationToken token)
    {
        await SlideOut(token);
        panelRoot.SetActive(false);
    }

    public void HideImmediate()
    {
        StopAnim();
        panelRoot.SetActive(false);
        cardsContainer.anchoredPosition = new Vector2(slideOffscreenX, cardsContainer.anchoredPosition.y);
    }

    // =============================================
    // Slot Click
    // =============================================

    private void OnSlotClicked(BoosterCardSlot clickedSlot)
    {
        var card = clickedSlot.Card;
        if (card == null) return;
        
        bool hasEnoughMoney = DataManager.Instance.PlayerData.Money >= card.price;

        if (!hasEnoughMoney)
        {
            if (ManagerAds.ins == null)
                HandleCardUsed(clickedSlot);
            else
                ManagerAds.ins.ShowRewarded(_ => HandleCardUsed(clickedSlot), "REWARD_BOOSTER");
            return;
        }

        HandleCardUsed(clickedSlot);
    }

    // Edit: cơ chế sai
    private void HandleCardUsed(BoosterCardSlot slot)
    {
        var card = slot.Card;
        GameManager.Instance.SpendMoney(card.price);
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buySFx);
        
        OnBoosterConfirmed?.Invoke(card);
        
        _currentDisplay.Remove(card);
        
        PlayCardUsedAndReplace(slot).Forget();
    }

    // =============================================
    // Animation
    // =============================================

    private async UniTask SlideIn()
    {
        StopAnim();
        _animCts = new CancellationTokenSource();

        cardsContainer.anchoredPosition = new Vector2(slideOffscreenX, cardsContainer.anchoredPosition.y);
        await cardsContainer
            .DOAnchorPosX(0f, slideInDuration)
            .SetEase(Ease.OutQuart)
            .WithCancellation(_animCts.Token);
    }

    private async UniTask SlideOut(CancellationToken token)
    {
        StopAnim();
        _animCts = new CancellationTokenSource();
        var linked = CancellationTokenSource
            .CreateLinkedTokenSource(token, _animCts.Token);

        await cardsContainer
            .DOAnchorPosX(slideOffscreenX, slideOutDuration)
            .SetEase(Ease.InQuart)
            .WithCancellation(linked.Token);

        cardsContainer.anchoredPosition = new Vector2(slideOffscreenX, cardsContainer.anchoredPosition.y);
    }

    /// <summary>
    /// Thẻ được dùng: scale lên + fade out → slot hiện thẻ mới slide vào.
    /// </summary>
    private async UniTaskVoid PlayCardUsedAndReplace(BoosterCardSlot slot)
    {
        // Disable click trong lúc animate
        SetSlotsInteractable(false);

        var slotRect = slot.RectTransform;

        // Scale lên + phát sáng (glow qua slot selectedIndicator)
        slot.SetSelected(true);
        await slotRect
            .DOScale(1.25f, cardScaleDuration)
            .SetEase(Ease.OutBack)
            .ToUniTask(cancellationToken: destroyCancellationToken);

        // Fade out
        var cg = slot.GetComponent<CanvasGroup>();
        if (cg == null) cg = slot.gameObject.AddComponent<CanvasGroup>();

        await cg
            .DOFade(0f, cardFadeDuration)
            .SetEase(Ease.InQuad)
            .ToUniTask(cancellationToken: destroyCancellationToken);

        // Reset slot visual
        slotRect.localScale = Vector3.one;
        cg.alpha = 1f;
        slot.SetSelected(false);

        // Tìm thẻ thay thế
        var replacement = _reroll.GetReplacementCard(_availableCards, _currentDisplay);

        if (replacement != null)
        {
            _currentDisplay.Add(replacement);
            slot.Setup(replacement);

            // Slide thẻ mới vào từ dưới
            slotRect.anchoredPosition += Vector2.down * 80f;
            await slotRect
                .DOAnchorPosY(slotRect.anchoredPosition.y + 80f, 0.25f)
                .SetEase(Ease.OutCubic)
                .ToUniTask(cancellationToken: destroyCancellationToken);
        }
        else
        {
            // Không còn thẻ thay thế → ẩn slot
            slot.Hide();
        }

        SetSlotsInteractable(true);
    }

    private void StopAnim()
    {
        cardsContainer.DOKill();
        _animCts?.Cancel();
        _animCts?.Dispose();
        _animCts = null;
    }

    // =============================================
    // Display Logic
    // =============================================

    private void RefreshAllSlots()
    {
        _currentDisplay = _reroll.GetDisplayCards(_availableCards);

        for (int i = 0; i < slots.Count; i++)
        {
            if (i < _currentDisplay.Count)
                slots[i].Setup(_currentDisplay[i]);
            else
                slots[i].Hide();
        }
    }

    private void SetSlotsInteractable(bool interactable)
    {
        foreach (var slot in slots)
            slot.SetInteractable(interactable);
    }

    private void OnDestroy()
    {
        StopAnim();
    }
}