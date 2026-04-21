using System;
using System.Collections.Generic;
using DG.Tweening;
using Firebase.Analytics;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GachaShopUI : PopupUI
{
    [Header("References")]
    [SerializeField] private GachaDatabaseSO database;
    [SerializeField] private GachaTierUI tierPrefab;
    [SerializeField] private RectTransform scrollContent;
    [SerializeField] private GachaOpenUI gachaOpenUI;
    [SerializeField] private RectTransform gachaContentPanel;
    [SerializeField] private Button closeButton;
    
    [Header("Tabs")]
    [SerializeField] private List<GachaTabUI> tabs;

    [Header("Coin")]
    [SerializeField] private TextMeshProUGUI coinText;

    private readonly List<GachaTierUI> _tierUIs = new();
    private GachaTabType _currentTab = GachaTabType.Penguin;

    private HomeNavigator navigator;
    private Vector2 _savedNormalized;
    private CameraRender cameraRender;
    
    [ShowInInspector, ReadOnly]
    private bool _canClick = true;
    
    // =============================================
    // Init
    // =============================================

    private void Start()
    {
        closeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
            navigator.GoToMenu();
        });
    }

    public void Init(HomeNavigator navigator, CameraRender cameraRender)
    {
        this.navigator = navigator;
        this.cameraRender = cameraRender;
        if (tabs != null && tabs.Count > 0)
        {
            foreach (var tab in tabs)
                tab.OnTabClicked += SwitchTab;
        }
        
        // spawn 
        var tiers = database.GetTiers(GachaTabType.Penguin);
        
        while (_tierUIs.Count < tiers.Count)
        {
            var ui = Instantiate(tierPrefab, scrollContent);
            ui.OnGachaClicked += OnGachaClicked;
            _tierUIs.Add(ui);
        }
    }

    public override void Show(System.Action callback = null)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.openShopGachaSkinSfx);
        cameraRender.ChangeGachaPreview();
        RefreshCoin();
        SwitchTab(_currentTab);
        gameObject.SetActive(true);
        callback?.Invoke();
        
        FirebaseAnalytics.LogEvent("open_gacha_shop");
    }

    public override void Hide(Action callback = null)
    {
        gameObject.SetActive(false);
        cameraRender.Hide();
        callback?.Invoke();
    }
    
    protected override void OnDestroy()
    {
        base.OnDestroy();
        foreach (var tab in tabs)
            tab.OnTabClicked -= SwitchTab;

        foreach (var tier in _tierUIs)
            tier.OnGachaClicked -= OnGachaClicked;
    }

    // =============================================
    // Tab
    // =============================================

    private void SwitchTab(GachaTabType type)
    {
        _currentTab = type;

        if (tabs != null && tabs.Count > 0)
        {
            foreach (var tab in tabs)
                tab.SetActive(tab.Type == type);
        }

        RefreshTierList(database.GetTiers(type));
    }

    // =============================================
    // Tier list
    // =============================================

    private void RefreshTierList(List<GachaTierSO> tiers)
    {
        while (_tierUIs.Count < tiers.Count)
        {
            var ui = Instantiate(tierPrefab, scrollContent);
            ui.OnGachaClicked += OnGachaClicked;
            _tierUIs.Add(ui);
        }

        for (int i = 0; i < tiers.Count; i++)
        {
            _tierUIs[i].Setup(tiers[i], i + 1);
            _tierUIs[i].gameObject.SetActive(true);
        }

        for (int i = tiers.Count; i < _tierUIs.Count; i++)
            _tierUIs[i].gameObject.SetActive(false);
    }

    // =============================================
    // Gacha
    // =============================================

    private void OnGachaClicked(GachaTierSO tier, GachaType type)
    {
        if (!_canClick) return;
        _canClick = false;

        var result = type switch
        {
            GachaType.Ads  => GachaManager.Instance.GachaByAds(tier),
            GachaType.Free => GachaManager.Instance.GachaByFree(tier),
            _              => GachaManager.Instance.GachaByCoin(tier)
        };

        if (type != GachaType.Ads && result.IsSuccess)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.buySFx);

        HandleResult(result, tier.EggSprite, tier.EggMesh,
            tier.LocalScale, tier.LocalPosition, tier.EggMaterials);
    }

    private void HandleResult(GachaResult result, Sprite eggSprite, Mesh eggMesh, Vector3 localScale, Vector3 localPosition, Material[] eggMaterials)
    {
        if (!result.IsSuccess)
        {
            HandleFail(result.FailReason);
            _canClick = true;
            return;
        }

        RefreshCoin();
        
        gachaContentPanel.DOScale(Vector3.zero, 0.2f)
            .SetEase(Ease.InBack)
            .SetLink(gameObject)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                gachaContentPanel.gameObject.SetActive(false);
                
                gachaOpenUI.ShowGacha(result, eggSprite, eggMesh, localScale, localPosition, eggMaterials, onClose: () =>
                {
                    gachaContentPanel.gameObject.SetActive(true);
                    gachaContentPanel.DOScale(Vector3.one, 0.25f)
                        .SetUpdate(true)
                        .SetLink(gameObject)
                        .SetEase(Ease.OutBack);
                    
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_popup);
                    _canClick = true;
                });
            });
    }
    
    private void HandleFail(GachaFailReason reason)
    {
        switch (reason)
        {
            case GachaFailReason.NotEnoughCoin:
                GameLogger.Log("Không đủ coin");
                break;
            case GachaFailReason.AdsNotReady:
                GameLogger.Log("Ads chưa sẵn sàng");
                break;
        }
    }

    private void RefreshCoin()
    {
        if (coinText != null)
        {
            int value = DataManager.Instance.PlayerData.Money;

            using (var sb = MoneyFormatter.Format(value))
            {
                coinText.SetText(sb.ToString());
            }
        }
    }
}