using System.Collections.Generic;
using System;
using Cysharp.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GachaTierUI : MonoBehaviour
{
    [Header("Info")]
    [SerializeField] private Image eggImage;
    [SerializeField] private TextMeshProUGUI tierNameText;
    [SerializeField] private Image bgTier;
    [SerializeField] private TextMeshProUGUI tierOderTxt;
    
    [Header("Cost")]
    [SerializeField] private TextMeshProUGUI coinCostText;
    [SerializeField] private TextMeshProUGUI adsCostText;

    [Header("Items")]
    [SerializeField] private GachaItemUI itemPrefab;
    [SerializeField] private RectTransform itemContent;

    [Header("Buttons")]
    [SerializeField] private Button coinButton;
    [SerializeField] private Button adsButton;

    private bool canClick;
    private GachaTierSO _data;
    private readonly List<GachaItemUI> _itemUIs = new();
    private int currentAds = 0;
    private int totalAdsCount = 0;
    
    public event Action<GachaTierSO, bool> OnGachaClicked; // bool = isAds

    private void Awake()
    {
        coinButton.onClick.AddListener(() => OnClickGachaButton());
        adsButton.onClick.AddListener(()  => OnClickAdsButton());
    }

    public void Setup(GachaTierSO data, int oder)
    {
        _data = data;

        canClick = true;
        eggImage.sprite   = data.EggSprite;
        tierNameText.text = data.TierName;
        coinCostText.text = data.CoinCost.ToString();
        bgTier.sprite = data.BgTier;
        tierOderTxt.SetText(ZString.Concat("Tier ", data.TierNumber));
        totalAdsCount = data.AdsCost;

        currentAds = 0;
        UpdateCurrentAdsTxt();
        
        RefreshItems(data);
    }

    private void RefreshItems(GachaTierSO data)
    {
        while (_itemUIs.Count < data.Items.Count)
            _itemUIs.Add(Instantiate(itemPrefab, itemContent));

        for (int i = 0; i < data.Items.Count; i++)
        {
            var item    = data.Items[i];
            float pct   = data.GetItemPercent(item);
            bool owned  = IsOwned(item);

            _itemUIs[i].Setup(item, pct, owned);
            _itemUIs[i].gameObject.SetActive(true);
        }

        for (int i = data.Items.Count; i < _itemUIs.Count; i++)
            _itemUIs[i].gameObject.SetActive(false);
    }

    private bool IsOwned(GachaItemSO item)
    {
        var skinSO  = GameManager.Instance.GetSkinSO(item.Id, item.SkinType);
        var runtime = GetRuntime(item.Id, item.SkinType);
        return skinSO != null && runtime != null && runtime.IsUnlocked(skinSO);
    }

    private void OnClickAdsButton()
    {
        if(!canClick) return;
        canClick = false;
        
        ManagerAds.ins.ShowRewarded((x) =>
        {
            currentAds++;
        
            if (currentAds >= totalAdsCount)
            {
                currentAds = 0;
                OnGachaClicked?.Invoke(_data, true);
            }
        
            UpdateCurrentAdsTxt();
        }, "REWARD_GACHA");
    }

    private void OnClickGachaButton()
    {
        if (!canClick) return;
        canClick = false;
        OnGachaClicked?.Invoke(_data, false);
    }
    
    private void UpdateCurrentAdsTxt()
    {
        adsCostText.SetText(ZString.Concat(currentAds, "/", _data.AdsCost));
    }
    
    private SkinRuntimeData GetRuntime(string id, SkinType type)
    {
        return type switch
        {
            SkinType.CharacterSkin => DataManager.Instance.GetOutfit(id),
            SkinType.ArrowSkin     => DataManager.Instance.GetArrowSkin(id),
            SkinType.PenguinSkin   => DataManager.Instance.GetPenguinSkin(id),
            _                      => null
        };
    }

    private void OnDisable()
    {
        canClick = true;
    }
}