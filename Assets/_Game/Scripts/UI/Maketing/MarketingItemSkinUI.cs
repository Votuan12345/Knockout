// =============================================
using System;
using UnityEngine;
using UnityEngine.UI;

public class MarketingItemSkinUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image    bgImage;
    [SerializeField] private Image    iconImage;
    [SerializeField] private GameObject equippedObject;
    [SerializeField] private Button   equipButton;

    private SkinDataSO _dataSO;

    public string Id => _dataSO?.Id;

    public event Action<MarketingItemSkinUI> OnEquipClicked;

    private void Awake()
    {
        equipButton.onClick.AddListener(() => OnEquipClicked?.Invoke(this));
    }

    public void Setup(SkinDataSO skinDataSO, bool equipped)
    {
        _dataSO = skinDataSO;

        if (iconImage != null) iconImage.sprite = skinDataSO.Icon;
        if (bgImage   != null) bgImage.sprite   = skinDataSO.Background;

        UpdateUI(equipped);
    }

    public void UpdateUI(bool equipped)
    {
        equippedObject.SetActive(equipped);
        equipButton.gameObject.SetActive(!equipped);
    }
}