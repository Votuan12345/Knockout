using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BoosterSelectionUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject          panelRoot;
    [SerializeField] private RectTransform       cardsContainer;   
    [SerializeField] private List<BoosterCardSlot> slots;         
    [SerializeField] private Button              rerollButton;
    [SerializeField] private Button              rerollAdsButton;
    [SerializeField] private GameObject          rerollUsedIndicator; 

    [Header("Slide Animation")]
    [SerializeField] private float slideOffscreenX  = -550;
    [SerializeField] private float slideDuration    = 0.35f;

    // Runtime
    private PlayerBoosterInventory _inventory;
    private readonly RerollSystem  _reroll = new();

    private BoosterCardSlot _selectedSlot;
    private bool            _hasUsedBoosterThisMatch;
    private List<BoosterCardSO> _currentDisplay = new();
    private CancellationTokenSource _rerollCts;
    
    public event Action<BoosterCardSO> OnBoosterConfirmed;

    // =============================================
    // Init
    // =============================================

    public void Init(PlayerBoosterInventory inventory)
    {
        _inventory = inventory;
        
        rerollButton.onClick.AddListener(OnRerollClicked);

        if (rerollAdsButton != null)
            rerollAdsButton.onClick.AddListener(OnRerollAdsClicked);

        foreach (var slot in slots)
            slot.OnSlotClicked += OnSlotClicked;

        panelRoot.SetActive(false);
        cardsContainer.anchoredPosition = new Vector2(0, cardsContainer.anchoredPosition.y);
    }
    
    public void ResetForNewMatch()
    {
        _hasUsedBoosterThisMatch = false;
        _selectedSlot            = null;
        _reroll.ResetForNewMatch();
        panelRoot.SetActive(false);
    }

    // =============================================
    // Show / Hide (gọi từ PenguinPhase)
    // =============================================
    
    public void Show()
    {
        if (_hasUsedBoosterThisMatch) return;
        if (_inventory.Count == 0) return;
        _reroll.ResetForNewTurn();
        _selectedSlot = null;
        
        RefreshDisplay(animate: false);
        panelRoot.SetActive(true);
        UpdateRerollButtonState();
    }

    // =============================================
    // Button Handlers
    // =============================================

    private void OnRerollClicked()
    {
        if (!_reroll.CanReroll) return;
        if (!_reroll.TryReroll()) return;
        if (_hasUsedBoosterThisMatch) return;

        StartReroll();
    }

    private void OnRerollAdsClicked()
    {
        if (_hasUsedBoosterThisMatch) return;
        
        if (ManagerAds.ins == null)
        {
            StartReroll();
        }
        else
        {
            ManagerAds.ins.ShowRewarded((x) =>
            {
                StartReroll();
            }, "REWARD_REROLL");
        }
    }

    private void OnSlotClicked(BoosterCardSlot clickedSlot)
    {
        if (_selectedSlot == clickedSlot)
        {
            _selectedSlot = null;
            _hasUsedBoosterThisMatch = false;
            RefreshSlotVisuals();
            OnBoosterConfirmed?.Invoke(null);
            SetInteractableButton(true);
            return;
        }
        
        if (DataManager.Instance.PlayerData.Money < clickedSlot.Card.price)
        {
            GameLogger.Log("[BoosterUI] Not enough money to select");
            return;
        }

        DataManager.Instance.PlayerData.SpendMoney(clickedSlot.Card.price);
        _hasUsedBoosterThisMatch = true;

        OnBoosterConfirmed?.Invoke(clickedSlot.Card);
        
        _selectedSlot = clickedSlot;
        RefreshSlotVisuals();
        SetInteractableButton(false);
    }

    // =============================================
    // Display Logic
    // =============================================

    private void RefreshDisplay(bool animate)
    {
        _currentDisplay = _reroll.GetDisplayCards(_inventory.Cards);
        ApplyDisplayToSlots();
    }

    private void ApplyDisplayToSlots()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (i < _currentDisplay.Count)
                slots[i].Setup(_currentDisplay[i]);
            else
                slots[i].Hide();
        }

        _selectedSlot = null;
        RefreshSlotVisuals();
    }

    private void RefreshSlotVisuals()
    {
        foreach (var slot in slots)
        {
            if (!slot.gameObject.activeSelf) continue;

            bool isSelected = slot == _selectedSlot;
            slot.SetSelected(isSelected);
            GameLogger.Log($"[BoosterUI] Slot {slot.Card.cardName} | Selected: {isSelected}");
            bool shouldDim = _selectedSlot != null && !isSelected;
            slot.SetDim(shouldDim);
        }
    }

    private void UpdateRerollButtonState()
    {
        bool canFree = _reroll.CanReroll;

        rerollButton.gameObject.SetActive(canFree);

        if (rerollUsedIndicator != null)
            rerollUsedIndicator.SetActive(!canFree);

        if (rerollAdsButton != null)
            rerollAdsButton.gameObject.SetActive(!canFree);
    }

    // =============================================
    // Animation
    // =============================================

    private void StartReroll()
    {
        _rerollCts?.Cancel();
        
        _rerollCts = new CancellationTokenSource();
        SlideAndRefresh(_rerollCts.Token).Forget();
    }
    
    private async UniTaskVoid SlideAndRefresh(CancellationToken token)
    {
        SetInteractableButton(false);
        SetSlotsInteractable(false);
        
        await cardsContainer
            .DOAnchorPosX(slideOffscreenX, slideDuration)
            .SetEase(Ease.InQuart)
            .WithCancellation(token);
        
        var pos = cardsContainer.anchoredPosition;
        cardsContainer.anchoredPosition = new Vector2(-slideOffscreenX, pos.y);
        
        RefreshDisplay(animate: false);
        UpdateRerollButtonState();
        
        await cardsContainer
            .DOAnchorPosX(0f, slideDuration)
            .SetEase(Ease.OutQuart)
            .WithCancellation(token);

        SetInteractableButton(true);
        SetSlotsInteractable(true);
    }

    private void SetSlotsInteractable(bool interactable)
    {
        foreach (var slot in slots)
            slot.SetInteractable(interactable);
    }

    public void ResetHasUsedBoosterThisMatch()
    {
        _hasUsedBoosterThisMatch = false;
    }

    private void SetInteractableButton(bool interactable)
    {
        if(rerollButton.gameObject.activeSelf) rerollButton.interactable = interactable;
        if(rerollAdsButton.gameObject.activeSelf) rerollAdsButton.interactable = interactable;
    }
    
    public void Hide()
    {
        panelRoot.SetActive(false);
        StopRerollAnimation();
        if(!rerollAdsButton.interactable) rerollAdsButton.interactable = true;
        if(!rerollButton.interactable) rerollButton.interactable = true;
    }
    
    private void StopRerollAnimation()
    {
        cardsContainer.DOKill();
        cardsContainer.anchoredPosition = new Vector2(0, cardsContainer.anchoredPosition.y);
        
        if (_reroll != null)
        {
            _rerollCts?.Cancel();
            _rerollCts?.Dispose();
            _rerollCts = null;
        }
    }

    private void OnDestroy()
    {
        StopRerollAnimation();
    }
}