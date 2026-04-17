using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoosterCardSlot : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button button;
    [SerializeField] private Image  iconImage;
    [SerializeField] private TextMeshProUGUI nameTxt;
    [SerializeField] private TextMeshProUGUI priceTxt;
    [SerializeField] private GameObject      selectedIndicator;
    [SerializeField] private GameObject mask;
    [SerializeField] private GameObject rewardAdsObject;
    [SerializeField] private GameObject buyObject;
    
    private BoosterCardSO _card;
    private bool          _isSelected;

    public BoosterCardSO Card      => _card;
    public bool          IsSelected => _isSelected;
    
    public RectTransform RectTransform {get; private set;}
    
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

    public void Setup(BoosterCardSO card)
    {
        _card       = card;
        _isSelected = false;

        iconImage.sprite = card.icon;
        nameTxt.SetText(card.cardName);
        priceTxt.SetText(card.price.ToString());

        SetSelected(false);
        SetInteractable(true);
        gameObject.SetActive(true);

        UpdateUI();
    }

    private void HandleOnCoinChanged(int coin)
    {
        UpdateUI();
    }
    
    private void UpdateUI()
    {
        if(DataManager.Instance.PlayerData.Money >= Card.price)
        {
            if (rewardAdsObject != null) rewardAdsObject.SetActive(false);
            if (buyObject != null) buyObject.SetActive(true);
        }
        else
        {
            if (rewardAdsObject != null) rewardAdsObject.SetActive(true);
            if (buyObject != null) buyObject.SetActive(false);
        }
    }

    public void SetSelected(bool selected)
    {
        _isSelected = selected;
        if (selectedIndicator != null)
            selectedIndicator.SetActive(selected);
        
        GameLogger.Log($"[BoosterCardSlot] SetSelected: {Card.cardName} | Selected: {selected}");
         if(transform.localScale != Vector3.one && !selected)
         {
             transform.DOKill();
             transform.DOScale(1f, 0.2f)
                 .SetEase(Ease.OutSine)
                 .SetLink(gameObject);
         }
         else if(selected)
         {
             transform.DOKill();
             transform.DOScale(1.1f, 0.2f)
                 .SetEase(Ease.OutSine)
                 .SetLink(gameObject);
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
}