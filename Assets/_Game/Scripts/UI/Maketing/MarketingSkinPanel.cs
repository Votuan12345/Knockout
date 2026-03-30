using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class MarketingSkinPanel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private List<SkinTap>            skinTaps = new();
    [SerializeField] private MarketingItemSkinUI      itemPrefab;
    [SerializeField] private RectTransform            content;
    [SerializeField] private Button                   exitButton;
    [SerializeField] private PlayerSkinManager outfitSkinManager;
    [SerializeField] private PlayerSkinManager penguinSkinManager;
    [SerializeField] private PlayerSkinManager arrowSkinManager;
    
    private readonly List<MarketingItemSkinUI> _itemUIs = new();

    private SkinTap            _currentTap;
    private MarketingItemSkinUI _currentEquippedUI;

    // =============================================
    // Init
    // =============================================

    private void Start()
    {
        exitButton.onClick.AddListener(Hide);

        foreach (var tap in skinTaps)
        {
            tap.Init();
            tap.OnTapClicked += OnTapClicked;
        }

        // Pre-spawn đủ item cho tab nhiều nhất
        int maxCount = 0;
        foreach (var tap in skinTaps)
            if (tap.SkinDatabase.GetAll().Count > maxCount)
                maxCount = tap.SkinDatabase.GetAll().Count;

        for (int i = 0; i < maxCount; i++)
            SpawnItem();

        // Show tab đầu tiên
        if (skinTaps.Count > 0)
            ShowTab(skinTaps[0]);
    }

    private void OnDestroy()
    {
        foreach (var tap in skinTaps)
            tap.OnTapClicked -= OnTapClicked;
    }

    // =============================================
    // Tab
    // =============================================

    private void OnTapClicked(SkinTap tap) => ShowTab(tap);

    private void ShowTab(SkinTap tap)
    {
        if (tap == null || _currentTap == tap) return;

        _currentTap?.SetTabVisible(false);
        tap.SetTabVisible(true);
        _currentTap = tap;

        RefreshItems();
    }

    // =============================================
    // Refresh
    // =============================================

    private void RefreshItems()
    {
        if (_currentTap == null) return;

        var allSkins   = _currentTap.SkinDatabase.GetAll();
        var playerData = DataManager.Instance.PlayerData;

        while (_itemUIs.Count < allSkins.Count)
            SpawnItem();

        for (int i = 0; i < allSkins.Count; i++)
        {
            var skinSO  = allSkins[i];
            if (skinSO == null) continue;

            bool equipped = playerData.IsEquipped(skinSO.Id, _currentTap.Type);

            _itemUIs[i].Setup(skinSO, equipped);
            _itemUIs[i].gameObject.SetActive(true);

            if (equipped)
                _currentEquippedUI = _itemUIs[i];
        }

        for (int i = allSkins.Count; i < _itemUIs.Count; i++)
            _itemUIs[i].gameObject.SetActive(false);
    }

    // =============================================
    // Equip — tự unlock nếu chưa mở khóa
    // =============================================

    private void OnEquipClicked(MarketingItemSkinUI item)
    {
        if (_currentTap == null) return;
        
        GameManager.Instance.UnlockSkinDirect(item.Id, _currentTap.Type);
        GameManager.Instance.EquipSkin(item.Id, _currentTap.Type);

        switch (_currentTap.Type)
        {
            case SkinType.CharacterSkin:
                outfitSkinManager.ChangeSkin(item.Id);
                break;
            case SkinType.ArrowSkin:
                arrowSkinManager.ChangeSkin(item.Id);
                break;
            case SkinType.PenguinSkin:
                penguinSkinManager.ChangeSkin(item.Id);
                break;
        }
        
        _currentEquippedUI?.UpdateUI(false);
        item.UpdateUI(true);
        _currentEquippedUI = item;
    }

    // =============================================
    // Helpers
    // =============================================

    private void SpawnItem()
    {
        var item = Instantiate(itemPrefab, content);
        item.OnEquipClicked += OnEquipClicked;
        _itemUIs.Add(item);
    }

    public void Show() => gameObject.SetActive(true);
    public void Hide() => gameObject.SetActive(false);
}