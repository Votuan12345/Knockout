using System;
using UnityEngine;

public class GachaManager : Singleton<GachaManager>
{
    [SerializeField] private GachaDatabaseSO database;
    public GachaDatabaseSO Database => database;

    private void Start()
    {
        ManagerAds.ins.ShowBannerGame();
    }

    public GachaResult GachaByCoin(GachaTierSO tier)
    {
        var playerData = DataManager.Instance.PlayerData;

        if (playerData.Money < tier.CoinCost)
            return GachaResult.Fail(GachaFailReason.NotEnoughCoin);

        GameManager.Instance.SpendMoney(tier.CoinCost);
        return ProcessRoll(tier);
    }

    public GachaResult GachaByAds(GachaTierSO tier)
    {
        return ProcessRoll(tier);
    }

    private GachaResult ProcessRoll(GachaTierSO tier)
    {
        var item = tier.Roll();
        if (item == null)
            return GachaResult.Fail(GachaFailReason.NotEnoughCoin);

        bool isDuplicate = IsSkinOwned(item.Id, item.SkinType);
        GameManager.Instance.UnlockSkinDirect(item.Id, item.SkinType);

        return GachaResult.Success(item, isDuplicate);
    }

    private bool IsSkinOwned(string id, SkinType type)
    {
        var skinSO  = GameManager.Instance.GetSkinSO(id, type);
        var runtime = GetRuntimeData(id, type);
        return skinSO != null && runtime != null && runtime.IsUnlocked(skinSO);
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
}
