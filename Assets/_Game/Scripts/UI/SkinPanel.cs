using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkinPanel : PopupUI
{
    [SerializeField] private List<SkinTap> skinTaps = new();
    [SerializeField] private ItemSkinUI skinUIPrefab;
    [SerializeField] private RectTransform content;
    [SerializeField] private Button exitButton;

    private readonly List<ItemSkinUI> _itemSkinUis = new();

    private SkinTap _currentTap;
    private ItemSkinUI _currentEquippedUI;
    private GameObject _currentPreview;
    private HomeNavigator navigator;

    // =============================================
    // Init
    // =============================================

    public void Init(HomeNavigator navigator)
    {
        this.navigator = navigator;

        exitButton.onClick.AddListener(() => this.navigator.GoToMenu());

        foreach (var tap in skinTaps)
        {
            tap.Init();
            tap.OnTapClicked += OnTapClicked;
        }
        
        int maxCount = 0;
        foreach (var tap in skinTaps)
            if (tap.SkinDatabase.GetAll().Count > maxCount)
                maxCount = tap.SkinDatabase.GetAll().Count;

        for (int i = 0; i < maxCount; i++)
            SpawnAndRegisterSkinUI();
    }

    private void OnEnable()
    {
        if (skinTaps.Count > 0)
            ShowTab(skinTaps[0]);
    }

    protected override void OnDestroy()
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

        // Reset preview
        if (_currentPreview != null)
        {
            _currentPreview.SetActive(false);
            _currentPreview = null;
        }

        RefreshItems();
    }

    // =============================================
    // Refresh
    // =============================================
    public void Refresh() => RefreshItems();

    private void RefreshItems()
    {
        if (_currentTap == null) return;

        var allSkins = _currentTap.SkinDatabase.GetAll();
        var playerData = DataManager.Instance.PlayerData;
        
        while (_itemSkinUis.Count < allSkins.Count)
            SpawnAndRegisterSkinUI();

        for (int i = 0; i < allSkins.Count; i++)
        {
            var skinSO = allSkins[i];
            if (skinSO == null) continue;

            bool equipped = IsEquipped(skinSO.Id, _currentTap.Type, playerData);

            _itemSkinUis[i].Setup(
                skinSO,
                GetRuntimeData(skinSO.Id, _currentTap.Type),
                equipped
            );

            // Update preview model của item đang equipped
            if (equipped)
            {
                _currentTap.ShowPreview(skinSO.Id, ref _currentPreview);
                _currentEquippedUI = _itemSkinUis[i];
            }

            _itemSkinUis[i].gameObject.SetActive(true);
        }

        // Ẩn item thừa
        for (int i = allSkins.Count; i < _itemSkinUis.Count; i++)
            _itemSkinUis[i].gameObject.SetActive(false);
    }

    // =============================================
    // Item events
    // =============================================

    private void OnItemEquipClicked(ItemSkinUI item)
    {
        if (_currentTap == null) return;

        GameManager.Instance.EquipSkin(item.Id, _currentTap.Type);

        // Cập nhật state UI: item cũ → Equip, item mới → Equipped
        if (_currentEquippedUI != null && _currentEquippedUI != item)
            _currentEquippedUI.SetState(SkinState.Equip);

        item.SetState(SkinState.Equipped);
        _currentEquippedUI = item;

        // Cập nhật preview
        _currentTap.ShowPreview(item.Id, ref _currentPreview);
    }

    private void OnItemUnlockClicked(ItemSkinUI item)
    {
        if (_currentTap == null) return;

        GameManager.Instance.UnlockSkin(item.Id, _currentTap.Type);

        // Refresh item này: có thể đã unlock + equipped
        var playerData = DataManager.Instance.PlayerData;
        bool equipped  = IsEquipped(item.Id, _currentTap.Type, playerData);

        item.Setup(
            GetSkinSO(item.Id),
            GetRuntimeData(item.Id, _currentTap.Type),
            equipped
        );

        if (equipped)
        {
            if (_currentEquippedUI != null && _currentEquippedUI != item)
                _currentEquippedUI.SetState(SkinState.Equip);

            _currentEquippedUI = item;
            _currentTap.ShowPreview(item.Id, ref _currentPreview);
        }

        DataManager.Instance.SavePlayerData();
    }

    // =============================================
    // Helpers
    // =============================================

    private void SpawnAndRegisterSkinUI()
    {
        var item = Instantiate(skinUIPrefab, content);
        item.OnEquipClicked  += OnItemEquipClicked;
        item.OnUnlockClicked += OnItemUnlockClicked;
        _itemSkinUis.Add(item);
    }

    private bool IsEquipped(string id, SkinType type, PlayerData playerData)
    {
        return type switch
        {
            SkinType.CharacterSkin => playerData.EquippedOutfitId.Equals(id),
            SkinType.ArrowSkin     => playerData.EquippedArrowSkinId.Equals(id),
            SkinType.PenguinSkin   => playerData.EquippedPenguinSkinId.Equals(id),
            _                      => false
        };
    }

    private SkinRuntimeData GetRuntimeData(string id, SkinType type)
    {
        return type switch
        {
            SkinType.CharacterSkin => DataManager.Instance.GetOutfit(id),
            SkinType.ArrowSkin     => DataManager.Instance.GetArrowSkin(id),
            SkinType.PenguinSkin   => DataManager.Instance.GetPenguinSkin(id),
            _                      => null
        };
    }

    private SkinDataSO GetSkinSO(string id)
        => _currentTap?.SkinDatabase.GetById(id);

    public override void Show(Action callback = null)
    {
        base.Show(callback);
        panel.SetActive(true);
    }

    public override void Hide(Action callback = null)
    {
        panel.SetActive(false);
    }
}