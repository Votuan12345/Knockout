using System;
using System.Collections.Generic;
using System.Threading;
using Coffee.UIEffects;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoosterCardSlot : MonoBehaviour
{
    [Header("References")] 
    [SerializeField] private Button button;

    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameTxt;
    [SerializeField] private TextMeshProUGUI priceTxt;
    [SerializeField] private GameObject selectedIndicator;
    [SerializeField] private GameObject mask;
    [SerializeField] private GameObject rewardAdsObject;
    [SerializeField] private Sprite selectedSprite;
    [SerializeField] private Sprite buttonSprite;
    [SerializeField] private Image buttonImage;
    [SerializeField] private GameObject selectedObject;
    [SerializeField] private GameObject buyObject;
    [SerializeField] private List<UIEffect> fadeEffects = new List<UIEffect>();

    private BoosterCardSO _card;
    private bool _isSelected;
    private int _runtimePrice;
    private Sequence fadeSequence;
    
    public BoosterCardSO Card => _card;
    public bool IsSelected => _isSelected;
    public int RuntimePrice => _runtimePrice;

    public RectTransform RectTransform { get; private set; }

    public event Action<BoosterCardSlot> OnSlotClicked;

    private void Awake()
    {
        RectTransform = GetComponent<RectTransform>();
        button.onClick.AddListener(HandleClick);
    }

    private void Start()
    {
        GameManager.Instance.OnCoinChanged += HandleOnCoinChanged;
    }

    // =============================================
    // Public API
    // =============================================

    public void Setup(BoosterCardSO card, int runtimePrice)
    {
        _card = card;
        _isSelected = false;
        _runtimePrice = runtimePrice;

        iconImage.sprite = card.icon;
        nameTxt.SetText(card.cardName);
        priceTxt.SetText(runtimePrice.ToString());

        SetSelected(false);
        SetInteractable(true);
        gameObject.SetActive(true);

        UpdateUI(_runtimePrice);
        SetDim(false);

        foreach (var effect in fadeEffects)
        {
            if (effect != null)
            {
                var e = effect;

                e.transitionRate = 0f;
            }
        }
    }

    private void HandleOnCoinChanged(int coin)
    {
        UpdateUI(_runtimePrice);
    }

    private void UpdateUI(int price)
    {
        if (_isSelected)
        {
            if (rewardAdsObject != null) rewardAdsObject.SetActive(false);
            if (buyObject != null) buyObject.SetActive(false);
            if (selectedObject != null) selectedObject.SetActive(true);
        }
        else
        {
            if (DataManager.Instance.PlayerData.Money >= price)
            {
                if (rewardAdsObject != null) rewardAdsObject.SetActive(false);
                if (buyObject != null) buyObject.SetActive(true);
                if (selectedObject != null) selectedObject.SetActive(false);
            }
            else
            {
                if (rewardAdsObject != null) rewardAdsObject.SetActive(true);
                if (buyObject != null) buyObject.SetActive(false);
                if (selectedObject != null) selectedObject.SetActive(false);
            }
        }
    }

    public void SetSelected(bool selected)
    {
        _isSelected = selected;
        if (selectedIndicator != null)
            selectedIndicator.SetActive(selected);

        buttonImage.sprite = selected ? selectedSprite : buttonSprite;
        UpdateUI(_runtimePrice);

        GameLogger.Log($"[BoosterCardSlot] SetSelected: {Card.cardName} | Selected: {selected}");

        if (transform.localScale != Vector3.one && !selected)
        {
            transform.DOKill();
            transform.DOScale(1f, 0.2f)
                .SetEase(Ease.OutSine)
                .SetLink(gameObject);
        }
        else if (selected)
        {
            transform.DOKill();
            transform.DOScale(1.1f, 0.2f)
                .SetEase(Ease.OutSine)
                .SetLink(gameObject);
        }
    }

    public async UniTask ShowFadeEffect(CancellationToken token)
    {
        fadeSequence?.Kill();

        button.interactable = false;

        fadeSequence = DOTween.Sequence()
            .SetLink(gameObject, LinkBehaviour.KillOnDestroy);

        foreach (var effect in fadeEffects)
        {
            if (effect != null && effect.gameObject.activeSelf)
            {
                var e = effect;

                e.transitionRate = 0f;

                fadeSequence.Join(
                    DOTween.To(() => e.transitionRate, x => e.transitionRate = x, 1f, 0.4f)
                        .SetEase(Ease.OutSine)
                );
            }
        }

        if (fadeSequence.Duration() <= 0f)
            return;

        try
        {
            await fadeSequence.Play().ToUniTask(cancellationToken: token);
        }
        catch (OperationCanceledException)
        {
        }
    }

    public void SetDim(bool dim)
    {
        if (mask != null)
            mask.SetActive(dim);
    }

    public void SetInteractable(bool interactable)
    {
        button.interactable = interactable;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = Vector3.one;
        selectedIndicator.SetActive(false);
    }

    // =============================================
    // Internal
    // =============================================

    private void HandleClick()
    {
        OnSlotClicked?.Invoke(this);
    }

#if UNITY_EDITOR
    [Button("Find UI Effects")]
    private void FindUIEffects()
    {
        fadeEffects.Clear();
        fadeEffects.AddRange(GetComponentsInChildren<UIEffect>(true));
    }
#endif
}