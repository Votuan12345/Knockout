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
    [SerializeField] private GameObject panelRoot;

    [SerializeField] private RectTransform cardsContainer;
    [SerializeField] private List<BoosterCardSlot> slots;
    [SerializeField] private Button rerollButton;
    [SerializeField] private Button rerollAdsButton;
    [SerializeField] private GameObject rerollUsedIndicator;

    [Header("Panel Slide")] [SerializeField]
    private float slideOffscreenX = -650f;

    [SerializeField] private float slideInDuration = 0.35f;
    [SerializeField] private float slideOutDuration = 0.3f;

    // 
    private BoosterDatabaseSO _database;
    private List<BoosterCardSO> _cachedUnlocked;
    private int _cachedAtWins = -1;

    private BoosterExecutor _boosterExecutor;
    
    // Runtime
    private readonly RerollSystem _reroll = new();
    private List<BoosterCardSO> _currentDisplay = new();

    private BoosterCardSlot _selectedSlot;

    private CancellationTokenSource _animCts;

    public event Action<BoosterCardSO> OnClickCard;

    // Data Runtime
    private IReadOnlyList<BoosterCardSO> AllUnlocked
    {
        get
        {
            int currentWins = DataManager.Instance.PlayerData.BoosterData.TotalWins;
            if (_cachedUnlocked == null || _cachedAtWins != currentWins)
            {
                _cachedUnlocked = _database.GetUnlockedCards(currentWins);
                _cachedAtWins = currentWins;
            }

            return _cachedUnlocked;
        }
    }

    // =============================================
    // Init
    // =============================================

    public void Init(BoosterDatabaseSO database, BoosterExecutor boosterExecutor)
    {
        _database = database;
        _boosterExecutor = boosterExecutor;
        
        rerollButton.onClick.AddListener(OnRerollClicked);
        if (rerollAdsButton != null)
            rerollAdsButton.onClick.AddListener(OnRerollAdsClicked);

        foreach (var slot in slots)
            slot.OnSlotClicked += OnSlotClicked;

        panelRoot.SetActive(false);
        ResetContainerPosition();
    }

    public void ResetForNewMatch()
    {
        _reroll.ResetForNewMatch();
        _selectedSlot = null;
        StopAnim();
        panelRoot.SetActive(false);
        ResetContainerPosition();
    }

    // =============================================
    // Show — gọi từ PlanningPhase
    // =============================================

    public void Show()
    {
        if (AllUnlocked == null || AllUnlocked.Count == 0) return;

        _reroll.ResetForNewTurn();
        _selectedSlot = null;

        RefreshAllSlots();
        UpdateRerollState();
        SetRerollInteractable(true);
        SetSlotsInteractable(true);

        panelRoot.SetActive(true);
        SlideIn(destroyCancellationToken).Forget();
    }

    public async UniTask ApplyAndHideAsync(CancellationToken token)
    {
        SetSlotsInteractable(false);
        SetRerollInteractable(false);

        if (_selectedSlot != null)
        {
            var card = _selectedSlot.Card;
            _reroll.MarkUsed(card);
            
            // await _selectedSlot.ShowFadeEffect(token);
            // await UniTask.Delay(250, cancellationToken: token);

            _selectedSlot = null;
        }

        await SlideOut(token);
        panelRoot.SetActive(false);
        ResetContainerPosition();

        SetSlotsInteractable(true);
        SetRerollInteractable(true);
    }

    public void HideImmediate()
    {
        StopAnim();
        _selectedSlot = null;
        panelRoot.SetActive(false);
        ResetContainerPosition();
    }


    private void OnSlotClicked(BoosterCardSlot clickedSlot)
    {
        if (_selectedSlot == clickedSlot)
        {
            _selectedSlot = null;
            RefreshSlotVisuals();
            SetRerollInteractable(true);
            OnClickCard?.Invoke(null);
            return;
        }

        bool hasEnoughMoney =
            DataManager.Instance.PlayerData.Money >= clickedSlot.RuntimePrice;

        if (!hasEnoughMoney)
        {
            if (ManagerAds.ins == null)
            {
                SelectSlot(clickedSlot);
                OnClickCard?.Invoke(clickedSlot.Card);
            }
            else
                ManagerAds.ins.ShowRewarded((x) =>
                {
                    SelectSlot(clickedSlot);
                    OnClickCard?.Invoke(clickedSlot.Card);
                }, "REWARD_BOOSTER");

            return;
        }

        GameManager.Instance.SpendMoney(clickedSlot.RuntimePrice);
        SelectSlot(clickedSlot);
        OnClickCard?.Invoke(clickedSlot.Card);
    }

    private void SelectSlot(BoosterCardSlot slot)
    {
        _selectedSlot = slot;
        AudioManager.Instance.PlaySFX(AudioManager.Instance.buySFx);
        RefreshSlotVisuals();
        SetRerollInteractable(false);
    }


    private void OnRerollClicked()
    {
        if (!_reroll.CanReroll) return;
        if (!_reroll.TryReroll()) return;

        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
        DoReroll(destroyCancellationToken).Forget();
    }

    private void OnRerollAdsClicked()
    {
        if (ManagerAds.ins == null)
        {
            _reroll.AddBonusReroll();
            OnRerollClicked();
        }
        else
        {
            ManagerAds.ins.ShowRewarded(_ =>
            {
                _reroll.AddBonusReroll();
                OnRerollClicked();
            }, "REWARD_REROLL");
        }
    }

    private async UniTaskVoid DoReroll(CancellationToken token)
    {
        SetSlotsInteractable(false);
        SetRerollInteractable(false);

        await cardsContainer
            .DOAnchorPosX(slideOffscreenX, slideOutDuration)
            .SetEase(Ease.InQuart)
            .WithCancellation(token);

        _selectedSlot = null;
        RefreshAllSlots();
        UpdateRerollState();

        cardsContainer.anchoredPosition =
            new Vector2(-slideOffscreenX, cardsContainer.anchoredPosition.y);

        await cardsContainer
            .DOAnchorPosX(0f, slideInDuration)
            .SetEase(Ease.OutQuart)
            .WithCancellation(token);

        SetSlotsInteractable(true);
        SetRerollInteractable(true);
    }

    // =============================================
    // Display
    // =============================================

    public void RefreshUnlockedCards()
    {
        _cachedAtWins = -1;
        _cachedUnlocked = null;
    }

    private void RefreshAllSlots()
    {
        _currentDisplay = _reroll.GetDisplayCards(AllUnlocked);

        for (int i = 0; i < slots.Count; i++)
        {
            if (i < _currentDisplay.Count)
            {
                var card = _currentDisplay[i];
                int runtimePrice = _boosterExecutor.GetRuntimePrice(card);
                slots[i].Setup(_currentDisplay[i], runtimePrice);
            }
            else
                slots[i].Hide();
        }
    }

    private void RefreshSlotVisuals()
    {
        foreach (var slot in slots)
        {
            if (!slot.gameObject.activeSelf) continue;

            bool isSelected = slot == _selectedSlot;
            bool shouldDim = _selectedSlot != null && !isSelected;

            slot.SetSelected(isSelected);
            slot.SetDim(shouldDim);
        }
    }

    private void UpdateRerollState()
    {
        bool canFree = _reroll.CanReroll;
        rerollButton.gameObject.SetActive(canFree);
        if (rerollUsedIndicator != null)
            rerollUsedIndicator.SetActive(!canFree);
        if (rerollAdsButton != null)
            rerollAdsButton.gameObject.SetActive(!canFree);
    }

    // =============================================
    // Animation helpers
    // =============================================

    private async UniTaskVoid SlideIn(CancellationToken token)
    {
        StopAnim();
        _animCts = new CancellationTokenSource();
        var linked = CancellationTokenSource
            .CreateLinkedTokenSource(token, _animCts.Token);

        ResetContainerPosition();
        await cardsContainer
            .DOAnchorPosX(0f, slideInDuration)
            .SetEase(Ease.OutQuart)
            .WithCancellation(linked.Token);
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
    }

    private void StopAnim()
    {
        cardsContainer.DOKill();
        _animCts?.Cancel();
        _animCts?.Dispose();
        _animCts = null;
    }

    private void ResetContainerPosition()
    {
        cardsContainer.anchoredPosition =
            new Vector2(slideOffscreenX, cardsContainer.anchoredPosition.y);
    }

    private void SetSlotsInteractable(bool v)
    {
        foreach (var slot in slots) slot.SetInteractable(v);
    }

    private void SetRerollInteractable(bool v)
    {
        if (rerollButton.gameObject.activeSelf) rerollButton.interactable = v;
        if (rerollAdsButton != null &&
            rerollAdsButton.gameObject.activeSelf) rerollAdsButton.interactable = v;
    }

    public BoosterCardSO GetSelectedCard()
    {
        if (_selectedSlot == null) return null;
        
        return _selectedSlot.Card;
    }

    private void OnDestroy() => StopAnim();

    private void OnDiable() => StopAnim();
}