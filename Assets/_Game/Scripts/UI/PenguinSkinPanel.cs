using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PenguinSkinPanel : PopupUI
{
    [SerializeField] private ItemPenguinSkinUI skinUIPrefab;
    [SerializeField] private RectTransform content;
    [SerializeField] private Button exitButton;
    [SerializeField] private PenguinSkinDatabaseSO  skinDatabase;
    
    private readonly List<ItemPenguinSkinUI> _itemPenguinSkinUis = new();
    
    private ItemPenguinSkinUI _currentEquippedUI;
    private GameObject _currentPreview;
    private HomeNavigator navigator;

    // =============================================
    // Init
    // =============================================

    public void Init(HomeNavigator navigator)
    {
        this.navigator = navigator;

        exitButton.onClick.AddListener(() => this.navigator.GoToMenu());
        
        var unlockIds = DataManager.Instance.PenguinSkinUnlock;

        for (int i = 0; i < unlockIds.Count; i++)
            SpawnAndRegisterSkinUI();
    }

    private void OnEnable()
    {
        ShowItems();
    }
    
    private void ShowItems()
    {
        RefreshItems();
    }

    // =============================================
    // Refresh
    // =============================================
    public void Refresh() => RefreshItems();

    private void RefreshItems()
    {
        var playerData = DataManager.Instance.PlayerData;
        
        var dic = DataManager.Instance.PenguinSkinMap;
        var idUnlocks = DataManager.Instance.PenguinSkinUnlock;
        
        while (_itemPenguinSkinUis.Count < idUnlocks.Count)
            SpawnAndRegisterSkinUI();

        int k = 0;
        foreach (var idUnlock in idUnlocks)
        {
            var skinSO = skinDatabase.GetById(idUnlock);
            if (skinSO == null) continue;
            
            bool equipped = playerData.IsEquipped(idUnlock, SkinType.PenguinSkin);

            _itemPenguinSkinUis[k].Setup(
                skinSO,
                DataManager.Instance.GetRuntimeData(skinSO.Id, SkinType.PenguinSkin),
                equipped);
            
            _itemPenguinSkinUis[k].gameObject.SetActive(true);
            
            if (equipped)
            {
                _currentEquippedUI = _itemPenguinSkinUis[k];
            }
            
            k++;
        }

        // Ẩn item thừa
        for (int i = idUnlocks.Count; i < _itemPenguinSkinUis.Count; i++)
            _itemPenguinSkinUis[i].gameObject.SetActive(false);
    }
    // =============================================
    // Item events
    // =============================================

    private void OnItemEquipClicked(ItemPenguinSkinUI item)
    {
        GameManager.Instance.EquipSkin(item.Id, SkinType.PenguinSkin);

        // Cập nhật state UI: item cũ → Equip, item mới → Equipped
        if (_currentEquippedUI != null && _currentEquippedUI != item)
            _currentEquippedUI.SetState(SkinState.Equip);

        item.SetState(SkinState.Equipped);
        _currentEquippedUI = item;
    }

    // =============================================
    // Helpers
    // =============================================

    private void SpawnAndRegisterSkinUI()
    {
        var item = Instantiate(skinUIPrefab, content);
        item.OnEquipClicked  += OnItemEquipClicked;
        _itemPenguinSkinUis.Add(item);
    }
    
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