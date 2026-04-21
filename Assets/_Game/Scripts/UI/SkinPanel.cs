using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class SkinPanel : PopupUI
{
    [SerializeField] private List<SkinTap> skinTaps = new();
    [SerializeField] private ItemSkinUI skinUIPrefab;
    [SerializeField] private RectTransform content;
    [SerializeField] private Button exitButton;
    [SerializeField] private ScrollRect scrollRect;
    
    private readonly List<ItemSkinUI> _itemSkinUis = new();

    private SkinTap _currentTap;
    private ItemSkinUI _currentEquippedUI;
    private GameObject _currentPreview;
    private HomeNavigator navigator;
    private CameraRender cameraRender;
    
    // =============================================
    // Init
    // =============================================

    public void Init(HomeNavigator navigator, CameraRender cameraRender)
    {
        this.navigator = navigator;
        this.cameraRender = cameraRender;
        
        exitButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
            this.navigator.GoToMenu();
        });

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
            ShowTab(skinTaps[0], true);
    }

    protected override void OnDestroy()
    {
        foreach (var tap in skinTaps)
            tap.OnTapClicked -= OnTapClicked;
    }

    // =============================================
    // Tab
    // =============================================

    private void OnTapClicked(SkinTap tap)
    {
        ButtonSfx();
        ShowTab(tap);    
    }

    private void ShowTab(SkinTap tap, bool force = false)
    {
        if (tap == null || tap == null) return;
        if(_currentTap == tap && !force) return;
        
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
        ResetScrollAsync().Forget();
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

            bool equipped = playerData.IsEquipped(skinSO.Id, _currentTap.Type);

            _itemSkinUis[i].Setup(
                skinSO,
                DataManager.Instance.GetRuntimeData(skinSO.Id, _currentTap.Type),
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
        
        ButtonSfx();
        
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

        ManagerAds.ins.ShowRewarded((x) =>
        {
            GameManager.Instance.UnlockSkin(item.Id, _currentTap.Type);

            // Refresh item này: có thể đã unlock + equipped
            var playerData = DataManager.Instance.PlayerData;
            bool equipped  = playerData.IsEquipped(item.Id, _currentTap.Type);

            item.Setup(
                GetSkinSO(item.Id),
                DataManager.Instance.GetRuntimeData(item.Id, _currentTap.Type),
                equipped
            );

            if (equipped)
            {
                if (_currentEquippedUI != null && _currentEquippedUI != item)
                    _currentEquippedUI.SetState(SkinState.Equip);

                _currentEquippedUI = item;
                _currentTap.ShowPreview(item.Id, ref _currentPreview);
            }
        }, "REWARD_UNLOCK_SKIN");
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

    private SkinDataSO GetSkinSO(string id)
        => _currentTap?.SkinDatabase.GetById(id);

    public override void Show(Action callback = null)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_popup);
        base.Show(callback);
        cameraRender.ChangeCharacterPreview();
        panel.SetActive(true);
    }

    public override void Hide(Action callback = null)
    {
        panel.SetActive(false);
        cameraRender.Hide();
        
        // reset current preview
        if (_currentPreview != null)
        {
            _currentPreview.SetActive(false);
            _currentPreview = null;
        }
    }
    
    public void ButtonSfx()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
    }
    
    private async UniTaskVoid ResetScrollAsync()
    {
        await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
        scrollRect.verticalNormalizedPosition = 1f;
    }
}