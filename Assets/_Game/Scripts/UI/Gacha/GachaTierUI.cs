using System.Collections.Generic;
using System;
using Cysharp.Text;
using TMPro;
using Unity.VisualScripting;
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
    [SerializeField] private Button freeButton;
    
    private GachaTierSO _data;
    private readonly List<GachaItemUI> _itemUIs = new();
    private int currentAds = 0;
    private int totalAdsCount = 0;

    public event Action<GachaTierSO, GachaType> OnGachaClicked;

    private void Awake()
    {
        coinButton.onClick.AddListener(() => OnClickGachaButton());
        adsButton.onClick.AddListener(()  => OnClickAdsButton());
        freeButton.onClick.AddListener(() => OnClickFreeButton());
    }

    public void Setup(GachaTierSO data, int oder)
    {
        _data = data;
        
        eggImage.sprite   = data.EggSprite;
        tierNameText.text = data.TierName;
        coinCostText.text = data.CoinCost.ToString();
        bgTier.sprite = data.BgTier;
        tierOderTxt.SetText(ZString.Concat("Tier ", data.TierNumber));
        totalAdsCount = data.AdsCost;

        currentAds = DataManager.Instance.GachaAdsProgress.GetAdsWatched(data.TierName);
        var hasUsedFirstFreeGacha = DataManager.Instance.GachaAdsProgress.GetHasUsedFirstFreeGacha(data.TierName);
        
        adsButton.gameObject.SetActive(hasUsedFirstFreeGacha);
        freeButton.gameObject.SetActive(!hasUsedFirstFreeGacha);
        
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
        ManagerAds.ins.ShowRewarded((x) =>
        {
            var progress = DataManager.Instance.GachaAdsProgress;

            progress.AddAds(_data.TierName, 1, _data.AdsCost);

            currentAds = progress.GetAdsWatched(_data.TierName);
            
            if (progress.IsReadyToRoll(_data.TierName, _data.AdsCost))
            {
                progress.ConsumeRoll(_data.TierName);

                currentAds = 0;
                UpdateCurrentAdsTxt();

                OnGachaClicked?.Invoke(_data, GachaType.Ads);
            }
            else
            {
                UpdateCurrentAdsTxt();
            }

        }, "REWARD_GACHA");
    }

    private void OnClickGachaButton()
    {
        OnGachaClicked?.Invoke(_data, GachaType.Paid);
    }

    private void OnClickFreeButton()
    {
        OnGachaClicked?.Invoke(_data, GachaType.Free);
        
        adsButton.gameObject.SetActive(true);
        freeButton.gameObject.SetActive(false);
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
}